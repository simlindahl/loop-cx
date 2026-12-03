using System.Text.Json;
using Android.Content;
using Android.Database.Sqlite;
using LoopCx.Features.ActiveRun;
using LoopCx.Features.ExportRun;
using LoopCx.Features.GhostRun;
using LoopCx.Features.History;

namespace LoopCx;

// Android's built-in SQLite keeps this storage boundary free of an extra native package.
public sealed class RunJournal : SQLiteOpenHelper
{
#if DEBUG
    private const string JournalFileName = "runs-debug.db";
#else
    private const string JournalFileName = "runs.db";
#endif
    private static RunJournal? shared;
    private static readonly object SharedGate = new();
    public static RunJournal Shared
    {
        get { lock (SharedGate) return shared ??= new RunJournal(); }
    }
    private readonly PreservingCorruptionHandler corruptionHandler;

    private RunJournal() : this(JournalFileName, true, new PreservingCorruptionHandler()) { }

    private RunJournal(string fileName, bool markInterrupted, PreservingCorruptionHandler handler)
        : base(global::Android.App.Application.Context, fileName, null, 7, handler)
    {
        corruptionHandler = handler;
        // Only runs left by an earlier process are interrupted. Never infer missing time.
        if (markInterrupted) WritableDatabase!.ExecSQL("UPDATE runs SET status = 'interrupted' WHERE status = 'recording'");
    }

    private sealed class PreservingCorruptionHandler : Java.Lang.Object, global::Android.Database.IDatabaseErrorHandler
    {
        internal int Calls { get; private set; }
        public void OnCorruption(SQLiteDatabase? database)
        {
            Calls++;
            // Do not call DefaultDatabaseErrorHandler, close/delete files or return into openInner retry.
            throw new SQLiteDatabaseCorruptException("Local database corruption: preserving files; automatic recovery is disabled.");
        }
    }

    public override void OnConfigure(SQLiteDatabase? database)
    {
        base.OnConfigure(database);
        database!.SetForeignKeyConstraintsEnabled(true);
    }

    public override void OnCreate(SQLiteDatabase? database)
    {
        var db = database!;
        db.ExecSQL("CREATE TABLE runs (id TEXT PRIMARY KEY, started_utc TEXT NOT NULL, observed_utc TEXT NOT NULL, elapsed_ms INTEGER NOT NULL, status TEXT NOT NULL, initial_plan TEXT NOT NULL, checkpoint TEXT NOT NULL, template_metadata TEXT)");
        db.ExecSQL("CREATE TABLE locations (run_id TEXT NOT NULL, utc_ms INTEGER NOT NULL, monotonic_ns INTEGER NOT NULL, latitude REAL NOT NULL, longitude REAL NOT NULL, accuracy REAL, provenance TEXT)");
        CreateExportQueue(db);
        CreateEvents(db);
        CreateHeartRate(db);
        db.ExecSQL("ALTER TABLE runs ADD COLUMN recovery_saved_utc TEXT");
    }

    internal static void CreateExportQueue(SQLiteDatabase db) =>
        db.ExecSQL("CREATE TABLE export_queue (run_id TEXT PRIMARY KEY, status TEXT NOT NULL, attempt_json TEXT, last_error TEXT)");

    private static void CreateEvents(SQLiteDatabase db) =>
        db.ExecSQL("CREATE TABLE run_events (sequence INTEGER PRIMARY KEY, run_id TEXT NOT NULL, command TEXT NOT NULL, observed_utc TEXT NOT NULL, elapsed_ms INTEGER NOT NULL, checkpoint TEXT NOT NULL)");

    private static void CreateHeartRate(SQLiteDatabase db)
    {
        db.ExecSQL("CREATE TABLE heart_rate (sequence INTEGER PRIMARY KEY, run_id TEXT NOT NULL, receipt_utc TEXT NOT NULL, receipt_monotonic_ticks INTEGER NOT NULL, bpm INTEGER, quality TEXT NOT NULL)");
        db.ExecSQL("ALTER TABLE runs ADD COLUMN heart_rate_metadata TEXT");
    }

    public override void OnUpgrade(SQLiteDatabase? db, int oldVersion, int newVersion)
    {
        if (oldVersion < 2) CreateEvents(db!);
        if (oldVersion < 3) db!.ExecSQL("ALTER TABLE runs ADD COLUMN template_metadata TEXT");
        if (oldVersion < 4) CreateHeartRate(db!);
        if (oldVersion < 5)
        {
            db!.ExecSQL("ALTER TABLE export_queue ADD COLUMN attempt_json TEXT");
            db.ExecSQL("ALTER TABLE export_queue ADD COLUMN last_error TEXT");
        }
        if (oldVersion < 6) db!.ExecSQL("ALTER TABLE runs ADD COLUMN recovery_saved_utc TEXT");
        if (oldVersion < 7) db!.ExecSQL("ALTER TABLE locations ADD COLUMN provenance TEXT");
    }

    public void Commit(RunSaveBatch batch)
    {
        try
        {
            CommitTransaction(batch);
#if DEBUG
            FailGhostProbe(batch.Latest.Id, afterCommit: true);
#endif
        }
        catch (SQLiteException error) { throw ClassifyNativeFailure(error); }
        catch (Exception error) when (error is InvalidDataException or JsonException or ArgumentException)
        { throw new RunSaveReadException("Frozen recording or archive evidence is inconsistent. Nothing was overwritten.", error); }
    }

    internal static IOException ClassifyNativeFailure(SQLiteException error) => error switch
    {
        SQLiteDatabaseCorruptException => new RunSaveReadException("Local database is corrupt. No repair or overwrite was attempted.", error),
        SQLiteCantOpenDatabaseException => new RunSaveReadException("Local database could not be opened. Saving cannot be retried in this run.", error),
        _ => new IOException("Recent recording could not be saved.", error)
    };

#if DEBUG
    internal static RunJournal OpenCorruptionProbe(string name)
    {
        const string prefix = "run-save-corrupt-probe-";
        if (!name.StartsWith(prefix, StringComparison.Ordinal) || !name.EndsWith(".db", StringComparison.Ordinal)
            || !Guid.TryParseExact(name[prefix.Length..^3], "N", out _))
            throw new ArgumentException("Only a uniquely owned scratch database is permitted.");
        return new(name, false, new PreservingCorruptionHandler());
    }
    internal int ProbeCorruptionCallbacks => corruptionHandler.Calls;
    private Guid ghostProbeId;
    private string? ghostProbeFault;

    internal void ArmGhostTransactionProbe(Guid id, string fault)
    {
        // Only a private, explicitly named scratch helper can inject these fixed one-shot faults.
        if (id == Guid.Empty || fault is not ("archive-abort" or "lost-return")
            || DatabaseName is null || !DatabaseName.StartsWith("run-save-corrupt-probe-", StringComparison.Ordinal))
            throw new ArgumentException("Ghost transaction faults require an owned scratch journal.");
        ghostProbeId = id;
        ghostProbeFault = fault;
    }

    private void FailGhostProbe(Guid id, bool afterCommit)
    {
        if (id != ghostProbeId || ghostProbeFault != (afterCommit ? "lost-return" : "archive-abort")) return;
        ghostProbeFault = null; // Consume before throwing; Retry keeps the original frozen batch.
        throw new IOException(afterCommit ? "Synthetic lost return after EndTransaction" : "Synthetic abort after Ghost archive write");
    }

    internal void SetRecoveryFailureForProbe(Guid id, bool enabled)
    {
        InterruptedRunProjection.EnsureNoActiveOwner(id, RunService.Snapshot?.Id);
        var db = WritableDatabase!;
        using var row = db.RawQuery("SELECT status, template_metadata FROM runs WHERE id = ?", [id.ToString()])!;
        if (!row.MoveToFirst() || row.GetString(0) != "interrupted" || row.IsNull(1))
            throw new ArgumentException("Only an existing interrupted synthetic probe recording is permitted.");
        using var metadata = JsonDocument.Parse(row.GetString(1)!);
        if (metadata.RootElement.ValueKind != JsonValueKind.Object
            || !metadata.RootElement.TryGetProperty("Source", out var origin) || origin.ValueKind != JsonValueKind.String
            || origin.GetString() != "Synthetic recovery probe")
            throw new ArgumentException("Recovery failure injection requires explicit synthetic probe provenance.");
        db.ExecSQL("DROP TRIGGER IF EXISTS temp.loop_recovery_probe_failure");
        if (enabled)
            db.ExecSQL($"CREATE TEMP TRIGGER loop_recovery_probe_failure BEFORE UPDATE OF recovery_saved_utc ON runs WHEN OLD.id = '{id}' BEGIN SELECT RAISE(ABORT, 'isolated recovery save failure'); END");
    }

    internal void SetGhostSaveFailureForProbe(Guid runId, Guid sourceId, bool enabled)
    {
        if (RunService.Snapshot is not { ActivityKind: "ghost" } owner || owner.Id != runId)
            throw new ArgumentException("Only the current Ghost owner may arm its save fault.");
        using var source = ReadableDatabase!.RawQuery("SELECT template_metadata FROM runs WHERE id = ? AND status = 'finished'", [sourceId.ToString()])!;
        if (!source.MoveToFirst()) throw new ArgumentException("Missing synthetic Race source.");
        var template = JsonSerializer.Deserialize<CoreTemplate>(source.GetString(0) ?? "null");
        if (template?.Source != GhostSyntheticSourceFixture.Label || !CoreTemplate.IsRaceProtocol(template.ProtocolId))
            throw new ArgumentException("Only the explicitly labelled synthetic Race source is eligible.");
        SetSaveFailureForProbe(runId, enabled);
    }
    internal void SetSaveFailureForProbe(Guid runId, bool enabled)
    {
        var db = WritableDatabase!;
        db.ExecSQL("DROP TRIGGER IF EXISTS temp.loop_save_probe_failure");
        if (enabled)
            db.ExecSQL($"CREATE TEMP TRIGGER loop_save_probe_failure BEFORE INSERT ON runs WHEN NEW.id = '{runId}' BEGIN SELECT RAISE(ABORT, 'isolated save failure'); END");
    }

    private Guid? coreDiscardReadFailureOwner;

    internal void SetCoreEndFailureForProbe(Guid runId, string command)
    {
        coreDiscardReadFailureOwner = command == "core-discard-irrecoverable-on" ? runId : null;
        var db = WritableDatabase!;
        db.ExecSQL("DROP TRIGGER IF EXISTS temp.loop_early_save_probe_failure");
        db.ExecSQL("DROP TRIGGER IF EXISTS temp.loop_discard_probe_failure");
        if (command == "core-early-save-failure-on")
        {
            db.ExecSQL($"CREATE TEMP TRIGGER loop_early_save_probe_failure BEFORE INSERT ON runs WHEN NEW.id = '{runId}' AND NEW.status = 'ended_early' BEGIN SELECT RAISE(ABORT, 'isolated early save failure'); END");
        }
        else if (command == "core-discard-failure-on")
        {
            db.ExecSQL($"CREATE TEMP TRIGGER loop_discard_probe_failure BEFORE DELETE ON runs WHEN OLD.id = '{runId}' BEGIN SELECT RAISE(ABORT, 'isolated discard failure'); END");
        }
    }
#endif

    internal void DiscardCoreRecording(Guid owner)
    {
#if DEBUG
        if (coreDiscardReadFailureOwner == owner)
            throw new RunSaveReadException("The stored recording could not be verified. Nothing was discarded.");
#endif
        var arguments = new[] { owner.ToString() };
        try
        {
            var db = WritableDatabase!;
            db.BeginTransaction();
            try
            {
                if (HasOutbox(db, arguments))
                    throw new RunSaveReadException("This recording has material in the export queue. Nothing was discarded.");

                using var recording = db.RawQuery("SELECT status, checkpoint FROM runs WHERE id = ?", arguments)!;
                var hasRecording = recording.MoveToFirst();
                if (hasRecording)
                {
                    using var document = JsonDocument.Parse(recording.GetString(1)!);
                    var checkpoint = document.RootElement;
                    ExportRunV1.RequireCore(checkpoint);
                    if (recording.GetString(0) != "recording" || !checkpoint.TryGetProperty("Snapshot", out var snapshot)
                        || !snapshot.TryGetProperty("Id", out var id) || !id.TryGetGuid(out var frozenOwner) || frozenOwner != owner
                        || !snapshot.TryGetProperty("Phase", out var phase) || phase.GetString() == "Finished")
                    {
                        throw new RunSaveReadException("The current recording could not be verified. Nothing was discarded.");
                    }
                }
                else
                {
                    using var orphan = db.RawQuery("SELECT run_id FROM locations WHERE run_id = ? UNION ALL "
                        + "SELECT run_id FROM heart_rate WHERE run_id = ? UNION ALL SELECT run_id FROM run_events WHERE run_id = ? LIMIT 1",
                        [arguments[0], arguments[0], arguments[0]])!;
                    if (orphan.MoveToFirst()) throw new RunSaveReadException("Stored data has no matching recording. Nothing was discarded.");
                }

                db.Delete("locations", "run_id = ?", arguments);
                db.Delete("heart_rate", "run_id = ?", arguments);
                db.Delete("run_events", "run_id = ?", arguments);
                if (db.Delete("runs", "id = ? AND status = 'recording'", arguments) != (hasRecording ? 1 : 0))
                    throw new RunSaveReadException("The recording changed. Nothing was discarded.");

                db.SetTransactionSuccessful();
            }
            finally { db.EndTransaction(); }
        }
        catch (SQLiteException error)
        {
            if (ClassifyNativeFailure(error) is RunSaveReadException storage) throw storage;
            throw new IOException("The workout could not be discarded. Try again.", error);
        }
        catch (Exception error) when (error is JsonException or InvalidDataException or InvalidOperationException)
        {
            throw new RunSaveReadException("The stored recording could not be verified. Nothing was discarded.", error);
        }
    }

    private static bool HasOutbox(SQLiteDatabase db, string[] arguments)
    {
        using var queue = db.RawQuery("SELECT 1 FROM export_queue WHERE run_id = ?", arguments)!;
        return queue.MoveToFirst();
    }

    private void CommitTransaction(RunSaveBatch batch)
    {
        var state = batch.Latest;
        GhostRaceCheckpoint? ghost = null;
        try
        {
            using var document = JsonDocument.Parse(state.Checkpoint);
            if (GhostRaceCheckpoint.IsGhost(document.RootElement))
            {
                ghost = GhostRaceCheckpoint.Read(state.Checkpoint);
                if (state.Id != ghost.Id || state.StartedUtc != ghost.StartedUtc || state.Revision != ghost.SaveRevision
                    || state.Finished != (ghost.Snapshot.Clock.State != GhostClockState.Running) || state.OriginalPlan != "[]")
                    throw new InvalidDataException("Ghost journal identity or terminal facts disagree.");
                if (ghost.TerminalContext is { } terminal && terminal.ObservedUtc != state.ObservedUtc)
                    throw new InvalidDataException("Ghost terminal observation and frozen save receipt disagree.");
                if (ghost.ArchiveDisposition == "zero-elapsed-incomplete" && !batch.Events.Any(item => item.Command == "end-attempt" && item.Checkpoint == state.Checkpoint))
                    throw new InvalidDataException("Zero elapsed requires the exact recorded explicit End event in this terminal batch.");
            }
            else ExportRunV1.RequireCore(document.RootElement);

            var earlyMarker = StoredMeasurementProjection.IsEarlyEnd(document.RootElement);
            if (state.EndedEarly != earlyMarker || state.EndedEarly && (ghost is not null || !state.Finished))
                throw new InvalidDataException("Early-end journal identity or terminal facts disagree.");
        }
        catch (Exception error) when (error is JsonException or InvalidDataException or ArgumentException)
        { throw new RunSaveReadException("The pending checkpoint is unsupported. No overwrite was attempted.", error); }
        var db = WritableDatabase!;
        db.BeginTransaction();
        try
        {
            try
            {
                var arguments = new[] { state.Id.ToString() };
                if (state.EndedEarly && HasOutbox(db, arguments))
                    throw new RunSaveReadException("This recording already has material in the export queue. Nothing was overwritten.");

                using var existing = db.RawQuery("SELECT checkpoint, status FROM runs WHERE id = ?", arguments)!;
                if (existing.MoveToFirst())
                {
                    var stored = existing.GetString(0)!;
                    if (RunSaveRevision.AlreadyCommitted(stored, state))
                    {
                        // A previous commit may have succeeded before its local return failed.
                        if (state.EndedEarly && existing.GetString(1) != "ended_early")
                            throw new RunSaveReadException("Stored early-end status conflicts with the pending save.");
                        db.SetTransactionSuccessful();
                        return;
                    }
                    if (state.EndedEarly && existing.GetString(1) != "recording")
                        throw new RunSaveReadException("The recording already has a terminal outcome. Nothing was overwritten.");
                }
            }
            catch (SQLiteException error) when (error is SQLiteDiskIOException or SQLiteAccessPermException)
            {
                throw new RunSaveReadException("Stored checkpoint could not be read. No repair or overwrite was attempted.", error);
            }
            using var values = new ContentValues();
            values.Put("id", state.Id.ToString());
            values.Put("started_utc", state.StartedUtc.ToString("O"));
            values.Put("observed_utc", state.ObservedUtc.ToString("O"));
            values.Put("elapsed_ms", state.ElapsedMilliseconds);
            var status = ghost?.Snapshot.Clock.State == GhostClockState.Incomplete ? "incomplete"
                : state.EndedEarly ? "ended_early" : state.Finished ? "finished" : "recording";
            values.Put("status", status);
            values.Put("initial_plan", state.OriginalPlan);
            values.Put("template_metadata", state.TemplateMetadata);
            if (state.HeartRateMetadata is not null) values.Put("heart_rate_metadata", state.HeartRateMetadata);
            else values.PutNull("heart_rate_metadata");
            values.Put("checkpoint", state.Checkpoint);
            if (db.InsertWithOnConflict("runs", null, values, Conflict.Replace) < 0)
                throw new IOException("The run checkpoint could not be saved.");
            foreach (var location in batch.Locations)
            {
                using var raw = new ContentValues();
                raw.Put("run_id", state.Id.ToString()); raw.Put("utc_ms", location.UtcMilliseconds);
                raw.Put("monotonic_ns", location.MonotonicNanoseconds);
                raw.Put("latitude", location.Latitude); raw.Put("longitude", location.Longitude);
                if (location.Accuracy is { } accuracy) raw.Put("accuracy", accuracy); else raw.PutNull("accuracy");
                if (location.Provenance is { } provenance) raw.Put("provenance", JsonSerializer.Serialize(provenance, ExportRunV1.JsonOptions));
                else raw.PutNull("provenance");
                db.InsertOrThrow("locations", null, raw);
            }
            foreach (var observation in batch.HeartRate)
            {
                using var raw = new ContentValues();
                raw.Put("run_id", state.Id.ToString());
                raw.Put("receipt_utc", observation.ReceiptUtc.ToString("O"));
                raw.Put("receipt_monotonic_ticks", observation.ReceiptMonotonicTime.Ticks);
                if (observation.Bpm is { } bpm) raw.Put("bpm", bpm); else raw.PutNull("bpm");
                raw.Put("quality", observation.Quality);
                db.InsertOrThrow("heart_rate", null, raw);
            }
            foreach (var recordedEvent in batch.Events)
            {
                using var recorded = new ContentValues();
                recorded.Put("run_id", state.Id.ToString()); recorded.Put("command", recordedEvent.Command);
                recorded.Put("observed_utc", recordedEvent.ObservedUtc.ToString("O"));
                recorded.Put("elapsed_ms", recordedEvent.ElapsedMilliseconds); recorded.Put("checkpoint", recordedEvent.Checkpoint);
                db.InsertOrThrow("run_events", null, recorded);
            }
            if (ghost is not null)
            {
                new AndroidGhostArchive(db, transactionOwned: true).CommitRace(ghost);
                if (state.Finished && ghost.Snapshot.Clock.RaceElapsed > TimeSpan.Zero
                    && ghost.TerminalKind is "matched-finish" or "explicit-end"
                    && ghost.Origin is not null && ghost.HealthConnectConsentRevision is { } consent && consent != Guid.Empty)
                {
                    var projection = LoopCx.Features.HealthConnectExport.GhostHCWritePlanner.Create(ReadExportSnapshot(db, state.Id),
#if DEBUG
                        true
#else
                        false
#endif
                    );
                    using var intent = db.CompileStatement("INSERT OR IGNORE INTO export_queue (run_id, status) VALUES (?, ?)")!;
                    intent.BindString(1, state.Id.ToString());
                    intent.BindString(2, projection.Plan is not null ? "pending" : projection.State == "disabled_synthetic" ? "disabled_synthetic" : "action_required");
                    intent.ExecuteInsert();
                }
#if DEBUG
                FailGhostProbe(state.Id, afterCommit: false);
#endif
            }
            else if (state.Finished && !state.EndedEarly)
            {
                using var queued = db.CompileStatement("INSERT OR IGNORE INTO export_queue (run_id, status) VALUES (?, ?)")!;
                queued.BindString(1, state.Id.ToString());
#if DEBUG
                queued.BindString(2, "disabled_synthetic");
#else
                queued.BindString(2, "pending");
#endif
                queued.ExecuteInsert();
            }
            db.SetTransactionSuccessful();
        }
        finally { db.EndTransaction(); }
    }
    internal IReadOnlyList<Guid> ReadPendingHealthConnectRuns()
    {
        var result = new List<Guid>();
        using var rows = ReadableDatabase!.RawQuery("SELECT q.run_id, r.checkpoint FROM export_queue q JOIN runs r ON r.id = q.run_id WHERE r.status IN ('finished', 'incomplete') AND q.status IN ('pending', 'action_required') ORDER BY r.started_utc, r.id", null)!;
        while (rows.MoveToNext())
        {
            try
            {
                using var checkpoint = JsonDocument.Parse(rows.GetString(1)!);
                if (!LoopCx.Features.HealthConnectExport.HCConsent.Eligible(checkpoint.RootElement)) continue;
                if (GhostRaceCheckpoint.IsGhost(checkpoint.RootElement))
                {
                    var ghost = GhostRaceCheckpoint.Read(checkpoint.RootElement.GetRawText());
                    if (ghost.Origin?.Kind != GhostOriginKind.NormalService || ghost.Snapshot.Clock.RaceElapsed <= TimeSpan.Zero
                        || ghost.TerminalKind is not ("matched-finish" or "explicit-end")) continue;
                }
                result.Add(Guid.Parse(rows.GetString(0)!));
            }
            catch (Exception malformed) when (malformed is JsonException or FormatException or InvalidDataException) { }
        }
        return result;
    }

    public string ExportJson(Guid id)
    {
        // All tables are materialized on this transaction's thread before projection or sharing.
        var db = ReadableDatabase!;
        ExportJournalSnapshot snapshot;
        db.BeginTransactionNonExclusive();
        try
        {
            snapshot = ReadExportSnapshot(db, id);
            db.SetTransactionSuccessful();
        }
        finally { db.EndTransaction(); }

        return ExportRunV1.Project(snapshot);
    }

    public string ReadShareJson(Guid id)
    {
        var db = ReadableDatabase!;
        ExportJournalSnapshot snapshot;
        string? recovered;
        db.BeginTransactionNonExclusive();
        try
        {
            snapshot = ReadExportSnapshot(db, id, includeRoute: true);
            using var row = db.RawQuery("SELECT recovery_saved_utc FROM runs WHERE id = ?", [id.ToString()])!;
            if (!row.MoveToFirst()) throw new KeyNotFoundException("The recorded run no longer exists.");
            recovered = row.IsNull(0) ? null : row.GetString(0);
            db.SetTransactionSuccessful();
        }
        finally { db.EndTransaction(); }

        var owner = RunService.Snapshot;
        var activeOwner = owner is not null && (owner.Phase != "Finished" || owner.Storage?.State != "saved") ? owner.Id : (Guid?)null;

        return RunJsonSharing.Project(snapshot, recovered, activeOwner);
    }

    public StoredRunArchive ReadFinishedRuns()
    {
        var db = ReadableDatabase!;
        var rows = new List<StoredRunRow>();
        var unreadable = 0;
        var ghosts = new List<GhostStoredRun>();
        db.BeginTransactionNonExclusive();
        try
        {
            using var cursor = db.RawQuery("SELECT r.id, r.started_utc, r.status, r.template_metadata, r.checkpoint, q.status, q.attempt_json FROM runs r LEFT JOIN export_queue q ON q.run_id = r.id WHERE r.status IN ('finished', 'incomplete', 'ended_early') ORDER BY julianday(r.started_utc) DESC, r.id", null)!;
            while (cursor.MoveToNext())
            {
                if (!Guid.TryParse(cursor.GetString(0), out var id)) { unreadable++; continue; }
                try
                {
                    using var document = JsonDocument.Parse(cursor.GetString(4)!);
                    if (GhostRaceCheckpoint.IsGhost(document.RootElement))
                    {
                        ghosts.Add(GhostStoredRun.Read(id, cursor.GetString(2)!, cursor.GetString(4)!));
                        continue;
                    }
                }
                catch (Exception issue) when (issue is JsonException or InvalidDataException or ArgumentException)
                { unreadable++; continue; }
                rows.Add(new(id, cursor.GetString(1)!, cursor.GetString(2)!, cursor.IsNull(3) ? null : cursor.GetString(3),
                    cursor.GetString(4)!, cursor.IsNull(5) ? null : cursor.GetString(5), cursor.IsNull(6) ? null : cursor.GetString(6)));
            }
            var partials = new List<InterruptedRun>();
            using var interrupted = db.RawQuery("SELECT id, started_utc, status, template_metadata, checkpoint, observed_utc, recovery_saved_utc FROM runs WHERE status = 'interrupted' ORDER BY julianday(started_utc) DESC, id", null)!;
            var interruptedCount = 0;
            while (interrupted.MoveToNext())
            {
                interruptedCount++;
                try
                {
                    using var document = JsonDocument.Parse(interrupted.GetString(4)!);
                    if (GhostRaceCheckpoint.IsGhost(document.RootElement))
                    {
                        ghosts.Add(GhostStoredRun.Read(Guid.Parse(interrupted.GetString(0)!), "interrupted", interrupted.GetString(4)!, interrupted.IsNull(6) ? null : interrupted.GetString(6)));
                        interruptedCount--;
                        continue;
                    }
                    partials.Add(ReadInterrupted(interrupted));
                }
                catch (Exception issue) when (InterruptedRunProjection.IsUnreadableRow(issue))
                { unreadable++; }
            }
            var result = new StoredRunArchive(rows, interruptedCount, unreadable, partials) { Ghost = ghosts.AsReadOnly() };
            db.SetTransactionSuccessful();
            return result;
        }
        finally { db.EndTransaction(); }
    }

    private static InterruptedRun ReadInterrupted(global::Android.Database.ICursor cursor)
    {
        if (!Guid.TryParse(cursor.GetString(0), out var id)) throw new RunSaveReadException("Stored identity is unreadable.");
        return InterruptedRunProjection.Read(new(id, cursor.GetString(1)!, cursor.GetString(2)!,
            cursor.IsNull(3) ? null : cursor.GetString(3), cursor.GetString(4)!, null, null),
            cursor.GetString(5)!, cursor.IsNull(6) ? null : cursor.GetString(6));
    }

    public (InterruptedRun Recording, bool AcknowledgedNow) SaveInterruptedPart(Guid id)
    {
        InterruptedRunProjection.EnsureNoActiveOwner(id, RunService.Snapshot?.Id);
        try
        {
            var db = WritableDatabase!;
            db.BeginTransaction();
            try
            {
                InterruptedRun prefix;
                try
                {
                    using var row = db.RawQuery("SELECT id, started_utc, status, template_metadata, checkpoint, observed_utc, recovery_saved_utc FROM runs WHERE id = ?", [id.ToString()])!;
                    if (!row.MoveToFirst()) throw new RunSaveReadException("The interrupted recording no longer exists.");
                    prefix = ReadInterrupted(row);
                }
                catch (SQLiteException error) when (error is SQLiteDiskIOException or SQLiteAccessPermException)
                { throw new RunSaveReadException("The recorded prefix could not be read. No repair was attempted.", error); }
                catch (Exception error) when (error is System.Text.Json.JsonException or InvalidDataException or InvalidOperationException or ArgumentException)
                { throw new RunSaveReadException("The recorded prefix is unreadable. No data was changed.", error); }

                var acknowledgedNow = prefix.SavedLocally is null;
                if (acknowledgedNow)
                {
                    var acknowledged = DateTimeOffset.UtcNow;
                    using var marker = db.CompileStatement("UPDATE runs SET recovery_saved_utc = ? WHERE id = ? AND status = 'interrupted' AND recovery_saved_utc IS NULL")!;
                    marker.BindString(1, acknowledged.ToString("O"));
                    marker.BindString(2, id.ToString());
                    if (marker.ExecuteUpdateDelete() != 1) throw new RunSaveReadException("The recording changed. No data was overwritten.");
                    prefix = prefix with { SavedLocally = acknowledged };
                }
                db.SetTransactionSuccessful();
                return (prefix, acknowledgedNow); // Returned only after EndTransaction succeeds.
            }
            finally { db.EndTransaction(); }
        }
        catch (SQLiteException error) { throw ClassifyNativeFailure(error); }
    }

    public (GhostStoredRun Recording, bool AcknowledgedNow) SaveGhostRecordedPart(Guid id)
    {
        InterruptedRunProjection.EnsureNoActiveOwner(id, RunService.Snapshot?.Id);
        try
        {
            var db = WritableDatabase!;
            db.BeginTransaction();
            try
            {
                GhostStoredRun prefix;
                try
                {
                    using var row = db.RawQuery("SELECT status, checkpoint, recovery_saved_utc FROM runs WHERE id = ?", [id.ToString()])!;
                    if (!row.MoveToFirst() || row.GetString(0) != "interrupted") throw new RunSaveReadException("The Ghost recording is not interrupted.");
                    prefix = GhostStoredRun.Read(id, "interrupted", row.GetString(1)!, row.IsNull(2) ? null : row.GetString(2));
                }
                catch (SQLiteException error) when (error is SQLiteDiskIOException or SQLiteAccessPermException)
                { throw new RunSaveReadException("The recorded Ghost prefix could not be read. No repair was attempted.", error); }
                catch (Exception error) when (error is JsonException or InvalidDataException or ArgumentException)
                { throw new RunSaveReadException("The recorded Ghost prefix is unreadable. No data was changed.", error); }
                var acknowledgedNow = prefix.SavedLocally is null;
                if (acknowledgedNow)
                {
                    var acknowledged = DateTimeOffset.UtcNow;
                    using var marker = db.CompileStatement("UPDATE runs SET recovery_saved_utc = ? WHERE id = ? AND status = 'interrupted' AND recovery_saved_utc IS NULL")!;
                    marker.BindString(1, acknowledged.ToString("O"));
                    marker.BindString(2, id.ToString());
                    if (marker.ExecuteUpdateDelete() != 1) throw new RunSaveReadException("The recording changed. No data was overwritten.");
                    prefix = prefix with { SavedLocally = acknowledged };
                }
                db.SetTransactionSuccessful();
                return (prefix, acknowledgedNow);
            }
            finally { db.EndTransaction(); }
        }
        catch (SQLiteException error) { throw ClassifyNativeFailure(error); }
    }
    public GhostStoredRun? ReadGhostRun(Guid id)
    {
        var db = ReadableDatabase!;
        db.BeginTransactionNonExclusive();
        try
        {
            using var row = db.RawQuery("SELECT status, checkpoint, recovery_saved_utc FROM runs WHERE id = ?", [id.ToString()])!;
            if (!row.MoveToFirst()) throw new KeyNotFoundException("The recorded run no longer exists.");
            using var document = JsonDocument.Parse(row.GetString(1)!);
            if (!GhostRaceCheckpoint.IsGhost(document.RootElement)) { db.SetTransactionSuccessful(); return null; }
            if (row.GetString(0) == "recording") throw new InvalidDataException("The Ghost recording is still owned by the service.");
            var stored = GhostStoredRun.Read(id, row.GetString(0)!, row.GetString(1)!, row.IsNull(2) ? null : row.GetString(2));
            using var archive = db.RawQuery("SELECT name FROM sqlite_master WHERE type='table' AND name='ghost_schema'", null)!;
            if (!archive.MoveToFirst()) throw new InvalidDataException("The recorded Ghost archive is missing. No repair was attempted.");
            var records = new AndroidGhostArchive(db, transactionOwned: true).ReadRecords(stored.Checkpoint.Route.Key, stored.Checkpoint.StartedLocal.Year);
            using var queued = db.RawQuery("SELECT attempt_json FROM export_queue WHERE run_id = ?", [id.ToString()])!;
            var exportStatus = "local_only";
            if (queued.MoveToFirst())
            {
                try
                {
                    var snapshot = ReadExportSnapshot(db, id);
                    var attempt = queued.IsNull(0) ? null
                        : JsonSerializer.Deserialize<LoopCx.Features.HealthConnectExport.HCDurableAttempt>(queued.GetString(0)!);
                    exportStatus = LoopCx.Features.HealthConnectExport.GhostHCWritePlanner.DeliveryStatus(snapshot, attempt);
                }
                catch (Exception problem) when (problem is JsonException or InvalidDataException or ArgumentException or FormatException or OverflowException)
                { exportStatus = "action_required"; }
            }
            db.SetTransactionSuccessful();
            return stored with { Records = records, ExportStatus = exportStatus };
        }
        finally { db.EndTransaction(); }
    }

    public StoredRunDetail ReadFinishedRun(Guid id)
    {
        var db = ReadableDatabase!;
        ExportJournalSnapshot snapshot;
        string? attempt;
        db.BeginTransactionNonExclusive();
        try
        {
            snapshot = ReadExportSnapshot(db, id);
            using var queue = db.RawQuery("SELECT attempt_json FROM export_queue WHERE run_id = ?", [id.ToString()])!;
            attempt = queue.MoveToFirst() && !queue.IsNull(0) ? queue.GetString(0) : null;
            db.SetTransactionSuccessful();
        }
        finally { db.EndTransaction(); }
        return StoredRunProjection.Detail(snapshot, attempt);
    }

    // Caller owns the single transaction; all values are detached before returning.
    internal static ExportJournalSnapshot ReadExportSnapshot(SQLiteDatabase db, Guid id, bool includeRoute = false)
    {
        if (!db.InTransaction()) throw new InvalidOperationException("A consistent export snapshot requires a transaction.");
        using var run = db.RawQuery("SELECT started_utc, observed_utc, elapsed_ms, status, initial_plan, template_metadata, heart_rate_metadata, checkpoint FROM runs WHERE id = ?", [id.ToString()])!;
        if (!run.MoveToFirst()) throw new KeyNotFoundException("The recorded run does not exist.");
        var events = new List<ExportEvent>();
        using (var rows = db.RawQuery("SELECT sequence, command, observed_utc, elapsed_ms, checkpoint FROM run_events WHERE run_id = ? ORDER BY sequence", [id.ToString()])!)
            while (rows.MoveToNext()) events.Add(new(rows.GetLong(0), rows.GetString(1)!, rows.GetString(2)!, rows.GetLong(3), ParseJson(rows.GetString(4)!)));
        var locations = ReadLocations(db, id, includeRoute);
        var heartRate = new List<ExportHeartRate>();
        using (var rows = db.RawQuery("SELECT sequence, receipt_utc, receipt_monotonic_ticks, bpm, quality FROM heart_rate WHERE run_id = ? ORDER BY sequence", [id.ToString()])!)
            while (rows.MoveToNext()) heartRate.Add(new(rows.GetLong(0), rows.GetString(1)!, rows.GetLong(2), rows.IsNull(3) ? null : rows.GetInt(3), rows.GetString(4)!));
        using var queue = db.RawQuery("SELECT status FROM export_queue WHERE run_id = ?", [id.ToString()])!;
        var exportStatus = queue.MoveToFirst() ? queue.GetString(0) : null;
        return new(id, run.GetString(0)!, run.GetString(1)!, run.GetLong(2), run.GetString(3)!,
            ParseJson(run.GetString(4)!), run.IsNull(5) ? null : ParseJson(run.GetString(5)!),
            run.IsNull(6) ? null : ParseJson(run.GetString(6)!), ParseJson(run.GetString(7)!), exportStatus,
            events, locations, heartRate);
    }

    private static List<ExportLocation> ReadLocations(SQLiteDatabase db, Guid id, bool includeRoute)
    {
        var locations = new List<ExportLocation>();
        using (var rows = db.RawQuery("SELECT rowid, utc_ms, monotonic_ns, latitude, longitude, accuracy" +
            (includeRoute ? ", provenance" : "") + " FROM locations WHERE run_id = ? ORDER BY rowid", [id.ToString()])!)
        {
            while (rows.MoveToNext()) locations.Add(new(rows.GetLong(0), rows.GetLong(1), rows.GetLong(2), rows.GetDouble(3), rows.GetDouble(4), rows.IsNull(5) ? null : rows.GetDouble(5))
            {
                Provenance = includeRoute && !rows.IsNull(6) ? RunPointProvenance.Parse(rows.GetString(6)!) : null
            });
        }
        return locations;
    }

    public GhostArchiveWrite SaveGhostRoute(StoredGhostCapture captured)
    {
        try { return new AndroidGhostArchive(this).SaveStoredSource(captured); }
        catch (SQLiteException error) { throw ClassifyNativeFailure(error); }
    }

    public StoredGhostCapture PrepareGhostRoute(Guid id, string name)
    {
        ExportJournalSnapshot source;
        var db = ReadableDatabase!;
        db.BeginTransactionNonExclusive();
        try
        {
            source = ReadExportSnapshot(db, id, includeRoute: true);
            var owner = RunService.Snapshot;
            if (owner?.Id == id && (owner.Phase != "Finished" || owner.Storage?.State != "saved"))
                throw new InvalidDataException("The source final save is not confirmed.");
            db.SetTransactionSuccessful();
        }
        finally { db.EndTransaction(); }
        return GhostStoredSource.Capture(source, name);
    }

    public StoredRoute ReadRoute(Guid id)
    {
        try
        {
            var db = ReadableDatabase!;
            JsonElement checkpoint;
            long observed;
            List<ExportLocation> points;
            db.BeginTransactionNonExclusive();
            try
            {
                using var row = db.RawQuery("SELECT status, checkpoint, elapsed_ms, recovery_saved_utc FROM runs WHERE id = ?", [id.ToString()])!;
                if (!row.MoveToFirst()) throw new KeyNotFoundException("The stored recording no longer exists.");
                var status = row.GetString(0);
                var confirmed = !row.IsNull(3) && DateTimeOffset.TryParseExact(row.GetString(3), "O", System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out _);
                if (status is not ("finished" or "ended_early") && !(status == "interrupted" && confirmed))
                    throw new InvalidDataException("Route reads require a finished or confirmed partial recording.");
                var owner = RunService.Snapshot;
                if (owner?.Id == id && (owner.Phase != "Finished" || owner.Storage?.State != "saved"))
                    throw new InvalidDataException("The current unsaved owner is not a stored route source.");
                checkpoint = ParseJson(row.GetString(1)!);
                observed = row.GetLong(2);
                points = ReadLocations(db, id, true);
                db.SetTransactionSuccessful();
            }
            finally { db.EndTransaction(); }
            return StoredRouteProjection.Read(id, checkpoint, observed, points);
        }
        catch (SQLiteException error) { throw ClassifyNativeFailure(error); }
    }

    private static JsonElement ParseJson(string value)
    {
        using var document = JsonDocument.Parse(value);

        return document.RootElement.Clone();
    }

}
