namespace BossMod.Fork;

// FORK: decides whether the "Cur: X in Ns" mechanic timer line is worth showing.
// Modules without a real timeline use a single placeholder state ("Enrage", 10000 s) that shows as "Enrage in 9999.0s".
public static class TimerFilter
{
    // states this long are placeholders, not real mechanics
    public const float PlaceholderDuration = 1000;

    public static bool ShouldShow(float stateDuration, float timeLeft, bool hideFar, float maxSeconds)
    {
        if (stateDuration >= PlaceholderDuration)
        {
            return false;
        }
        return !hideFar || timeLeft <= maxSeconds;
    }
}
