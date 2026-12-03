namespace LoopCx.Features.ActiveRun;

public enum PauseReason { None, Manual, Automatic }
public enum RunPhase { Warmup, Work, Recovery, Cooldown }
public sealed record TimedPhase(RunPhase Kind, TimeSpan? Duration, int? TargetRpe)
{
    [System.Text.Json.Serialization.JsonIgnore]
    public bool EndsOnCommand => Kind == RunPhase.Work && Duration is null && TargetRpe is null;

    internal bool IsValid => EndsOnCommand || (Enum.IsDefined(Kind)
        && Duration is { } duration && duration > TimeSpan.Zero && TargetRpe is >= 1 and <= 10);
}
public sealed record CompletedPhase(TimedPhase Plan, TimeSpan ActiveTime);

/// <summary>Owns timed phase transitions independently of Android and the UI.</summary>
public sealed class TimedSession
{
    private readonly List<TimedPhase> phases;
    private readonly List<CompletedPhase> completed = [];
    private int index;

    public TimedSession(IEnumerable<TimedPhase> plan)
    {
        phases = plan.ToList();
        if (phases.Count == 0 || phases.Any(phase => !phase.IsValid)
            || (phases.Count != 1 && phases.Any(phase => phase.EndsOnCommand)))
            throw new ArgumentException("Choose timed phases or one manual-finish Work phase.", nameof(plan));
    }

    public IReadOnlyList<TimedPhase> Plan => phases.AsReadOnly();
    public IReadOnlyList<CompletedPhase> Completed => completed.AsReadOnly();
    public TimedPhase? Current => IsFinished ? null : phases[index];
    public bool IsFinished => EndedEarly || index == phases.Count;
    public bool EndedEarly { get; private set; }
    public int PhaseIndex => index;
    public PauseReason PauseReason { get; private set; }
    public bool IsPaused => PauseReason != PauseReason.None;
    public TimeSpan PhaseActiveTime { get; private set; }
    public TimeSpan TotalActiveTime { get; private set; }
    public TimeSpan MainActiveTime { get; private set; }
    public TimeSpan Remaining => Current?.Duration is { } duration ? duration - PhaseActiveTime : TimeSpan.Zero;
    public (TimeSpan Active, TimeSpan Duration)? PhaseProgress =>
        Current?.Duration is { } duration ? (PhaseActiveTime, duration) : null;

    // The caller supplies elapsed monotonic time, allowing deterministic simulation.
    public void Advance(TimeSpan elapsed, Action<RunPhase?, TimeSpan>? phaseChanged = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(elapsed, TimeSpan.Zero);
        if (IsPaused) return;
        var processed = TimeSpan.Zero;
        while (elapsed > TimeSpan.Zero && Current is { } phase)
        {
            var consumed = phase.EndsOnCommand || elapsed < Remaining ? elapsed : Remaining;
            PhaseActiveTime += consumed;
            TotalActiveTime += consumed;
            if (phase.Kind is RunPhase.Work or RunPhase.Recovery)
                MainActiveTime += consumed;
            elapsed -= consumed;
            processed += consumed;
            if (!phase.EndsOnCommand && Remaining == TimeSpan.Zero)
            {
                FinishPhase();
                phaseChanged?.Invoke(Current?.Kind, processed);
            }
        }
    }

    public bool Pause()
    {
        if (IsFinished || PauseReason == PauseReason.Manual) return false;
        PauseReason = PauseReason.Manual;
        return true;
    }

    public bool Resume()
    {
        if (!IsPaused) return false;
        PauseReason = PauseReason.None;
        return true;
    }

    public bool PauseAutomatically(TimeSpan excludedActiveTime, int expectedPhaseIndex)
    {
        if (IsFinished || IsPaused || index != expectedPhaseIndex || Current?.Kind == RunPhase.Recovery ||
            excludedActiveTime != TimeSpan.FromSeconds(10) || PhaseActiveTime < excludedActiveTime)
        {
            return false;
        }

        PhaseActiveTime -= excludedActiveTime;
        TotalActiveTime -= excludedActiveTime;

        if (Current?.Kind == RunPhase.Work) MainActiveTime -= excludedActiveTime;

        PauseReason = PauseReason.Automatic;

        return true;
    }

    public bool ResumeAutomatically()
    {
        if (PauseReason != PauseReason.Automatic) return false;

        PauseReason = PauseReason.None;

        return true;
    }

    public bool Extend()
    {
        if (Current is { Kind: RunPhase.Warmup or RunPhase.Cooldown } phase)
        {
            phases[index] = phase with { Duration = phase.Duration + TimeSpan.FromMinutes(1) };
            return true;
        }
        return false;
    }

    public bool SkipPreparation()
    {
        if (Current?.Kind is not (RunPhase.Warmup or RunPhase.Cooldown)) return false;
        FinishPhase();
        return true;
    }

    public bool FinishManualPhase()
    {
        if (Current?.EndsOnCommand != true)
            return false;

        FinishPhase();
        return true;
    }

    public bool TryEndEarly()
    {
        if (Current is not { EndsOnCommand: false }) return false;

        EndedEarly = true;
        PauseReason = PauseReason.None;
        return true;
    }

    private void FinishPhase()
    {
        completed.Add(new CompletedPhase(phases[index], PhaseActiveTime));
        index++;
        PhaseActiveTime = TimeSpan.Zero;
        if (IsFinished) PauseReason = PauseReason.None;
    }

    public static TimedSession Continuous(TimeSpan duration, int targetRpe) =>
        new([new TimedPhase(RunPhase.Work, duration, targetRpe)]);

    public static TimedSession Intervals(int repetitions, TimeSpan work, TimeSpan recovery,
        int workRpe, int recoveryRpe, TimeSpan warmup, TimeSpan cooldown)
    {
        if (repetitions < 1 || warmup < TimeSpan.Zero || cooldown < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(repetitions));
        var plan = new List<TimedPhase>();
        if (warmup > TimeSpan.Zero) plan.Add(new(RunPhase.Warmup, warmup, recoveryRpe));
        for (var repetition = 0; repetition < repetitions; repetition++)
        {
            plan.Add(new(RunPhase.Work, work, workRpe));
            if (repetition < repetitions - 1)
                plan.Add(new(RunPhase.Recovery, recovery, recoveryRpe));
        }
        if (cooldown > TimeSpan.Zero) plan.Add(new(RunPhase.Cooldown, cooldown, recoveryRpe));
        return new TimedSession(plan);
    }
}
