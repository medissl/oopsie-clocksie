// Bounded behavior/transition checks. This does not play through the full courses.
int seen=UnityEngine.PlayerPrefs.GetInt("Clocksie.IntroSeen",0),unlocked=UnityEngine.PlayerPrefs.GetInt("Clocksie.UnlockedLevel",0);
var settings=UnityEngine.InputSystem.InputSystem.settings;var background=settings.backgroundBehavior;var editorInput=settings.editorInputBehaviorInPlayMode;
var physical=UnityEngine.InputSystem.Keyboard.current;bool physicalEnabled=physical!=null&&physical.enabled;
settings.backgroundBehavior=UnityEngine.InputSystem.InputSettings.BackgroundBehavior.IgnoreFocus;settings.editorInputBehaviorInPlayMode=UnityEngine.InputSystem.InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
var keyboard=UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Keyboard>();if(physicalEnabled)UnityEngine.InputSystem.InputSystem.DisableDevice(physical);keyboard.MakeCurrent();
OopsieClocksie.ClocksieGame Current()=>UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClocksieGame>();
var game=Current();var checks=new System.Collections.Generic.List<string>();
void Check(bool pass,string label){if(!pass)throw new System.Exception(label);checks.Add(label);}
void Input(bool right=false){UnityEngine.InputSystem.InputSystem.QueueStateEvent(keyboard,right?new UnityEngine.InputSystem.LowLevel.KeyboardState(UnityEngine.InputSystem.Key.D):new UnityEngine.InputSystem.LowLevel.KeyboardState());}
async System.Threading.Tasks.Task Wait(System.Func<bool> ready,string label,float seconds=5){double until=UnityEngine.Time.realtimeSinceStartupAsDouble+seconds;while(!ready()&&UnityEngine.Time.realtimeSinceStartupAsDouble<until)await System.Threading.Tasks.Task.Delay(15);Check(ready(),label);}
OopsieClocksie.TimeParadox Find(OopsieClocksie.ParadoxKind kind){foreach(var p in UnityEngine.Object.FindObjectsByType<OopsieClocksie.TimeParadox>(UnityEngine.FindObjectsSortMode.None))if(p.kind==kind)return p;throw new System.Exception("Missing "+kind);}
void Capture(string name,float x){var cam=game.worldCamera;cam.transform.position=new UnityEngine.Vector3(x,6.5f,-10);cam.Render();var prior=UnityEngine.RenderTexture.active;UnityEngine.RenderTexture.active=game.View;var image=new UnityEngine.Texture2D(640,360,UnityEngine.TextureFormat.RGBA32,false);image.ReadPixels(new UnityEngine.Rect(0,0,640,360),0,0);image.Apply();UnityEngine.RenderTexture.active=prior;System.IO.File.WriteAllBytes("Verification/Current/"+name+".png",UnityEngine.ImageConversion.EncodeToPNG(image));UnityEngine.Object.Destroy(image);}
void Fresh(){Input();game.PrepareNewRun();game.StartGameplay();}
try{
    await Wait(()=>Current()!=null&&Current().Opening!=null,"Play mode scene initialized",10);game=Current();
    UnityEngine.PlayerPrefs.SetInt("Clocksie.IntroSeen",1);UnityEngine.PlayerPrefs.SetInt("Clocksie.UnlockedLevel",3);game.Opening.ReturnToMenu();game.Opening.OpenLevels();
    Check(game.Opening.ChoiceCount==6&&!game.Opening.ChoiceEnabled(3)&&!game.Opening.ChoiceEnabled(4)&&game.Opening.ChoiceEnabled(5),"five-entry picker respects locks and Back");
    UnityEngine.PlayerPrefs.SetInt("Clocksie.UnlockedLevel",5);game.Opening.Hover(4);await System.Threading.Tasks.Task.Delay(200);
    System.IO.File.WriteAllBytes("Verification/Current/five-chapter-picker.png",UnityEngine.ImageConversion.EncodeToPNG(game.GetComponent<OopsieClocksie.PixelHud>().Frame));game.Opening.ActivateChoice(5);Check(game.Opening.Page==OopsieClocksie.MenuPage.Main,"picker Back uses its new final index");UnityEngine.PlayerPrefs.SetInt("Clocksie.UnlockedLevel",3);
    game.LoadChapter(3,true);await Wait(()=>Current()!=null&&Current().LevelNumber==3&&Current().State==OopsieClocksie.RunState.Running,"new chapter three loads",10);game=Current();Fresh();
    Check(UnityEngine.Object.FindObjectsByType<OopsieClocksie.DeceptiveTrap>(UnityEngine.FindObjectsSortMode.None).Length==0,"chapter three contains none of chapter two's old trap components");
    var kinds=new System.Collections.Generic.HashSet<OopsieClocksie.ParadoxKind>();foreach(var p in UnityEngine.Object.FindObjectsByType<OopsieClocksie.TimeParadox>(UnityEngine.FindObjectsSortMode.None))kinds.Add(p.kind);Check(kinds.Count==6,"chapter three has six distinct new paradox behaviors");
    var echo=Find(OopsieClocksie.ParadoxKind.PastSelf);game.player.ResetAt(new UnityEngine.Vector2(echo.trigger.x+.1f,1));await Wait(()=>echo.Triggered,"past-self snapshot triggers");game.player.ResetAt(new UnityEngine.Vector2(3,1));
    Check(!echo.primary.GetComponent<UnityEngine.Collider2D>().enabled,"echo starts as a harmless preview");await Wait(()=>echo.Age>.72f,"echo reaches its delayed lethal phase");Check(echo.primary.GetComponent<UnityEngine.Collider2D>().enabled,"past-self damage starts after the preview");Capture("paradox-echo",echo.primary.position.x+4);
    await Wait(()=>echo.Settled,"past self expires instead of chasing forever");Check(!echo.primary.gameObject.activeSelf,"expired echo disappears");
    Fresh();var swap=Find(OopsieClocksie.ParadoxKind.SwapPair);float safeX=swap.primary.position.x,spikeX=swap.secondary.position.x;
    game.player.ResetAt(new UnityEngine.Vector2(swap.trigger.x+.2f,2.4f));await Wait(()=>swap.Triggered,"jump triggers a timeline swap");game.player.ResetAt(new UnityEngine.Vector2(3,1));await Wait(()=>swap.Settled,"swap completes");
    Check(UnityEngine.Mathf.Abs(swap.primary.position.x-spikeX)<.03f&&UnityEngine.Mathf.Abs(swap.secondary.position.x-safeX)<.03f,"safe landing and spike pod exchange positions");Capture("paradox-garden",34);
    Fresh();var rain=Find(OopsieClocksie.ParadoxKind.ReverseRain);Check(!rain.primary.gameObject.activeSelf,"buried clock is initially hidden");game.player.ResetAt(new UnityEngine.Vector2(rain.trigger.x+.2f,1));await Wait(()=>rain.Triggered,"buried-clock reversal triggers");game.player.ResetAt(new UnityEngine.Vector2(3,1));
    await Wait(()=>rain.Frozen,"rising clock freezes overhead");Check(rain.primary.position.y>5,"clock rewinds upward from the ground");await Wait(()=>rain.Settled,"clock drops back into its impact");Check(!rain.danger.activeSelf&&UnityEngine.Mathf.Abs(rain.primary.position.y-1)<.02f,"finished reverse-rain clock becomes safe solid scenery");
    Fresh();var shot=Find(OopsieClocksie.ParadoxKind.StopShot);await Wait(()=>shot.Frozen,"projectile stops in mid-flight");Check(shot.solid.enabled&&!shot.danger.activeSelf,"stopped projectile becomes a safe platform");
    game.player.ResetAt(new UnityEngine.Vector2(shot.primary.position.x,shot.primary.position.y+.9f));await System.Threading.Tasks.Task.Delay(160);Check(game.player.Grounded&&game.State==OopsieClocksie.RunState.Running,"real player can stand on the frozen shot");Capture("paradox-stopped-shot",shot.primary.position.x);game.player.ResetAt(new UnityEngine.Vector2(3,1));
    await Wait(()=>shot.danger.activeSelf&&!shot.Frozen,"projectile resumes as a danger");Check(!shot.solid.enabled,"resumed projectile stops acting as a platform");
    Fresh();var gate=Find(OopsieClocksie.ParadoxKind.PhaseGate);await Wait(()=>!gate.solid.enabled,"phase shutter becomes intangible");game.player.ResetAt(new UnityEngine.Vector2(gate.primary.position.x-1.6f,.9f));Input(true);await System.Threading.Tasks.Task.Delay(550);Input();
    Check(game.State==OopsieClocksie.RunState.Running&&game.player.Body.position.x>gate.primary.position.x+.7f,"real movement crosses the ghost shutter");game.player.ResetAt(new UnityEngine.Vector2(3,1));
    Fresh();var tile=UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.TemporalTile>();float tileY=tile.transform.position.y;game.player.ResetAt(new UnityEngine.Vector2(tile.transform.position.x,tileY+.9f));
    await Wait(()=>tile.Age>=0,"standing ages a floor tile");await Wait(()=>tile.Age>.35f,"tile starts to crumble");game.player.ResetAt(new UnityEngine.Vector2(3,1));await Wait(()=>tile.Age>.65f,"aged tile falls away");Check(tile.transform.position.y<tileY-3.5f,"tile falls below its recovery route");await Wait(()=>tile.Age<0,"tile reconstructs itself");Check(UnityEngine.Mathf.Abs(tile.transform.position.y-tileY)<.02f,"reconstructed floor returns to its original height");
    game.Die("RETRY");await Wait(()=>game.State==OopsieClocksie.RunState.Running,"chapter restarts after death");Check(!echo.Triggered&&!swap.Triggered&&!rain.Triggered&&UnityEngine.Mathf.Abs(swap.primary.position.x-safeX)<.03f&&tile.Age<0,"new paradoxes and aging floors reset on death");
    for(int n=3;n<=5;n++){
        game=Current();Check(game.LevelNumber==n,"campaign chapter "+n+" active");Capture("expanded-chapter-"+n,n==3?108:n==4?74:241);
        game.player.ResetAt(new UnityEngine.Vector2(game.FinishX,1));
        if(n<5){int next=n+1;await Wait(()=>Current()!=null&&Current().LevelNumber==next&&Current().State==OopsieClocksie.RunState.Running,"time machine loads chapter "+next,10);game=Current();Check(UnityEngine.PlayerPrefs.GetInt("Clocksie.UnlockedLevel",0)>=next,"exit unlocks chapter "+next);}
        else {await Wait(()=>game.State==OopsieClocksie.RunState.Won,"chapter five throne completes campaign");}
    }
    string result="PASSED focused paradox and five-chapter checks\n"+string.Join("\n",checks);System.IO.File.WriteAllText("Verification/Current/paradox-expansion-result.txt",result);return result;
}
finally{
    Input();var g=Current();if(g!=null&&g.Opening!=null)g.Opening.ReturnToMenu();UnityEngine.PlayerPrefs.SetInt("Clocksie.IntroSeen",seen);UnityEngine.PlayerPrefs.SetInt("Clocksie.UnlockedLevel",unlocked);UnityEngine.PlayerPrefs.Save();
    UnityEngine.InputSystem.InputSystem.RemoveDevice(keyboard);if(physicalEnabled)UnityEngine.InputSystem.InputSystem.EnableDevice(physical);if(physical!=null)physical.MakeCurrent();settings.backgroundBehavior=background;settings.editorInputBehaviorInPlayMode=editorInput;
    System.IO.File.WriteAllText("Verification/Current/paradox-expansion-progress.txt",string.Join("\n",checks));
}
