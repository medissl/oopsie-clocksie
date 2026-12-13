// Focused encounter checks, not repeated whole-course playthroughs.
var checks=new System.Collections.Generic.List<string>();
void Check(bool pass,string label){if(!pass)throw new System.Exception(label);checks.Add(label);System.IO.File.WriteAllText("Verification/Current/campaign-play-progress.txt",string.Join("\n",checks));}
var saved=new System.Collections.Generic.Dictionary<string,int>();var keys=new System.Collections.Generic.List<string>{"Clocksie.IntroSeen","Clocksie.UnlockedLevel"};
for(int n=1;n<=5;n++){keys.Add("Clocksie.BestScore."+n);keys.Add("Clocksie.BestCoins."+n);}foreach(var key in keys)if(UnityEngine.PlayerPrefs.HasKey(key))saved[key]=UnityEngine.PlayerPrefs.GetInt(key);
var settings=UnityEngine.InputSystem.InputSystem.settings;var background=settings.backgroundBehavior;var editorInput=settings.editorInputBehaviorInPlayMode;
var physical=UnityEngine.InputSystem.Keyboard.current;bool physicalEnabled=physical!=null&&physical.enabled;
settings.backgroundBehavior=UnityEngine.InputSystem.InputSettings.BackgroundBehavior.IgnoreFocus;settings.editorInputBehaviorInPlayMode=UnityEngine.InputSystem.InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
var keyboard=UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Keyboard>();if(physicalEnabled)UnityEngine.InputSystem.InputSystem.DisableDevice(physical);keyboard.MakeCurrent();
OopsieClocksie.ClocksieGame Current()=>UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClocksieGame>();
var game=Current();
void Input(int horizontal=0,bool jump=false){var list=new System.Collections.Generic.List<UnityEngine.InputSystem.Key>();if(horizontal>0)list.Add(UnityEngine.InputSystem.Key.D);if(horizontal<0)list.Add(UnityEngine.InputSystem.Key.A);if(jump)list.Add(UnityEngine.InputSystem.Key.Space);UnityEngine.InputSystem.InputSystem.QueueStateEvent(keyboard,new UnityEngine.InputSystem.LowLevel.KeyboardState(list.ToArray()));}
async System.Threading.Tasks.Task Wait(System.Func<bool> ready,string label,float seconds=5){double end=UnityEngine.Time.realtimeSinceStartupAsDouble+seconds;while(!ready()&&UnityEngine.Time.realtimeSinceStartupAsDouble<end)await System.Threading.Tasks.Task.Delay(10);Check(ready(),label);}
async System.Threading.Tasks.Task Load(int n){Input();Current().LoadChapter(n,true);await Wait(()=>Current()!=null&&Current().LevelNumber==n&&Current().State==OopsieClocksie.RunState.Running,"chapter "+n+" starts",12);game=Current();}
async System.Threading.Tasks.Task Fresh(float x){Input();game.PrepareNewRun();game.StartGameplay();game.player.ResetAt(new UnityEngine.Vector2(x,.86f));await System.Threading.Tasks.Task.Delay(150);}
OopsieClocksie.ScriptedEncounter Find(string prefix){foreach(var t in UnityEngine.Object.FindObjectsByType<OopsieClocksie.ScriptedEncounter>(UnityEngine.FindObjectsSortMode.None))if(t.name.StartsWith(prefix))return t;throw new System.Exception("Missing "+prefix);}
void Capture(string name)
{
    var cam=game.worldCamera;cam.Render();var old=UnityEngine.RenderTexture.active;UnityEngine.RenderTexture.active=game.View;
    var image=new UnityEngine.Texture2D(640,360,UnityEngine.TextureFormat.RGBA32,false);image.ReadPixels(new UnityEngine.Rect(0,0,640,360),0,0);image.Apply();UnityEngine.RenderTexture.active=old;
    var pixels=image.GetPixels32();var overlay=game.GetComponent<OopsieClocksie.PixelHud>().Frame.GetPixels32();
    for(int i=0;i<pixels.Length;i++){float a=overlay[i].a/255f;pixels[i]=(UnityEngine.Color)overlay[i]*a+(UnityEngine.Color)pixels[i]*(1-a);pixels[i].a=255;}
    image.SetPixels32(pixels);image.Apply();System.IO.File.WriteAllBytes("Verification/Current/"+name+".png",UnityEngine.ImageConversion.EncodeToPNG(image));UnityEngine.Object.Destroy(image);
}
try
{
    await Wait(()=>Current()!=null&&Current().Opening!=null,"Play mode initialized",12);game=Current();
    await Load(1);await Fresh(3);Input(1);await Wait(()=>game.player.Body.position.x>=10,"honest first-level runway");Input();
    Check(game.Chronons>=4&&game.Score==game.Chronons*100,"real world coins award score");Capture("designed-chapter-1");
    await Fresh(27);Input(1,true);await Wait(()=>game.player.Body.position.x>33||game.State==OopsieClocksie.RunState.Dead,"first easy gap attempted");Input();Check(game.State==OopsieClocksie.RunState.Running&&game.player.Body.position.x>33,"ordinary jump clears the forgiving first gap");
    game.player.ResetAt(new UnityEngine.Vector2(game.FinishX,1));await Wait(()=>Current()!=null&&Current().LevelNumber==2&&Current().State==OopsieClocksie.RunState.Running,"first native machine loads chapter two",12);game=Current();
    await Fresh(14);Input(1);await Wait(()=>Find("02.1").Triggered,"chapter two first betrayal triggers");Input();await System.Threading.Tasks.Task.Delay(250);Check(Find("02.1").primary.gameObject.activeSelf,"hidden teeth become visible and stay revealed");Capture("designed-chapter-2");
    game.Die("RETRY");game.Retry();Check(!Find("02.1").Triggered&&!Find("02.1").primary.gameObject.activeSelf&&game.Chronons==0,"death resets the revealed trap and current-attempt coins");
    await Load(3);await Fresh(16.2f);Input(1,true);await Wait(()=>game.player.ClockMode==OopsieClocksie.JumpClock.Slow,"actual jump triggers local slowdown");
    await Wait(()=>game.State==OopsieClocksie.RunState.Dead,"blind forward commitment loses to the unslowed blade",3);Input();
    await Fresh(16.2f);Input(1,true);await System.Threading.Tasks.Task.Delay(140);Input(-1,true);await System.Threading.Tasks.Task.Delay(330);Input(0,true);
    await Wait(()=>Find("03.1").Finished,"one-shot blade completes");Check(game.State==OopsieClocksie.RunState.Running&&game.player.Body.position.x<16.2f,"learned A countersteer survives the slow-jump trap");Capture("designed-chapter-3");
    Input();await Wait(()=>game.player.Grounded,"countersteer lands back on the safe apron");Input(1);await Wait(()=>game.player.Body.position.x>=20,"approach learned crossing");Input(1,true);await Wait(()=>game.player.Body.position.x>=25.5f||game.State==OopsieClocksie.RunState.Dead,"learned spike crossing attempted");Input();Check(game.State==OopsieClocksie.RunState.Running,"after baiting, a normal jump clears the spike strip");
    await Fresh(47.2f);Input(1,true);await Wait(()=>game.player.ClockMode==OopsieClocksie.JumpClock.Hang,"suspension follows actual takeoff");float frozenY=game.player.Body.position.y,fromX=game.player.Body.position.x;Input(-1,true);await System.Threading.Tasks.Task.Delay(260);
    Check(UnityEngine.Mathf.Abs(game.player.Body.position.y-frozenY)<.08f&&game.player.Body.position.x<fromX-.6f&&game.State==OopsieClocksie.RunState.Running,"vertical time stops while actual left steering stays responsive");Input(0,true);await Wait(()=>game.player.ClockMode==OopsieClocksie.JumpClock.None,"suspended jump resumes");Input();
    await Fresh(82.2f);Input(1,true);await Wait(()=>game.player.ClockMode==OopsieClocksie.JumpClock.Rush,"rush follows actual jump");await System.Threading.Tasks.Task.Delay(100);Input(1);await Wait(()=>game.player.Body.position.x>88||game.State==OopsieClocksie.RunState.Dead,"rush short hop attempted");Input(-1);await System.Threading.Tasks.Task.Delay(120);Input();
    Check(game.State==OopsieClocksie.RunState.Running&&game.player.Body.position.x<92.5f,"released rush jump and braking avoid the far spike patch");
    await Load(4);await Fresh(108);Input(1);await Wait(()=>game.player.Body.position.x>=110.5f||game.State==OopsieClocksie.RunState.Dead,"split bridge takeoff reached");Input(1,true);
    await Wait(()=>game.player.Body.position.x>116.4f||game.State==OopsieClocksie.RunState.Dead,"split bridge crossing attempted");Input();Check(game.State==OopsieClocksie.RunState.Running,"timed jump clears the staggered collapsing bridge");
    await Fresh(58);game.worldCamera.transform.position=new UnityEngine.Vector3(66,6.5f,-10);await System.Threading.Tasks.Task.Delay(100);Capture("designed-chapter-4");
    await Load(5);await Fresh(3);var waves=UnityEngine.Object.FindObjectsByType<OopsieClocksie.GodAttackWave>(UnityEngine.FindObjectsSortMode.None);OopsieClocksie.GodAttackWave selected=null;
    foreach(var wave in waves){wave.enabled=false;if(wave.triggerX==109)selected=wave;}selected.enabled=true;
    UnityEngine.Vector3 first=UnityEngine.Vector3.zero;
    for(int pass=0;pass<2;pass++)
    {
        await Fresh(108.8f);Input(1);await Wait(()=>selected.Triggered,"fixed god wave activates "+pass);Input();game.player.ResetAt(new UnityEngine.Vector2(3,.86f));
        await Wait(()=>selected.Age>=.8f,"fixed attack sample "+pass);var point=selected.bolts[0].body.position;if(pass==0)first=point;else Check(UnityEngine.Vector3.Distance(first,point)<.5f,"same god attack repeats its authored trajectory after reset");
    }
    foreach(var wave in waves)wave.enabled=true;await Fresh(3);
    game.player.ResetAt(new UnityEngine.Vector2(158,.86f));await Wait(()=>Current().god.gameObject.activeSelf,"chapter-five god is visibly present");await System.Threading.Tasks.Task.Delay(300);
    Check(UnityEngine.Mathf.Abs(game.god.position.x-game.player.Body.position.x-7)<.15f,"god follows player horizontally above the course");
    // Park at the start to observe one full solid throw without unrelated contact deaths.
    foreach(var wave in waves)wave.enabled=false;OopsieClocksie.GodAttackWave solidWave=null;foreach(var wave in waves)if(wave.triggerX==157)solidWave=wave;
    solidWave.enabled=true;game.player.ResetAt(new UnityEngine.Vector2(3,.86f));await Wait(()=>solidWave.bolts[1].landed,"god-thrown obstacle reaches its fixed landing");
    Check(solidWave.bolts[1].landing.enabled&&!solidWave.bolts[1].danger.activeSelf,"landed throw becomes safe solid navigation geometry");
    game.player.ResetAt(new UnityEngine.Vector2(173,.86f));await System.Threading.Tasks.Task.Delay(120);Capture("designed-chapter-5");
    game.Die("RETRY");game.Retry();Check(!solidWave.Triggered&&!solidWave.bolts[1].landing.enabled&&!solidWave.bolts[1].body.gameObject.activeSelf,"death resets boss waves and thrown obstacles");
    game.player.ResetAt(new UnityEngine.Vector2(game.FinishX,1));await Wait(()=>game.State==OopsieClocksie.RunState.Won,"final native throne completes this provisional ending");await System.Threading.Tasks.Task.Delay(60);Check(!game.god.gameObject.activeSelf,"god stops on completion without adding an outro");
    string result="PASSED focused campaign rework checks\n"+string.Join("\n",checks);System.IO.File.WriteAllText("Verification/Current/campaign-play-result.txt",result);return result;
}
finally
{
    Input();if(Current()!=null&&Current().Opening!=null)Current().Opening.ReturnToMenu();
    foreach(var key in keys){if(saved.TryGetValue(key,out var value))UnityEngine.PlayerPrefs.SetInt(key,value);else UnityEngine.PlayerPrefs.DeleteKey(key);}UnityEngine.PlayerPrefs.Save();
    UnityEngine.InputSystem.InputSystem.RemoveDevice(keyboard);if(physicalEnabled)UnityEngine.InputSystem.InputSystem.EnableDevice(physical);if(physical!=null)physical.MakeCurrent();settings.backgroundBehavior=background;settings.editorInputBehaviorInPlayMode=editorInput;
}
