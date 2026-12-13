// A complete learned run, using only keyboard input after the initial fresh-run reset.
var game = UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClocksieGame>();
var checks = new System.Collections.Generic.List<string>();
void Check(bool condition, string label) { if (!condition) throw new System.Exception("FAILED: " + label + " at " + game.player.Body.position + " / " + game.State + " / " + game.player.Influence); checks.Add(label); }
void Input(bool right = false, bool left = false, bool jump = false)
{
    var keys = new System.Collections.Generic.List<UnityEngine.InputSystem.Key>();
    if (right) keys.Add(UnityEngine.InputSystem.Key.D); if (left) keys.Add(UnityEngine.InputSystem.Key.A); if (jump) keys.Add(UnityEngine.InputSystem.Key.Space);
    UnityEngine.InputSystem.InputSystem.QueueStateEvent(UnityEngine.InputSystem.Keyboard.current, new UnityEngine.InputSystem.LowLevel.KeyboardState(keys.ToArray()));
}
async System.Threading.Tasks.Task Wait(System.Func<bool> condition, float seconds, string label)
{
    double deadline = UnityEngine.Time.realtimeSinceStartupAsDouble + seconds;
    while (!condition() && game.State == OopsieClocksie.RunState.Running && UnityEngine.Time.realtimeSinceStartupAsDouble < deadline) await System.Threading.Tasks.Task.Delay(5);
    Check(condition(), label);
}
async System.Threading.Tasks.Task Hold(float seconds, bool right = false, bool left = false, bool jump = false)
{
    Input(right, left, jump); float target = UnityEngine.Time.time + seconds;
    while (UnityEngine.Time.time < target && game.State == OopsieClocksie.RunState.Running) await System.Threading.Tasks.Task.Delay(5);
    Check(game.State == OopsieClocksie.RunState.Running || game.State == OopsieClocksie.RunState.Won, "survived input segment");
}
async System.Threading.Tasks.Task Go(float x)
{ Input(right: true); await Wait(() => game.player.Body.position.x >= x, 8, "reached " + x); }
try
{
    game.PrepareNewRun(); game.StartGameplay(); await Hold(.2f);
    await Go(10.5f); Input(right: true, jump: true);
    await Wait(() => game.player.Influence == OopsieClocksie.TimeInfluence.JumpFreeze, .5f, "jump activated freeze");
    await Hold(.68f, left: true, jump: true); await Hold(.35f);
    await Go(12.55f); await Hold(.92f, right: true, jump: true);
    Check(game.player.Body.position.x > 18, "cleared freeze ambush and gap");
    await Go(30); Check(game.CheckpointIndex == 1, "first checkpoint reached on foot");
    await Go(40.5f); await Hold(.07f, right: true, jump: true); await Hold(.9f, right: true);
    Check(game.player.Body.position.x > 49, "short hop cleared haste wall");
    await Go(52.3f); await Hold(.86f, right: true, jump: true);
    await Go(58.5f); await Hold(.86f, right: true, jump: true);
    Check(game.player.Body.position.x > 64, "enemy and ordinary pit cleared");
    await Go(70); Check(game.CheckpointIndex == 2, "second checkpoint reached on foot");
    await Go(78.95f); await Hold(.82f, right: true, jump: true); await Hold(1.05f);
    Check(game.player.Body.position.y > 2.25f && game.player.Influence == OopsieClocksie.TimeInfluence.None, "slow ambush refuge reached");
    await Hold(1.05f, right: true, jump: true);
    await Go(89.3f); await Hold(.78f, right: true, jump: true);
    await Go(94.9f); await Hold(.9f, right: true, jump: true);
    await Go(103.3f); await Hold(.9f, right: true, jump: true);
    Input(right: true); await Wait(() => game.State == OopsieClocksie.RunState.Won, 5, "throne reached through the actual doorway");
    Check(game.Deaths == 0, "all learned counters support a continuous zero-death run");
    var result = "PASSED continuous course run\n" + string.Join("\n", checks);
    System.IO.File.WriteAllText("Verification/Encounters/route-result.txt", result);
    return result;
}
finally { Input(); game.Opening.ReturnToMenu(); }
