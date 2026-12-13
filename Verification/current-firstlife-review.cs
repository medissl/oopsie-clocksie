// Live Unity Play-mode checks. No build. Actual input and physics for traversal.
var game = UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClocksieGame>();
var settings = UnityEngine.InputSystem.InputSystem.settings;
var background = settings.backgroundBehavior; var editorInput = settings.editorInputBehaviorInPlayMode;
var physical = UnityEngine.InputSystem.Keyboard.current; bool physicalEnabled = physical != null && physical.enabled;
settings.backgroundBehavior = UnityEngine.InputSystem.InputSettings.BackgroundBehavior.IgnoreFocus;
settings.editorInputBehaviorInPlayMode = UnityEngine.InputSystem.InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
var keyboard = UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Keyboard>();
if (physicalEnabled) UnityEngine.InputSystem.InputSystem.DisableDevice(physical); keyboard.MakeCurrent();
var checks = new System.Collections.Generic.List<string>();
var traps = UnityEngine.Object.FindObjectsByType<OopsieClocksie.DeceptiveTrap>(UnityEngine.FindObjectsSortMode.None);
System.Array.Sort(traps, (a,b) => a.kind.CompareTo(b.kind));
void Check(bool pass, string label) { if (!pass) throw new System.Exception("FAILED " + label + " / " + game.State + " at " + game.player.Body.position); checks.Add(label); }
void Input(bool right=false, bool jump=false, bool left=false) {
    var keys = new System.Collections.Generic.List<UnityEngine.InputSystem.Key>();
    if(right) keys.Add(UnityEngine.InputSystem.Key.D); if(left) keys.Add(UnityEngine.InputSystem.Key.A); if(jump) keys.Add(UnityEngine.InputSystem.Key.Space);
    UnityEngine.InputSystem.InputSystem.QueueStateEvent(keyboard, new UnityEngine.InputSystem.LowLevel.KeyboardState(keys.ToArray()));
}
async System.Threading.Tasks.Task Hold(float seconds, bool right=false, bool jump=false, bool left=false) {
    Input(right,jump,left); float until=UnityEngine.Time.time+seconds;
    while(UnityEngine.Time.time<until && game.State==OopsieClocksie.RunState.Running) await System.Threading.Tasks.Task.Delay(4);
}
async System.Threading.Tasks.Task Move(float target, bool jump=false, float timeout=4) {
    Input(right:true,jump:jump); double deadline=UnityEngine.Time.realtimeSinceStartupAsDouble+timeout;
    while(game.player.Body.position.x<target && game.State==OopsieClocksie.RunState.Running && UnityEngine.Time.realtimeSinceStartupAsDouble<deadline) await System.Threading.Tasks.Task.Delay(4);
    Input(jump:jump); Check(game.State==OopsieClocksie.RunState.Running && game.player.Body.position.x>=target-.1f,"reach " + target);
}
async System.Threading.Tasks.Task Land() {
    Input(jump:true); double deadline=UnityEngine.Time.realtimeSinceStartupAsDouble+2;
    await System.Threading.Tasks.Task.Delay(80);
    while(!game.player.Grounded && game.State==OopsieClocksie.RunState.Running && UnityEngine.Time.realtimeSinceStartupAsDouble<deadline) await System.Threading.Tasks.Task.Delay(4);
    Check(game.State==OopsieClocksie.RunState.Running && game.player.Grounded,"land at " + game.player.Body.position); Input(); await System.Threading.Tasks.Task.Delay(60);
}
void Capture(string name) {
    var prior=UnityEngine.RenderTexture.active; UnityEngine.RenderTexture.active=game.View;
    var image=new UnityEngine.Texture2D(640,360,UnityEngine.TextureFormat.RGBA32,false);
    image.ReadPixels(new UnityEngine.Rect(0,0,640,360),0,0);image.Apply();UnityEngine.RenderTexture.active=prior;
    System.IO.File.WriteAllBytes("Verification/Current/"+name+".png",UnityEngine.ImageConversion.EncodeToPNG(image));UnityEngine.Object.Destroy(image);
}
try {
    game.PrepareNewRun();game.StartGameplay();Check(traps.Length==9,"nine fresh encounters");
    // Traverse the altered course with keyboard input only from here to the throne.
    game.player.ResetAt(new UnityEngine.Vector2(3,1));await Hold(.2f);
    await Move(4.3f);await Move(7.5f,true);await Land();
    await Move(9.1f);await Move(14.2f,true);await Land();
    await Move(14.6f);await Move(20.1f,true);await Land();
    await Move(32.2f);await Move(37.1f,true);await Land();
    await Move(42.3f,true);await Land();await Move(46f);Check(game.CheckpointIndex==1,"first honest checkpoint reached");
    await Move(49.4f,true);await Land();await Move(49.9f);await Move(56.1f,true);await Land();
    await Move(56.5f);await Move(60.5f,true);await Land();
    await Move(61.6f);await Hold(.85f);await Move(65.9f,true);await Land();
    await Move(68.5f);Capture("course-middle");
    // Choose the lower passage after both tips move away from its entrance.
    var echo=traps[5];double beatDeadline=UnityEngine.Time.realtimeSinceStartupAsDouble+5;
    while(UnityEngine.Time.realtimeSinceStartupAsDouble<beatDeadline) {
        float first=echo.primary.GetComponentsInChildren<UnityEngine.SpriteRenderer>()[1].transform.position.x;
        float second=echo.secondary.GetComponentsInChildren<UnityEngine.SpriteRenderer>()[1].transform.position.x;
        if(first>74 && first<75.5f && UnityEngine.Mathf.Cos(echo.Age*2.25f)>0)break;await System.Threading.Tasks.Task.Delay(4);
    }
    await Move(73.7f,true);await Land();
    beatDeadline=UnityEngine.Time.realtimeSinceStartupAsDouble+5;
    while(UnityEngine.Time.realtimeSinceStartupAsDouble<beatDeadline) {
        float second=echo.secondary.GetComponentsInChildren<UnityEngine.SpriteRenderer>()[1].transform.position.x;
        if(second<74 && UnityEngine.Mathf.Cos((echo.Age-.65f)*2.25f)<0)break;await System.Threading.Tasks.Task.Delay(4);
    }
    await Move(79.2f,true);await Land();
    await Move(90.6f);await Move(95.0f,true);await Land();await Move(101.8f);await Land();
    // A fresh shutter rewards continuing underneath; its settled form is crossed above
    // in current-course-review. The same space supports different learned responses.
    await Move(104.0f);await Move(109.8f);await Land();
    await Move(112.0f);await Move(117.7f,true);await Land();Capture("true-throne");
    Input(right:true);double winDeadline=UnityEngine.Time.realtimeSinceStartupAsDouble+3;
    while(game.State==OopsieClocksie.RunState.Running && UnityEngine.Time.realtimeSinceStartupAsDouble<winDeadline)await System.Threading.Tasks.Task.Delay(5);
    Check(game.State==OopsieClocksie.RunState.Won,"real throne completes the course");
    game.PrepareNewRun();for(int i=0;i<traps.Length;i++)Check(!traps[i].Triggered && !traps[i].Settled,"new run resets " + traps[i].kind);
    string result="PASSED "+checks.Count+" course checks\n"+string.Join("\n",checks);System.IO.File.WriteAllText("Verification/Current/firstlife-result.txt",result);return result;
}
finally {
    Input();game.Opening.ReturnToMenu();
    System.IO.File.WriteAllText("Verification/Current/firstlife-progress.txt",string.Join("\n",checks));
    UnityEngine.InputSystem.InputSystem.RemoveDevice(keyboard);if(physicalEnabled)UnityEngine.InputSystem.InputSystem.EnableDevice(physical);if(physical!=null)physical.MakeCurrent();
    settings.backgroundBehavior=background;settings.editorInputBehaviorInPlayMode=editorInput;
}

