// Real input and physics: demonstrate both the losing instinct and the learned counter.
var game = UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClocksieGame>();
var opening = game.Opening;
var all = UnityEngine.Object.FindObjectsByType<OopsieClocksie.TimeEncounter>(UnityEngine.FindObjectsSortMode.None);
OopsieClocksie.TimeEncounter Find(OopsieClocksie.TimeInfluence kind) { foreach (var e in all) if (e.kind == kind) return e; throw new System.Exception("Missing encounter " + kind); }
var freeze = Find(OopsieClocksie.TimeInfluence.JumpFreeze); var haste = Find(OopsieClocksie.TimeInfluence.JumpHaste); var slow = Find(OopsieClocksie.TimeInfluence.CrushingSlow);
var checks = new System.Collections.Generic.List<string>();
void Check(bool pass, string label) { if (!pass) throw new System.Exception("FAILED: " + label + " / " + game.State + " at " + game.player.Body.position + " influence " + game.player.Influence); checks.Add(label); }
void Input(bool right = false, bool left = false, bool jump = false)
{
    var keys = new System.Collections.Generic.List<UnityEngine.InputSystem.Key>();
    if (right) keys.Add(UnityEngine.InputSystem.Key.D); if (left) keys.Add(UnityEngine.InputSystem.Key.A); if (jump) keys.Add(UnityEngine.InputSystem.Key.Space);
    UnityEngine.InputSystem.InputSystem.QueueStateEvent(UnityEngine.InputSystem.Keyboard.current, new UnityEngine.InputSystem.LowLevel.KeyboardState(keys.ToArray()));
}
async System.Threading.Tasks.Task Wait(System.Func<bool> condition, float timeout, string label)
{
    double deadline = UnityEngine.Time.realtimeSinceStartupAsDouble + timeout;
    while (!condition() && UnityEngine.Time.realtimeSinceStartupAsDouble < deadline) await System.Threading.Tasks.Task.Delay(5);
    Check(condition(), label);
}
async System.Threading.Tasks.Task Hold(float seconds, bool right = false, bool left = false, bool jump = false)
{
    Input(right, left, jump); float target = UnityEngine.Time.time + seconds;
    while (UnityEngine.Time.time < target && game.State == OopsieClocksie.RunState.Running) await System.Threading.Tasks.Task.Delay(5);
}
async System.Threading.Tasks.Task Reset(float x)
{ Input(); game.PrepareNewRun(); game.StartGameplay(); game.player.ResetAt(new UnityEngine.Vector2(x, 1)); await Hold(.18f); }
void Capture(string name)
{
    var prior = UnityEngine.RenderTexture.active; UnityEngine.RenderTexture.active = game.View;
    var image = new UnityEngine.Texture2D(640, 360, UnityEngine.TextureFormat.RGBA32, false);
    image.ReadPixels(new UnityEngine.Rect(0, 0, 640, 360), 0, 0); image.Apply(); UnityEngine.RenderTexture.active = prior;
    var background = image.GetPixels32(); var overlay = game.GetComponent<OopsieClocksie.PixelHud>().Frame.GetPixels32();
    for (int i = 0; i < background.Length; i++)
    { int a = overlay[i].a; if (a == 0) continue; var b = background[i]; var f = overlay[i]; background[i] = new UnityEngine.Color32((byte)((f.r * a + b.r * (255 - a)) / 255), (byte)((f.g * a + b.g * (255 - a)) / 255), (byte)((f.b * a + b.b * (255 - a)) / 255), 255); }
    image.SetPixels32(background); image.Apply();
    System.IO.File.WriteAllBytes("Verification/Encounters/" + name + ".png", UnityEngine.ImageConversion.EncodeToPNG(image)); UnityEngine.Object.Destroy(image);
}
System.IO.Directory.CreateDirectory("Verification/Encounters");
try
{
    Check(all.Length == 3, "three specific ambushes exist");
    await Reset(10.5f); await Hold(1.1f, right: true, jump: true);
    Check(game.State == OopsieClocksie.RunState.Dead && freeze.Triggered, "freeze: blindly holding right dies");
    float firstDeathX = game.player.Body.position.x;
    await System.Threading.Tasks.Task.Delay(260); Check(game.Soul.enabled, "death releases a soul"); Capture("soul-return");
    await Wait(() => game.State == OopsieClocksie.RunState.Running, 2.5f, "soul returns and player reforms");
    Check(UnityEngine.Mathf.Abs(game.player.Body.position.x - 3) < .2f, "soul returns to the saved spawn");

    await Reset(10.5f); Input(right: true, jump: true);
    await Wait(() => freeze.Active, .5f, "freeze: jump triggers the ambush"); Capture("freeze");
    await Hold(.68f, left: true, jump: true);
    Check(game.State == OopsieClocksie.RunState.Running && game.player.Body.position.x < 10, "freeze: countersteering escapes");
    Check(!freeze.Active && freeze.Triggered, "freeze: one-shot teeth retract after the suspended jump");
    await Hold(.35f); Input(right: true);
    await Wait(() => game.player.Body.position.x >= 12.55f || game.State == OopsieClocksie.RunState.Dead, 2, "freeze: return to the lip");
    await Hold(.92f, right: true, jump: true);
    Check(game.State == OopsieClocksie.RunState.Running && game.player.Body.position.x > 18.2f, "freeze: learned second jump crosses the gap");

    await Reset(10.5f); await Hold(1.1f, right: true, jump: true);
    Check(game.State == OopsieClocksie.RunState.Dead && UnityEngine.Mathf.Abs(game.player.Body.position.x - firstDeathX) < .3f, "freeze: failed retry repeats the same trap");

    await Reset(40.5f); await Hold(1, right: true, jump: true);
    Check(game.State == OopsieClocksie.RunState.Dead && haste.Triggered && game.player.Body.position.x > 47, "haste: full jump hits the upper teeth");
    await Reset(40.5f); await Hold(.07f, right: true, jump: true); await Hold(.90f, right: true);
    Check(game.State == OopsieClocksie.RunState.Running && game.player.Body.position.x > 49.3f, "haste: short hop clears the ground spike and upper wall"); Capture("short-hop");
    Check(haste.Triggered && !haste.Active, "haste ends on landing, not on a repeating cooldown");

    await Reset(78.95f); Input(right: true);
    await Wait(() => slow.Active, .5f, "slow: walking triggers approaching teeth");
    await Hold(.18f, left: true);
    Check(game.player.Body.linearVelocity.x >= -.1f, "slow: retreat is blocked");
    await Hold(1.3f, left: true);
    Check(game.State == OopsieClocksie.RunState.Dead, "slow: trying to retreat gets caught");
    await Reset(78.95f); Input(right: true);
    await Wait(() => slow.Active, .5f, "slow: retry starts the same ambush");
    await Hold(.82f, right: true, jump: true);
    Check(game.State == OopsieClocksie.RunState.Running && game.player.Body.position.y > 2.25f && !slow.Active, "slow: jumping onto the refuge releases the restraint");
    await Hold(1.05f);
    Check(game.State == OopsieClocksie.RunState.Running, "slow: approaching teeth pass below the refuge"); Capture("refuge");

    var result = "PASSED " + checks.Count + " encounter learning checks\n" + string.Join("\n", checks);
    System.IO.File.WriteAllText("Verification/Encounters/result.txt", result);
    return result;
}
finally { Input(); opening.ReturnToMenu(); }
