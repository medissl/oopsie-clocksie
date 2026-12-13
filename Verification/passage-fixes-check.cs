// Focused physics regressions: items, jump feel, and the two tight chapter-three passages.
var game=UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClocksieGame>();
var settings=UnityEngine.InputSystem.InputSystem.settings;var background=settings.backgroundBehavior;var editorInput=settings.editorInputBehaviorInPlayMode;
var physical=UnityEngine.InputSystem.Keyboard.current;bool physicalEnabled=physical!=null&&physical.enabled;
settings.backgroundBehavior=UnityEngine.InputSystem.InputSettings.BackgroundBehavior.IgnoreFocus;
settings.editorInputBehaviorInPlayMode=UnityEngine.InputSystem.InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
var keyboard=UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Keyboard>();if(physicalEnabled)UnityEngine.InputSystem.InputSystem.DisableDevice(physical);keyboard.MakeCurrent();
var checks=new System.Collections.Generic.List<string>();
void Check(bool pass,string label){if(!pass)throw new System.Exception(label+" / "+game.State+" at "+game.player.Body.position);checks.Add(label);}
void Input(bool right=false,bool jump=false,bool left=false){var keys=new System.Collections.Generic.List<UnityEngine.InputSystem.Key>();if(right)keys.Add(UnityEngine.InputSystem.Key.D);if(jump)keys.Add(UnityEngine.InputSystem.Key.Space);if(left)keys.Add(UnityEngine.InputSystem.Key.A);UnityEngine.InputSystem.InputSystem.QueueStateEvent(keyboard,new UnityEngine.InputSystem.LowLevel.KeyboardState(keys.ToArray()));}
async System.Threading.Tasks.Task Hold(float seconds,bool right=false,bool jump=false,bool left=false){Input(right,jump,left);float until=UnityEngine.Time.time+seconds;while(UnityEngine.Time.time<until&&game.State==OopsieClocksie.RunState.Running)await System.Threading.Tasks.Task.Delay(5);}
async System.Threading.Tasks.Task Wait(System.Func<bool> ready,float seconds,string label){double until=UnityEngine.Time.realtimeSinceStartupAsDouble+seconds;while(!ready()&&UnityEngine.Time.realtimeSinceStartupAsDouble<until)await System.Threading.Tasks.Task.Delay(8);Check(ready(),label);}
async System.Threading.Tasks.Task Move(float x,bool jump=false){Input(true,jump);await Wait(()=>game.player.Body.position.x>=x||game.State!=OopsieClocksie.RunState.Running,3,"movement reaches segment end");Input(jump:jump);Check(game.State==OopsieClocksie.RunState.Running&&game.player.Body.position.x>=x,"passage stays survivable");}
async System.Threading.Tasks.Task Land(){Input();await Hold(.12f);await Wait(()=>game.player.Grounded||game.State!=OopsieClocksie.RunState.Running,2,"land after jump");Check(game.State==OopsieClocksie.RunState.Running,"landing survives");}
void Capture(string name,float x){var camera=game.worldCamera;camera.transform.position=new UnityEngine.Vector3(x,6.5f,-10);camera.Render();var prior=UnityEngine.RenderTexture.active;UnityEngine.RenderTexture.active=game.View;var t=new UnityEngine.Texture2D(640,360,UnityEngine.TextureFormat.RGBA32,false);t.ReadPixels(new UnityEngine.Rect(0,0,640,360),0,0);t.Apply();UnityEngine.RenderTexture.active=prior;System.IO.File.WriteAllBytes("Verification/Current/"+name+".png",UnityEngine.ImageConversion.EncodeToPNG(t));UnityEngine.Object.Destroy(t);}
OopsieClocksie.ChronoBlock Block(float x){foreach(var b in UnityEngine.Object.FindObjectsByType<OopsieClocksie.ChronoBlock>(UnityEngine.FindObjectsSortMode.None))if(UnityEngine.Mathf.Abs(b.transform.position.x-x)<.05f)return b;throw new System.Exception("Missing item block "+x);}
async System.Threading.Tasks.Task Bump(OopsieClocksie.ChronoBlock b){Input();game.player.ResetAt(new UnityEngine.Vector2(b.transform.position.x,.9f));await Hold(.18f);await Hold(.5f,jump:true);Input();await Wait(()=>b.Used,1,"underside collision activates block");}
try{
    game.LoadChapter(3,true);await Wait(()=>UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClocksieGame>()!=null&&UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClocksieGame>().LevelNumber==3,10,"chapter three loads");game=UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClocksieGame>();await Hold(.2f);
    Input();game.player.ResetAt(new UnityEngine.Vector2(8.6f,.9f));await Hold(.18f);await Move(9.2f);await Move(12.6f,true);await Land();
    Check(game.player.Body.position.x>12.5f,"reported second spike plus concealed wall has a real successful crossing");await Move(17.1f,true);await Land();Check(game.State==OopsieClocksie.RunState.Running,"next revealed spike also remains crossable");Capture("fixed-chapter-3-passage",16);
    game.PrepareNewRun();game.StartGameplay();OopsieClocksie.DeceptiveTrap fast=null;foreach(var t in UnityEngine.Object.FindObjectsByType<OopsieClocksie.DeceptiveTrap>(UnityEngine.FindObjectsSortMode.None))if(t.kind==OopsieClocksie.TrapKind.FastCorridor)fast=t;
    game.player.ResetAt(new UnityEngine.Vector2(80.1f,.9f));await Wait(()=>fast.Triggered,1,"fast beat arms");game.player.ResetAt(new UnityEngine.Vector2(78.5f,.9f));await Wait(()=>fast.Age>.82f,2,"far-blade jump window");
    game.player.ResetAt(new UnityEngine.Vector2(83.9f,.9f));await Hold(.14f);await Move(88.4f,true);await Land();Check(game.State==OopsieClocksie.RunState.Running,"fast ceiling and blade have a successful timing window");Capture("fixed-chapter-3",87);
    game.LoadChapter(2,true);await Wait(()=>UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClocksieGame>()!=null&&UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClocksieGame>().LevelNumber==2,10,"chapter two loads");game=UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClocksieGame>();await Hold(.2f);Capture("fixed-chapter-2",64);
    string result="PASSED corrected chapter-three passages\n"+string.Join("\n",checks);System.IO.File.WriteAllText("Verification/Current/passage-fixes-result.txt",result);return result;
}
finally{
    Input();var current=UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClocksieGame>();if(current!=null&&current.Opening!=null)current.Opening.ReturnToMenu();
    UnityEngine.InputSystem.InputSystem.RemoveDevice(keyboard);if(physicalEnabled)UnityEngine.InputSystem.InputSystem.EnableDevice(physical);if(physical!=null)physical.MakeCurrent();settings.backgroundBehavior=background;settings.editorInputBehaviorInPlayMode=editorInput;
    System.IO.File.WriteAllText("Verification/Current/passage-fixes-progress.txt",string.Join("\n",checks));
}


