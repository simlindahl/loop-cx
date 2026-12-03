using System.Globalization;
using System.Text.Json;
using LoopCx.Features.ActiveRun;

namespace LoopCx.Features.History;

public sealed record StoredSplit(int Number, bool FinalPartial, TimeSpan Active, double Metres,
    double? Pace, double? HeartRate, TimeSpan? GpsKnown, TimeSpan? GpsUnknown, TimeSpan? HrKnown, TimeSpan? HrUnknown)
{
    public bool HasMeasuredDistance => Metres > 0 || GpsKnown > TimeSpan.Zero;
    public RunPhase? Phase { get; init; }
    public int? Repetition { get; init; }
    public double? PartialGpsPaceSecondsPerKilometre => MeasuredStatistics.PartialGpsPace(Active, GpsKnown, GpsUnknown, Metres);
}
public sealed record StoredPhase(int Number, RunPhase Kind, TimeSpan? Active, TimeSpan? Elapsed);
public sealed record StoredZone(int Number, int MinimumBpm, int MaximumBpm, TimeSpan? Active);
public sealed record StoredZoneScope(TimeSpan? Active, TimeSpan? Known, TimeSpan? Unknown, TimeSpan? Outside,
    IReadOnlyList<StoredZone> Zones);
public sealed record StoredMeasurementDetails(IReadOnlyList<StoredSplit>? Splits, IReadOnlyList<StoredPhase>? Phases,
    StoredZoneScope Main, StoredZoneScope Whole)
{
    public SplitPolicy? SplitPolicy { get; init; }

    public static StoredMeasurementDetails Unknown { get; } = new(null, null, new(null, null, null, null, []), new(null, null, null, null, []));
}

// Presence is checked before interpreting a DTO default as a recorded zero. Never replay raw observations.
public static class StoredMeasurementProjection
{
    public static StoredMeasurementDetails Read(JsonElement checkpoint, HeartRateConfiguration? configuration, bool interrupted = false)
    {
        var statistics = Field(checkpoint, "Snapshot", "Statistics");
        var distance = Field(checkpoint, "Snapshot", "Distance");
        var savedPolicy = Field(distance, "SplitPolicy");
        var supported = Integer(Field(statistics, "Version")) == 1;
        var policy = savedPolicy.ValueKind == JsonValueKind.Undefined
            ? !interrupted && Field(distance, "Splits").ValueKind == JsonValueKind.Array ? SplitPolicy.DefaultDistance : null
            : ReadPolicy(savedPolicy);

        var splits = supported && policy is not null
            ? Splits(distance, statistics, policy, interrupted, checkpoint) : null;

        return new(splits, Phases(checkpoint),
            Zones(supported ? Field(statistics, "Main") : default, configuration),
            Zones(supported ? Field(statistics, "Total") : default, configuration))
        {
            SplitPolicy = policy
        };
    }

    internal static bool IsEarlyEnd(JsonElement checkpoint) => Field(checkpoint, "Snapshot", "EndedEarly").ValueKind == JsonValueKind.True;

    private static SplitPolicy? ReadPolicy(JsonElement value)
    {
        var basis = Field(value, "Basis");
        if (Integer(Field(value, "Version")) == 2 && Integer(Field(value, "Interval")) == 0
            && basis.ValueKind == JsonValueKind.String && basis.GetString() == "Intervals")
        {
            return SplitPolicy.Intervals;
        }

        if (Integer(Field(value, "Version")) != 1 || Integer(Field(value, "Interval")) is not { } interval
            || basis.ValueKind != JsonValueKind.String || basis.GetString() is not ("Distance" or "Time"))
        {
            return null;
        }

        var policy = new SplitPolicy(1, basis.GetString() == "Time" ? SplitBasis.Time : SplitBasis.Distance, interval);

        try
        {
            policy.Validate();
            return policy;
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    private static StoredSplit[]? Splits(JsonElement distance, JsonElement statistics, SplitPolicy policy,
        bool interrupted, JsonElement checkpoint)
    {
        var distances = Field(distance, "Splits");
        var scopes = Field(statistics, "CompletedSplits");

        if (distances.ValueKind != JsonValueKind.Array || scopes.ValueKind != JsonValueKind.Array
            || distances.GetArrayLength() != scopes.GetArrayLength())
        {
            return null;
        }

        var result = new List<StoredSplit>();
        var current = Field(statistics, "CurrentSplit");
        var currentActive = interrupted ? Duration(Field(current, "ActiveTime")) : null;
        var includeCurrent = currentActive > TimeSpan.Zero;
        var terminalPartial = policy == SplitPolicy.Intervals && HasTerminalIntervalPrefix(checkpoint);
        var intervalPhases = policy == SplitPolicy.Intervals
            ? IntervalPhases(checkpoint, distances.GetArrayLength() - (terminalPartial ? 1 : 0), includeCurrent || terminalPartial) : null;
        if (policy == SplitPolicy.Intervals && intervalPhases is null) return null;

        for (var index = 0; index < distances.GetArrayLength(); index++)
        {
            var row = distances[index];
            var scope = scopes[index];
            var active = Duration(Field(row, "ActiveTime"));
            var metres = Number(Field(row, "MeasuredMetres"));

            if (Integer(Field(row, "Number")) != index + 1 || active is null || metres is null
                || active != Duration(Field(scope, "ActiveTime")) || metres != Number(Field(scope, "MeasuredMetres")))
            {
                return null;
            }

            var allowPartial = !includeCurrent && index == distances.GetArrayLength() - 1;

            if (ReadSplit(scope, index + 1, active.Value, metres.Value, policy, allowPartial,
                intervalPhases?[index]) is not { } split)
            {
                return null;
            }

            result.Add(split);
        }

        // Finished allocation already includes the final partial. Only a recorded prefix can use CurrentSplit.
        if (currentActive is { Ticks: > 0 } prefixActive)
        {
            if (Number(Field(current, "MeasuredMetres")) is not { } metres
                || ReadSplit(current, result.Count + 1, prefixActive, metres, policy, allowPartial: true,
                    intervalPhases?[result.Count]) is not { FinalPartial: true } prefix)
            {
                return null;
            }

            result.Add(prefix);
        }

        var main = Field(statistics, "Main");

        if ((Duration(Field(main, "ActiveTime")) is { } mainTime && result.Sum(static split => (decimal)split.Active.Ticks) != mainTime.Ticks)
            || (Number(Field(main, "MeasuredMetres")) is { } mainMetres && Math.Abs(result.Sum(static split => split.Metres) - mainMetres) > 0.000001))
        {
            return null;
        }

        return [.. result];
    }

    private static bool HasTerminalIntervalPrefix(JsonElement checkpoint)
    {
        if (!IsEarlyEnd(checkpoint) || Duration(Field(checkpoint, "PhaseActiveTime")) is not { Ticks: > 0 }) return false;

        var completed = Field(checkpoint, "Completed");
        var plan = Field(checkpoint, "Plan");
        if (completed.ValueKind != JsonValueKind.Array || plan.ValueKind != JsonValueKind.Array
            || completed.GetArrayLength() >= plan.GetArrayLength()) return false;

        return Integer(Field(plan[completed.GetArrayLength()], "Kind")) is (int)RunPhase.Work or (int)RunPhase.Recovery;
    }

    private sealed record IntervalPhase(RunPhase Kind, TimeSpan Active, int Repetition, bool Partial);

    private static IntervalPhase[]? IntervalPhases(JsonElement checkpoint, int completedSplits, bool includeCurrent)
    {
        var plan = Field(checkpoint, "Plan");
        var completed = Field(checkpoint, "Completed");
        if (plan.ValueKind != JsonValueKind.Array || completed.ValueKind != JsonValueKind.Array
            || completed.GetArrayLength() > plan.GetArrayLength())
        {
            return null;
        }

        var count = completed.GetArrayLength();
        var repetition = 0;
        var result = new List<IntervalPhase>();

        for (var index = 0; index < count + (includeCurrent ? 1 : 0); index++)
        {
            if (index >= plan.GetArrayLength()) return null;
            var kind = Integer(Field(plan[index], "Kind"));
            if (kind != (int)RunPhase.Work && kind != (int)RunPhase.Recovery) continue;

            var phase = (RunPhase)kind.Value;
            if (phase == RunPhase.Work) repetition++;
            var partial = index == count;
            var duration = Duration(Field(plan[index], "Duration"));
            var active = partial
                ? Duration(Field(checkpoint, "PhaseActiveTime"))
                : Duration(Field(completed[index], "ActiveTime"));
            if (repetition == 0 || duration is not { Ticks: > 0 } || active is not { Ticks: > 0 }
                || (partial ? active >= duration : active != duration
                    || Integer(Field(completed[index], "Plan", "Kind")) != kind))
            {
                return null;
            }

            result.Add(new(phase, active.Value, repetition, partial));
        }

        return result.Count == completedSplits + (includeCurrent ? 1 : 0) ? [.. result] : null;
    }

    private static StoredSplit? ReadSplit(JsonElement scope, int number, TimeSpan active, double metres,
        SplitPolicy policy, bool allowPartial, IntervalPhase? interval)
    {
        var timeBased = policy.Basis == SplitBasis.Time;
        var progress = timeBased ? active.Ticks : metres;
        var target = timeBased ? TimeSpan.FromMinutes(policy.Interval).Ticks : policy.Interval;

        if (interval is not null
            ? active != interval.Active
            : progress > target || (!allowPartial && progress != target) || (timeBased && progress == 0))
        {
            return null;
        }

        var gpsKnown = Duration(Field(scope, "KnownGpsActiveTime"));
        var gpsUnknown = Duration(Field(scope, "UnknownGpsActiveTime"));
        if (gpsKnown is null || gpsUnknown is null || (decimal)gpsKnown.Value.Ticks + gpsUnknown.Value.Ticks != active.Ticks) gpsKnown = gpsUnknown = null;
        var hrKnown = Duration(Field(scope, "KnownHeartRateActiveTime"));
        if (hrKnown > active) hrKnown = null;
        var hrUnknown = Duration(Field(scope, "UnknownHeartRateActiveTime"));
        if (hrKnown is null || hrUnknown is null || (decimal)hrKnown.Value.Ticks + hrUnknown.Value.Ticks != active.Ticks) hrKnown = hrUnknown = null;

        // These are the frozen strict pace and weighted HR values.
        var pace = gpsKnown is not null && gpsUnknown == TimeSpan.Zero ? Number(Field(scope, "AveragePaceSecondsPerKilometre")) : null;
        var hr = hrKnown > TimeSpan.Zero ? Number(Field(scope, "AverageHeartRate")) : null;

        return new(number, interval?.Partial ?? progress < target, active, metres,
            pace is > 0 && pace <= TimeSpan.MaxValue.TotalSeconds ? pace : null,
            hr is > 0 ? hr : null, gpsKnown, gpsUnknown, hrKnown, hrUnknown)
        {
            Phase = interval?.Kind,
            Repetition = interval?.Repetition
        };
    }

    private static StoredPhase[]? Phases(JsonElement checkpoint)
    {
        var plan = Field(checkpoint, "Plan");
        var completed = Field(checkpoint, "Completed");
        var boundaries = Field(checkpoint, "PhaseBoundaries");
        if (plan.ValueKind != JsonValueKind.Array) return null;

        var endedEarly = IsEarlyEnd(checkpoint);
        var completedCount = completed.ValueKind == JsonValueKind.Array ? completed.GetArrayLength() : 0;
        if (endedEarly && (completed.ValueKind != JsonValueKind.Array || completedCount >= plan.GetArrayLength())) return null;

        var result = new List<StoredPhase>();
        var phaseCount = endedEarly ? completedCount + 1 : plan.GetArrayLength();
        for (var index = 0; index < phaseCount; index++)
        {
            var phase = plan[index];
            var kind = Integer(Field(phase, "Kind"));
            if (kind is null || !Enum.IsDefined((RunPhase)kind)) return null;

            TimeSpan? active = null;
            if (index < completedCount && (endedEarly || completedCount == plan.GetArrayLength()))
            {
                var recorded = completed[index];
                var applied = Field(recorded, "Plan");
                if (Integer(Field(applied, "Kind")) == kind && Integer(Field(applied, "TargetRpe")) == Integer(Field(phase, "TargetRpe")) && Duration(Field(applied, "Duration")) == Duration(Field(phase, "Duration"))
                    && Duration(Field(phase, "Duration")) is { } duration && Duration(Field(recorded, "ActiveTime")) is { } time && time <= duration)
                {
                    active = time;
                }
            }

            if (endedEarly && index == completedCount)
            {
                var partial = Duration(Field(checkpoint, "PhaseActiveTime"));
                if (partial <= Duration(Field(phase, "Duration"))) active = partial;
            }

            var from = index == 0 ? 0L : Boundary(boundaries, plan, index - 1);
            var to = Boundary(boundaries, plan, index, endedEarly && index == completedCount);
            var elapsed = from is not null && to >= from ? TimeSpan.FromTicks((to.Value - from.Value) * TimeSpan.TicksPerMillisecond) : (TimeSpan?)null;
            if (active > elapsed) elapsed = null;
            result.Add(new(index + 1, (RunPhase)kind.Value, active, elapsed));
        }

        return [.. result];
    }

    private static long? Boundary(JsonElement boundaries, JsonElement plan, int index, bool earlyTerminal = false)
    {
        if (boundaries.ValueKind != JsonValueKind.Array) return null;
        var matches = boundaries.EnumerateArray().Where(fact => Integer(Field(fact, "PreviousPhaseIndex")) == index).ToArray();
        if (matches.Length != 1) return null;
        var fact = matches[0];
        var last = earlyTerminal || index == plan.GetArrayLength() - 1;
        if (Integer(Field(fact, "PreviousPhase")) != Integer(Field(plan[index], "Kind"))
            || (last ? Field(fact, "NextPhaseIndex").ValueKind != JsonValueKind.Null || Field(fact, "NextPhase").ValueKind != JsonValueKind.Null
                : Integer(Field(fact, "NextPhaseIndex")) != index + 1 || Integer(Field(fact, "NextPhase")) != Integer(Field(plan[index + 1], "Kind"))))
        {
            return null;
        }

        var value = Field(fact, "EffectiveElapsedMilliseconds");
        return value.ValueKind == JsonValueKind.Number && value.TryGetInt64(out var milliseconds)
            && milliseconds >= 0 && milliseconds <= TimeSpan.MaxValue.Ticks / TimeSpan.TicksPerMillisecond ? milliseconds : null;
    }

    private static StoredZoneScope Zones(JsonElement scope, HeartRateConfiguration? configuration)
    {
        var active = Duration(Field(scope, "ActiveTime"));
        var known = Duration(Field(scope, "KnownHeartRateActiveTime"));
        var outside = Duration(Field(scope, "UnclassifiedHeartRateActiveTime"));
        if (known > active) known = null;
        var unknown = Duration(Field(scope, "UnknownHeartRateActiveTime"));
        if (known is null || unknown is null || active is null || (decimal)known.Value.Ticks + unknown.Value.Ticks != active.Value.Ticks) unknown = null;
        var durations = Field(scope, "HeartRateZones");
        var values = new Dictionary<int, TimeSpan>();
        var configurationValid = configuration is { Version: 1, Zones.Count: > 0 };
        if (configurationValid)
        {
            try { configuration!.Validate(); }
            catch (ArgumentException) { configurationValid = false; }
        }
        var valid = configurationValid && active is not null && known is not null && outside is not null
            && durations.ValueKind == JsonValueKind.Array;
        if (valid)
        {
            foreach (var item in durations.EnumerateArray())
            {
                var number = Integer(Field(item, "Zone"));
                var time = Duration(Field(item, "ActiveTime"));
                if (number is null || time is null || !configuration!.Zones.Any(zone => zone.Number == number)
                    || !values.TryAdd(number.Value, time.Value))
                {
                    valid = false;
                }
            }
            // Decimal accumulation avoids overflow from contradictory stored durations.
            valid &= values.Values.Sum(time => (decimal)time.Ticks) + outside!.Value.Ticks == known!.Value.Ticks;
        }

        return new(active, known, unknown, valid ? outside : null,
            [.. (configurationValid ? configuration!.Zones : []).Select(zone => new StoredZone(zone.Number, zone.MinimumBpm, zone.MaximumBpm,
                valid ? values.GetValueOrDefault(zone.Number) : null))]);
    }

    private static JsonElement Field(JsonElement value, params string[] path)
    {
        foreach (var name in path)
            if (value.ValueKind != JsonValueKind.Object || !value.TryGetProperty(name, out value)) return default;

        return value;
    }

    private static TimeSpan? Duration(JsonElement value)
    {
        return value.ValueKind == JsonValueKind.String
        && TimeSpan.TryParseExact(value.GetString(), "c", CultureInfo.InvariantCulture, out var duration) && duration >= TimeSpan.Zero ? duration : null;
    }

    private static int? Integer(JsonElement value)
    {
        return value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number) ? number : null;
    }

    private static double? Number(JsonElement value)
    {
        return value.ValueKind == JsonValueKind.Number && value.TryGetDouble(out var number)
            && double.IsFinite(number) && number >= 0 ? number : null;
    }
}
