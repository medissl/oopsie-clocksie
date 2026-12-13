var game = UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClocksieGame>();
var enemy = UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClockworkEnemy>();
var checks = new System.Collections.Generic.List<string>();
void Check(bool pass, string label) { if (!pass) throw new System.Exception("FAILED: " + label + " at " + game.player.Body.position + " / " + game.State); checks.Add(label); }
void Input(bool right = false, bool jump = false)
{ var keys = new System.Collections.Generic.List<UnityEngine.InputSystem.Key>(); if (right) keys.Add(UnityEngine.InputSystem.Key.D); if (jump) keys.Add(UnityEngine.InputSystem.Key.Space); UnityEngine.InputSystem.InputSystem.QueueStateEvent(UnityEngine.InputSystem.Keyboard.current, new UnityEngine.InputSystem.LowLevel.KeyboardState(keys.ToArray())); }
async System.Threading.Tasks.Task Delay(float seconds)
{ float until = UnityEngine.Time.time + seconds; while (UnityEngine.Time.time < until && game.State == OopsieClocksie.RunState.Running) await System.Threading.Tasks.Task.Delay(5); }
try
{
    game.PrepareNewRun(); game.StartGameplay(); game.player.ResetAt(new UnityEngine.Vector2(52, 1)); Input(); await Delay(.2f);
    Input(right: true); double deadline = UnityEngine.Time.realtimeSinceStartupAsDouble + 2;
    while (game.State == OopsieClocksie.RunState.Running && UnityEngine.Time.realtimeSinceStartupAsDouble < deadline) await System.Threading.Tasks.Task.Delay(4);
    Check(game.State == OopsieClocksie.RunState.Dead && game.ImpactElapsed >= 0, "side collision produces an impact frame");
    await System.Threading.Tasks.Task.Delay(240); Check(game.Soul.enabled, "enemy death releases the checkpoint soul");
    game.PrepareNewRun(); game.StartGameplay(); game.player.ResetAt(new UnityEngine.Vector2(52.3f, 1)); Input(); await Delay(.2f);
    Input(right: true, jump: true); await Delay(.36f); Input(jump: true);
    deadline = UnityEngine.Time.realtimeSinceStartupAsDouble + 2;
    while (enemy.GetComponent<UnityEngine.Collider2D>().enabled && game.State == OopsieClocksie.RunState.Running && UnityEngine.Time.realtimeSinceStartupAsDouble < deadline) await System.Threading.Tasks.Task.Delay(4);
    Check(game.State == OopsieClocksie.RunState.Running && !enemy.GetComponent<UnityEngine.Collider2D>().enabled, "falling stomp defeats the enemy");
    Check(game.player.Body.linearVelocity.y > 0 && game.ImpactElapsed >= 0, "stomp has bounce and an impact frame");
    var result = "PASSED " + checks.Count + " enemy feedback checks\n" + string.Join("\n", checks);
    System.IO.File.WriteAllText("Verification/Encounters/impact-result.txt", result); return result;
}
finally { Input(); game.Opening.ReturnToMenu(); }
