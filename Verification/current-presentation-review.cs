// Current UI/audio, enemy feedback, and the reported duplicate pit-death regression.
var game = UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClocksieGame>();
var systemSettings = UnityEngine.InputSystem.InputSystem.settings;
var previousBackground = systemSettings.backgroundBehavior;
var previousEditorInput = systemSettings.editorInputBehaviorInPlayMode;
var physicalKeyboard = UnityEngine.InputSystem.Keyboard.current;
bool physicalEnabled = physicalKeyboard != null && physicalKeyboard.enabled;
systemSettings.backgroundBehavior = UnityEngine.InputSystem.InputSettings.BackgroundBehavior.IgnoreFocus;
systemSettings.editorInputBehaviorInPlayMode = UnityEngine.InputSystem.InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
var keyboard = UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Keyboard>();
if (physicalEnabled) UnityEngine.InputSystem.InputSystem.DisableDevice(physicalKeyboard);
keyboard.MakeCurrent();
float originalBgm = game.BgmVolume, originalSfx = game.SfxVolume;
bool originalMuted = game.Muted;
int originalSeen = UnityEngine.PlayerPrefs.GetInt("Clocksie.IntroSeen", 0);
var checks = new System.Collections.Generic.List<string>();
void Check(bool condition, string label) { if (!condition) throw new System.Exception("FAILED: " + label + " / " + game.State + " at " + game.player.Body.position); checks.Add(label); }
void Input(bool right = false, bool left = false, bool jump = false)
{ var keys = new System.Collections.Generic.List<UnityEngine.InputSystem.Key>(); if (right) keys.Add(UnityEngine.InputSystem.Key.D); if (left) keys.Add(UnityEngine.InputSystem.Key.A); if (jump) keys.Add(UnityEngine.InputSystem.Key.Space); UnityEngine.InputSystem.InputSystem.QueueStateEvent(keyboard, new UnityEngine.InputSystem.LowLevel.KeyboardState(keys.ToArray())); }
async System.Threading.Tasks.Task Wait(System.Func<bool> condition, float timeout, string label)
{ double until = UnityEngine.Time.realtimeSinceStartupAsDouble + timeout; while (!condition() && UnityEngine.Time.realtimeSinceStartupAsDouble < until) await System.Threading.Tasks.Task.Delay(5); Check(condition(), label); }
async System.Threading.Tasks.Task Hold(float seconds, bool right = false, bool left = false, bool jump = false)
{ Input(right, left, jump); float until = UnityEngine.Time.time + seconds; while (UnityEngine.Time.time < until && game.State == OopsieClocksie.RunState.Running) await System.Threading.Tasks.Task.Delay(5); }
void Capture(string name, bool world = false)
{
    var hud = game.GetComponent<OopsieClocksie.PixelHud>();
    if (!world) { System.IO.File.WriteAllBytes("Verification/Current/" + name + ".png", UnityEngine.ImageConversion.EncodeToPNG(hud.Frame)); return; }
    var prior = UnityEngine.RenderTexture.active; UnityEngine.RenderTexture.active = game.View;
    var image = new UnityEngine.Texture2D(640, 360, UnityEngine.TextureFormat.RGBA32, false); image.ReadPixels(new UnityEngine.Rect(0, 0, 640, 360), 0, 0); image.Apply(); UnityEngine.RenderTexture.active = prior;
    var bg = image.GetPixels32(); var fg = hud.Frame.GetPixels32();
    for (int i = 0; i < bg.Length; i++) { int a = fg[i].a; if (a == 0) continue; bg[i] = new UnityEngine.Color32((byte)((fg[i].r * a + bg[i].r * (255 - a)) / 255), (byte)((fg[i].g * a + bg[i].g * (255 - a)) / 255), (byte)((fg[i].b * a + bg[i].b * (255 - a)) / 255), 255); }
    image.SetPixels32(bg); image.Apply(); System.IO.File.WriteAllBytes("Verification/Current/" + name + ".png", UnityEngine.ImageConversion.EncodeToPNG(image)); UnityEngine.Object.Destroy(image);
}
System.IO.Directory.CreateDirectory("Verification/Current");
try
{
    game.Opening.ReturnToMenu(); UnityEngine.PlayerPrefs.SetInt("Clocksie.IntroSeen", 0); await System.Threading.Tasks.Task.Delay(450);
    Capture("menu"); game.Opening.OpenOptions();
    Check(game.Opening.ChoiceCount == 3, "options contain two sliders and Back");
    game.Opening.SetSlider(0, .2f); game.Opening.SetSlider(1, .75f);
    Check(UnityEngine.Mathf.Abs(game.BgmVolume - .2f) < .001f && UnityEngine.Mathf.Abs(game.SfxVolume - .75f) < .001f, "BGM and SFX adjust independently");
    game.Opening.Hover(1);
    UnityEngine.InputSystem.InputSystem.QueueStateEvent(keyboard, new UnityEngine.InputSystem.LowLevel.KeyboardState(UnityEngine.InputSystem.Key.LeftArrow));
    await System.Threading.Tasks.Task.Delay(100); Input();
    Check(UnityEngine.Mathf.Abs(game.SfxVolume - .70f) < .01f, "keyboard adjusts the selected slider");
    await System.Threading.Tasks.Task.Delay(150); Capture("options"); game.Opening.Back();
    game.PrepareNewRun(); game.StartGameplay(); game.player.ResetAt(new UnityEngine.Vector2(80, 1)); await Hold(.15f); float x = game.player.Body.position.x;
    await Hold(.2f, left: true); Check(game.player.Body.position.x < x - .5f, "left steering stays available");

    game.PrepareNewRun(); game.StartGameplay(); game.player.ResetAt(new UnityEngine.Vector2(4.3f, 1)); await Hold(.18f);
    OopsieClocksie.ClockworkEnemy enemy = null;
    foreach (var e in UnityEngine.Object.FindObjectsByType<OopsieClocksie.ClockworkEnemy>(UnityEngine.FindObjectsSortMode.None)) if (e.left < 10) enemy = e;
    await Hold(.34f, right: true, jump: true); Input(jump: true);
    await Wait(() => !enemy.GetComponent<UnityEngine.Collider2D>().enabled || game.State == OopsieClocksie.RunState.Dead, 2, "enemy stomp resolves");
    Check(game.State == OopsieClocksie.RunState.Running && !enemy.GetComponent<UnityEngine.Collider2D>().enabled, "stomp defeats enemy");
    Check(game.ImpactElapsed < 0, "enemy kill uses particles without an impact frame");

    Input(); game.player.ResetAt(new UnityEngine.Vector2(11, 1)); int deaths = game.Deaths;
    await Wait(() => game.State == OopsieClocksie.RunState.Dead, 2, "fall into the real starting pit kills once");
    Check(game.Deaths == deaths + 1 && !game.player.Body.simulated && !game.player.GetComponent<UnityEngine.Collider2D>().enabled, "death suspends player physics and contacts");
    await Wait(() => game.StateTime >= .17f, 1, "fragment stage plays"); Capture("fragments", true);
    Check(!game.Soul.enabled, "failure sting precedes the soul");
    await Wait(() => game.StateTime >= .72f, 1, "soul rise plays"); Check(game.Soul.enabled, "soul emerges after the failure beat"); Capture("soul-rise", true);
    await Wait(() => game.StateTime >= 1.35f, 1, "soul flight plays"); Capture("soul-flight", true);
    await Wait(() => game.RebirthAge >= .10f, 2, "checkpoint halo starts at touchdown"); Capture("halo", true);
    await Wait(() => game.State == OopsieClocksie.RunState.Running, 2, "player reforms at spawn"); await Hold(.4f);
    Check(game.Deaths == deaths + 1 && game.State == OopsieClocksie.RunState.Running && game.player.Body.position.y > 0, "no second death after pit respawn");
    Check(game.player.Body.simulated && game.player.GetComponent<UnityEngine.Collider2D>().enabled && !game.Soul.enabled, "respawn restores a physical player, not a ghost");
    Check(!enemy.GetComponent<UnityEngine.Collider2D>().enabled, "defeated enemy remains defeated across death");

    game.player.ResetAt(new UnityEngine.Vector2(44, 1)); await Hold(.15f); Check(game.CheckpointIndex == 1, "checkpoint saves a safe spawn");
    foreach (float fallX in new[] { 54f, 114.5f })
    {
        Input(); game.player.ResetAt(new UnityEngine.Vector2(fallX, -4.8f)); int priorDeaths = game.Deaths;
        await Wait(() => game.State == OopsieClocksie.RunState.Dead, 1, "deep fall detected at " + fallX);
        await Wait(() => game.State == OopsieClocksie.RunState.Running, 3.5f, "checkpoint return completed at " + fallX); await Hold(.3f);
        Check(game.Deaths == priorDeaths + 1 && UnityEngine.Mathf.Abs(game.player.Body.position.x - 45) < .15f && game.player.Body.position.y > 0, "atomic checkpoint respawn without duplicate death at " + fallX);
    }
    var result = "PASSED " + checks.Count + " presentation and respawn checks\n" + string.Join("\n", checks); System.IO.File.WriteAllText("Verification/Current/presentation-result.txt", result); return result;
}
finally
{
    Input(); game.Opening.ReturnToMenu(); game.SetBgmVolume(originalBgm); game.SetSfxVolume(originalSfx); if (game.Muted != originalMuted) game.ToggleMute();
    UnityEngine.PlayerPrefs.SetInt("Clocksie.IntroSeen", originalSeen); UnityEngine.PlayerPrefs.Save();
    UnityEngine.InputSystem.InputSystem.RemoveDevice(keyboard); if (physicalEnabled) UnityEngine.InputSystem.InputSystem.EnableDevice(physicalKeyboard); if (physicalKeyboard != null) physicalKeyboard.MakeCurrent();
    systemSettings.backgroundBehavior = previousBackground; systemSettings.editorInputBehaviorInPlayMode = previousEditorInput;
}
