// Run from the fresh title screen in Play mode; no player build is needed.
// unity command script eval --file Verification/opening-review.cs --timeout 90
var game = UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClocksieGame>();
var opening = game.Opening;
var hud = game.GetComponent<OopsieClocksie.PixelHud>();
var checks = new System.Collections.Generic.List<string>();
void Check(bool pass, string label) { if (!pass) throw new System.Exception("FAILED: " + label); checks.Add(label); }
void Capture(string name) { System.IO.File.WriteAllBytes("Verification/Opening/" + name + ".png", UnityEngine.ImageConversion.EncodeToPNG(hud.Frame)); }
System.IO.Directory.CreateDirectory("Verification/Opening");
int initialSeen = UnityEngine.PlayerPrefs.GetInt("Clocksie.IntroSeen", 0);
int initialUnlock = UnityEngine.PlayerPrefs.GetInt("Clocksie.UnlockedLevel", 0);
bool initialMuted = game.Muted, initialReduced = game.ReducedMotion;
try
{
    Check(game.State == OopsieClocksie.RunState.Title, "boots into menu");
    UnityEngine.PlayerPrefs.SetInt("Clocksie.IntroSeen", 0);
    if (game.ReducedMotion) game.ToggleMotion();
    await System.Threading.Tasks.Task.Delay(400);
    Check(!opening.ChoiceEnabled(1), "Continue is locked before opening");
    Capture("menu");
    UnityEngine.InputSystem.InputSystem.QueueStateEvent(UnityEngine.InputSystem.Keyboard.current, new UnityEngine.InputSystem.LowLevel.KeyboardState(UnityEngine.InputSystem.Key.DownArrow));
    await System.Threading.Tasks.Task.Delay(100);
    UnityEngine.InputSystem.InputSystem.QueueStateEvent(UnityEngine.InputSystem.Keyboard.current, new UnityEngine.InputSystem.LowLevel.KeyboardState());
    Check(opening.Selected == 2, "keyboard navigation skips locked Continue");
    opening.ActivateChoice(2);
    Check(opening.Page == OopsieClocksie.MenuPage.Options, "Options opens");
    opening.ActivateChoice(0); Check(game.Muted != initialMuted, "sound option toggles"); opening.ActivateChoice(0);
    opening.ActivateChoice(1); Check(game.ReducedMotion, "motion option toggles"); opening.ActivateChoice(1);
    opening.Back();
    opening.BeginIntro();
    Check(game.State == OopsieClocksie.RunState.Intro, "Start begins animation");
    float[] times = { .7f, 4.8f, 6.5f, 7.8f, 9.05f, 9.95f, 10.50f, 11.8f, 14.7f, 16.8f, 18.7f, 21.5f, 27.5f, 29.4f, 31.2f, 33.2f };
    string[] names = { "blink", "bedroom", "glance", "wake", "grab", "windup", "impact", "shatter", "window", "god-arrival", "god-introduction", "child", "threat", "departure", "shock", "fade" };
    double deadline = UnityEngine.Time.realtimeSinceStartupAsDouble + 60;
    for (int i = 0; i < times.Length; i++)
    {
        while (opening.IntroTime < times[i] && UnityEngine.Time.realtimeSinceStartupAsDouble < deadline) await System.Threading.Tasks.Task.Delay(8);
        Check(opening.IntroTime >= times[i], names[i] + " shot advances");
        Capture(names[i]);
    }
    while (game.State == OopsieClocksie.RunState.Intro && UnityEngine.Time.realtimeSinceStartupAsDouble < deadline) await System.Threading.Tasks.Task.Delay(15);
    Check(game.State == OopsieClocksie.RunState.Running, "opening finishes into gameplay automatically");
    Check(opening.HasSeenIntro && opening.ChoiceEnabled(1), "opening unlocks Continue");
    Check(!game.god.gameObject.activeSelf, "god does not follow gameplay");
    await System.Threading.Tasks.Task.Delay(800);
    var pixels = hud.Frame.GetPixels32(); int lowerHudPixels = 0;
    for (int y = 0; y < 330; y++) for (int x = 0; x < 640; x++) if (pixels[y * 640 + x].a != 0) lowerHudPixels++;
    Check(lowerHudPixels == 0, "no bottom controls, lane labels, countdown or ability bars");
    float xBefore = game.player.Body.position.x;
    UnityEngine.InputSystem.InputSystem.QueueStateEvent(UnityEngine.InputSystem.Keyboard.current, new UnityEngine.InputSystem.LowLevel.KeyboardState(UnityEngine.InputSystem.Key.D));
    await System.Threading.Tasks.Task.Delay(230);
    UnityEngine.InputSystem.InputSystem.QueueStateEvent(UnityEngine.InputSystem.Keyboard.current, new UnityEngine.InputSystem.LowLevel.KeyboardState());
    Check(game.player.Body.position.x > xBefore + .5f, "gameplay movement still works");
    game.TogglePause(); Check(game.State == OopsieClocksie.RunState.Paused && UnityEngine.Time.timeScale == 0, "pause works");
    opening.ReturnToMenu(); Check(game.State == OopsieClocksie.RunState.Title && UnityEngine.Time.timeScale == 1, "pause returns to menu");
    await System.Threading.Tasks.Task.Delay(250); Capture("return-menu");
    opening.OpenLevels(); Check(opening.Page == OopsieClocksie.MenuPage.Levels, "Continue opens level picker");
    await System.Threading.Tasks.Task.Delay(100); Capture("level-picker");
    opening.ActivateChoice(0); Check(game.State == OopsieClocksie.RunState.Running, "level picker enters unlocked level");
    game.player.ResetAt(new UnityEngine.Vector2(30, 1)); await System.Threading.Tasks.Task.Delay(120);
    Check(game.CheckpointIndex == 1, "silent checkpoint still works");
    game.player.ResetAt(new UnityEngine.Vector2(43.5f, .8f)); await System.Threading.Tasks.Task.Delay(120);
    Check(game.State == OopsieClocksie.RunState.Dead && game.Deaths == 1, "physical spike death still works");
    await System.Threading.Tasks.Task.Delay(1700);
    Check(game.State == OopsieClocksie.RunState.Running && UnityEngine.Mathf.Abs(game.player.Body.position.x - 31) < .1f, "checkpoint retry still works");
    opening.ReturnToMenu(); opening.BeginIntro(); await System.Threading.Tasks.Task.Delay(60); opening.CompleteIntro();
    Check(game.State == OopsieClocksie.RunState.Running, "intro skip is a clean gameplay transition");
    var result = "PASSED " + checks.Count + " opening and regression checks\n" + string.Join("\n", checks);
    System.IO.File.WriteAllText("Verification/Opening/result.txt", result);
    return result;
}
finally
{
    UnityEngine.InputSystem.InputSystem.QueueStateEvent(UnityEngine.InputSystem.Keyboard.current, new UnityEngine.InputSystem.LowLevel.KeyboardState());
    UnityEngine.PlayerPrefs.SetInt("Clocksie.IntroSeen", initialSeen);
    UnityEngine.PlayerPrefs.SetInt("Clocksie.UnlockedLevel", initialUnlock);
    if (game.Muted != initialMuted) game.ToggleMute(); if (game.ReducedMotion != initialReduced) game.ToggleMotion();
    UnityEngine.PlayerPrefs.Save(); opening.ReturnToMenu();
}
