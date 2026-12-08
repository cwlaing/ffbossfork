namespace BossMod.Fork;

// FORK: the practice drills. Times are seconds from "/bmc practice N". Positions are relative to where the player
// stood when the drill started. Angles: 0 = south, 90 = east (BMR convention).
public static class PracticeScenarios
{
    public static readonly string[] Names =
    [
        "",
        "Three overlapping circle waves",
        "Line + donut, then a cone sequence",
        "Full cover: step into the spot that just went off",
        "Callouts only",
        "Every callout type (just stand still)",
        "Follow the calls: boss cleaves",
    ];

    public static void Build(int scenario, PracticeModule module, PracticeAOEs waves, CalloutOverlay callouts, DateTime t0, Random rng)
    {
        var c = module.Center;
        DateTime T(double s) => t0.AddSeconds(s);
        WDir Dir(float deg) => deg.Degrees().ToDirection();
        float RandDeg() => rng.Next(0, 8) * 45f;

        switch (scenario)
        {
            case 1:
                // two rounds of three waves, 2.5 s apart; three circles per wave, all visible from the start of the round
                for (var round = 0; round < 2; ++round)
                {
                    var show = 12.0 * round;
                    for (var wave = 0; wave < 3; ++wave)
                    {
                        for (var k = 0; k < 3; ++k)
                        {
                            var off = Dir(rng.Next(0, 360)) * (float)(rng.NextDouble() * 11);
                            waves.Add(new AOEShapeCircle(7f), c + off, default, T(show), T(show + 7 + 2.5 * wave));
                        }
                    }
                }
                waves.EndAt = T(12 + 7 + 5 + 1.5);
                break;

            case 2:
                {
                    // line through the middle and a donut at the same time: safe = close to the middle, beside the line
                    var lineDeg = RandDeg();
                    waves.Add(new AOEShapeRect(40f, 4f), c - Dir(lineDeg) * 20f, lineDeg.Degrees(), T(0), T(7));
                    waves.Add(new AOEShapeDonut(6f, 30f), c, default, T(0), T(7));
                    // then three 90-degree cones from the middle, turning the same way each time
                    var coneDeg = RandDeg();
                    var step = rng.Next(2) == 0 ? 90f : -90f;
                    for (var i = 0; i < 3; ++i)
                    {
                        waves.Add(new AOEShapeCone(30f, 45f.Degrees()), c, (coneDeg + step * i).Degrees(), T(7.2), T(11 + 2.5 * i));
                    }
                    waves.EndAt = T(16 + 1.5);
                }
                break;

            case 3:
                // half the arena, then the other half 2 s later: nowhere is safe for both, so wait on one side, then step across
                for (var round = 0; round < 2; ++round)
                {
                    var deg = RandDeg() + 90f * round;
                    var show = 11.0 * round;
                    waves.Add(new AOEShapeRect(30f, 30f), c, deg.Degrees(), T(show), T(show + 7));
                    waves.Add(new AOEShapeRect(30f, 30f), c, (deg + 180f).Degrees(), T(show), T(show + 9));
                }
                waves.EndAt = T(11 + 9 + 1.5);
                break;

            case 4:
                {
                    // every callout type once, through the same overlay (and voice) a real fight uses
                    CalloutId[] ids = [CalloutId.Stack, CalloutId.Spread, CalloutId.LookAway, CalloutId.Knockback, CalloutId.Tower, CalloutId.GetIn, CalloutId.Behind, CalloutId.GetOut, CalloutId.Tankbuster, CalloutId.Raidwide];
                    for (var i = 0; i < ids.Length; ++i)
                    {
                        callouts.Inject(new(ids[i], null), t0, 2.5, 1 + 3 * i);
                    }
                    waves.EndAt = T(1 + 3 * ids.Length);
                }
                break;

            case 5:
                {
                    // every callout type, one after the other, through the real BossMod component types; a caption says what's being tested.
                    // The boss stands 8 yalms north of you, facing you, so you're "in front" of it for the direction tests.
                    module.PlaceBoss(new WDir(0, -8), 0f.Degrees());
                    var boss = c + new WDir(0, -8);
                    const double step = 6.5;
                    var i = 0;
                    void Step(string caption, Action<PracticeTimed> setup)
                    {
                        var start = 1 + step * i++;
                        module.Captions.Add((T(start), T(start + step), $"Testing {i}/28: {caption}"));
                        setup(new(T(start + 0.5), T(start + 5.5)));
                    }
                    Step("RAIDWIDE - damage to the whole party", t => module.Damage.Raidwides.Add(t));
                    Step("TANKBUSTER - big hit on a tank", t => module.Damage.TankbustersOnMe.Add(t));
                    Step("SPREAD - spread marker on you", t => module.StackSpread.SpreadsOnMe.Add(t));
                    Step("STACK ON YOU - stack marker on you", t => module.StackSpread.StacksOnMe.Add(t));
                    Step("AWAY FROM PARTY - a baited AoE on you", t => module.Baits.OnMe.Add(t));
                    Step("LOOK AWAY - gaze from the boss", t => module.Gaze.Eyes.Add(t));
                    Step("KNOCKBACK - from the boss", t => module.Knockbacks.Pushes.Add(t));
                    Step("TAKE TOWER - a tower under you", t => module.Towers.Script.Add((t, c)));
                    Step("GO BEHIND - big frontal cleave, you're in front", t => waves.Add(new AOEShapeCone(30f, 135f.Degrees()), boss, 0f.Degrees(), t.Show, t.At));
                    Step("GO TO SIDES - front and back cleaves", t =>
                    {
                        waves.Add(new AOEShapeCone(30f, 60f.Degrees()), boss, 0f.Degrees(), t.Show, t.At);
                        waves.Add(new AOEShapeCone(30f, 60f.Degrees()), boss, 180f.Degrees(), t.Show, t.At);
                    });
                    Step("GET IN - donut around the boss", t => waves.Add(new AOEShapeDonut(5f, 30f), boss, default, t.Show, t.At));
                    Step("GET OUT - circle around the boss", t => waves.Add(new AOEShapeCircle(13f), boss, default, t.Show, t.At));
                    Step("STOP EVERYTHING - don't move, cast or attack when it hits 0", t => module.StayMove.OnMe.Add((Components.StayMove.Requirement.Stay, t)));
                    Step("DON'T MOVE - stand still at 0 (attacking is fine)", t => module.StayMove.OnMe.Add((Components.StayMove.Requirement.Stay2, t)));
                    Step("MOVE - keep moving at 0", t => module.StayMove.OnMe.Add((Components.StayMove.Requirement.Move, t)));
                    Step("ESUNA - a party member has a cleansable debuff", t => callouts.Inject(new(CalloutId.Esuna, null, "ESUNA: TEST"), t0, 4.5, (t.Show - t0).TotalSeconds));
                    // the rest come from fight text or the AI hints; shown here the same way they look in a real fight
                    void Say(string caption, CalloutId id, string? text = null) => Step(caption, t => callouts.Inject(new(id, null, text), t0, 4.5, (t.Show - t0).TotalSeconds));
                    Say("GRAB TETHER - take a tether onto yourself", CalloutId.GrabTether);
                    Say("STRETCH TETHER - move away from its other end", CalloutId.StretchTether);
                    Say("PASS TETHER - give your tether to someone else", CalloutId.PassTether);
                    Say("BREAK TETHER - get far enough apart to snap it", CalloutId.BreakTether);
                    Say("HIDE - get behind something (line of sight)", CalloutId.Hide);
                    Say("KITE - lead the thing chasing you away", CalloutId.Kite);
                    Say("PROVOKE - tank swap, take the boss", CalloutId.Provoke);
                    Say("PASS AGGRO - tank swap, let the other tank take it", CalloutId.PassAggro);
                    Say("INTERRUPT - real fights: tanks and Bard/Machinist/Dancer only", CalloutId.Interrupt);
                    Say("HEAL TO FULL - Doom: be at 100% HP before it ends", CalloutId.HealToFull);
                    Say("CLEANSE YOURSELF - get this debuff removed", CalloutId.CleanseYourself);
                    Say("KILL ADDS - off by default; turn it on in /bmc calls to see it", CalloutId.KillAdds, "KILL: TEST ADD");
                    waves.EndAt = T(1 + step * i);
                }
                break;

            case 6:
                {
                    // the boss cleaves eight times; move where the callout says. HIT! if you're still in it when it goes off
                    module.PlaceBoss(new WDir(0, -6), 0f.Degrees());
                    var boss = c + new WDir(0, -6);
                    for (var k = 0; k < 8; ++k)
                    {
                        var show = 1.0 + 5.0 * k;
                        var at = show + 4.5;
                        switch (rng.Next(5))
                        {
                            case 0: // safe behind
                                waves.Add(new AOEShapeCone(30f, 135f.Degrees()), boss, 0f.Degrees(), T(show), T(at));
                                break;
                            case 1: // safe in front
                                waves.Add(new AOEShapeCone(30f, 135f.Degrees()), boss, 180f.Degrees(), T(show), T(at));
                                break;
                            case 2: // safe on the sides
                                waves.Add(new AOEShapeCone(30f, 60f.Degrees()), boss, 0f.Degrees(), T(show), T(at));
                                waves.Add(new AOEShapeCone(30f, 60f.Degrees()), boss, 180f.Degrees(), T(show), T(at));
                                break;
                            case 3: // safe under the boss
                                waves.Add(new AOEShapeDonut(5f, 30f), boss, default, T(show), T(at));
                                break;
                            default: // safe away from the boss
                                waves.Add(new AOEShapeCircle(12f), boss, default, T(show), T(at));
                                break;
                        }
                    }
                    waves.EndAt = T(1 + 5.0 * 8 + 1.5);
                }
                break;
        }
    }
}
