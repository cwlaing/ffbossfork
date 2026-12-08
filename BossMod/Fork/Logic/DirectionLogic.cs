namespace BossMod.Fork;

// FORK: turns "you're standing in something" + "the nearest safe spot is there" into a Cactbot-style direction word.
// Pure maths (no game types), unit tested.
public static class DirectionLogic
{
    // player, safe target and boss positions; bossForward is the boss's facing as a unit vector
    public static CalloutId Classify(Vector2 player, Vector2 target, Vector2 boss, Vector2 bossForward, float bossRadius)
    {
        var move = target - player;
        if (move.LengthSquared() < 1.5f * 1.5f)
        {
            return CalloutId.GetOut; // the safe spot is right next to us: nothing smarter to say
        }

        var toPlayer = player - boss;
        var toTarget = target - boss;
        var dPlayer = toPlayer.Length();
        var dTarget = toTarget.Length();

        // mostly a change in distance from the boss: in or out
        var radial = dTarget - dPlayer;
        var regionPlayer = Region(toPlayer, bossForward, dPlayer, bossRadius);
        var regionTarget = Region(toTarget, bossForward, dTarget, bossRadius);
        if (regionTarget != regionPlayer && regionTarget != CalloutId.None)
        {
            // e.g. from in front of the boss to behind it; when both moves happen, the bigger one wins
            if (MathF.Abs(radial) < move.Length() * 0.7f)
            {
                return regionTarget;
            }
        }
        if (radial < -3 && dTarget < bossRadius + 8)
        {
            return CalloutId.GetIn;
        }
        if (radial > 3)
        {
            return CalloutId.GetOut;
        }
        return regionTarget is CalloutId.None || regionTarget == regionPlayer ? CalloutId.GetOut : regionTarget;
    }

    // which side of the boss a point is on; None when it's basically under the boss
    public static CalloutId Region(Vector2 fromBoss, Vector2 bossForward, float distance, float bossRadius)
    {
        if (distance < MathF.Max(1f, bossRadius * 0.5f))
        {
            return CalloutId.None;
        }
        var cos = Vector2.Dot(fromBoss / distance, Vector2.Normalize(bossForward));
        return cos > 0.5f ? CalloutId.Front : cos < -0.5f ? CalloutId.Behind : CalloutId.Sides; // 60 degree front/back, the rest is sides
    }
}
