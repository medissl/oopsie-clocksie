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
int originalUnlocked = UnityEngine.PlayerPrefs.GetInt("Clocksie.UnlockedLevel", 0);
try
{
    game.Opening.ReturnToMenu(); UnityEngine.PlayerPrefs.SetInt("Clocksie.IntroSeen", 0); await System.Threading.Tasks.Task.Delay(400);
    Check(game.State == OopsieClocksie.RunState.Title, "boots to menu");
    Check(!game.Opening.ChoiceEnabled(1), "Continue locked before story");
    UnityEngine.InputSystem.InputSystem.QueueStateEvent(keyboard, new UnityEngine.InputSystem.LowLevel.KeyboardState(UnityEngine.InputSystem.Key.DownArrow));
    await System.Threading.Tasks.Task.Delay(100); Input();
    Check(game.Opening.Selected == 2, "keyboard skips locked Continue");
    game.Opening.Back(); game.Opening.ActivateChoice(0);
    Check(game.State == OopsieClocksie.RunState.Intro, "Start enters full-screen intro");
    float[] times={.7f,4.8f,6.5f,7.8f,9.05f,9.95f,10.50f,11.8f,14.7f,16.8f,18.7f,21.5f,24.1f,27.5f,29.4f,31.2f,33.2f};
    string[] names={"blink","bedroom","glance","wake","grab","windup","impact","shatter","window","god-arrival","god-introduction","child","throne","threat","departure","shock","fade"};
    for(int i=0;i<times.Length;i++) {
        await Wait(()=>game.Opening.IntroTime>=times[i],45,"intro shot "+names[i]); Capture("intro-"+names[i]);
    }
    await Wait(()=>game.State==OopsieClocksie.RunState.Running,3,"intro automatically reaches gameplay");
    Check(game.Opening.HasSeenIntro && game.Opening.ChoiceEnabled(1),"Continue unlocks after intro");
    Check(!game.god.gameObject.activeSelf,"god absent from gameplay");
    await Hold(.8f);
    var pixels=game.GetComponent<OopsieClocksie.PixelHud>().Frame.GetPixels32();int extra=0;
    for(int y=0;y<330;y++)for(int x=0;x<640;x++)if(pixels[y*640+x].a!=0)extra++;
    Check(extra==0,"gameplay HUD leaves screen free of control, timer and ability panels");
    game.TogglePause();Check(game.State==OopsieClocksie.RunState.Paused && UnityEngine.Time.timeScale==0,"pause freezes simulation");
    game.Opening.ReturnToMenu();Check(UnityEngine.Time.timeScale==1,"menu restores time scale");
    await System.Threading.Tasks.Task.Delay(200);Capture("return-menu");
    game.Opening.OpenLevels();Check(game.Opening.Page==OopsieClocksie.MenuPage.Levels,"Continue opens level picker");
    await System.Threading.Tasks.Task.Delay(100);Capture("level-picker");
    game.Opening.ActivateChoice(0);Check(game.State==OopsieClocksie.RunState.Running,"unlocked level starts without story replay");
    game.Opening.ReturnToMenu();game.Opening.BeginIntro();await System.Threading.Tasks.Task.Delay(100);game.Opening.CompleteIntro();
    Check(game.State==OopsieClocksie.RunState.Running,"intro skip transitions cleanly");
    string result="PASSED "+checks.Count+" opening checks\n"+string.Join("\n",checks);
    System.IO.File.WriteAllText("Verification/Current/opening-result.txt",result);return result;
}
finally
{
    Input(); game.Opening.ReturnToMenu(); game.SetBgmVolume(originalBgm); game.SetSfxVolume(originalSfx); if (game.Muted != originalMuted) game.ToggleMute();
    UnityEngine.PlayerPrefs.SetInt("Clocksie.UnlockedLevel", originalUnlocked); UnityEngine.PlayerPrefs.SetInt("Clocksie.IntroSeen", originalSeen); UnityEngine.PlayerPrefs.Save();
    UnityEngine.InputSystem.InputSystem.RemoveDevice(keyboard); if (physicalEnabled) UnityEngine.InputSystem.InputSystem.EnableDevice(physicalKeyboard); if (physicalKeyboard != null) physicalKeyboard.MakeCurrent();
    systemSettings.backgroundBehavior = previousBackground; systemSettings.editorInputBehaviorInPlayMode = previousEditorInput;
}

