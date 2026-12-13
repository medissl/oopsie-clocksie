var checks=new System.Collections.Generic.List<string>();
void Check(bool pass,string label){if(!pass)throw new System.Exception(label);checks.Add(label);System.IO.File.WriteAllText("Verification/Current/gag-runtime-progress.txt",string.Join("\n",checks));}
var keys=new System.Collections.Generic.List<string>{"Clocksie.CampaignDeaths","Clocksie.IntroSeen","Clocksie.UnlockedLevel"};for(int n=1;n<=5;n++){keys.Add("Clocksie.BestScore."+n);keys.Add("Clocksie.BestCoins."+n);}
var saved=new System.Collections.Generic.Dictionary<string,int>();foreach(var key in keys)if(UnityEngine.PlayerPrefs.HasKey(key))saved[key]=UnityEngine.PlayerPrefs.GetInt(key);
var settings=UnityEngine.InputSystem.InputSystem.settings;var oldBackground=settings.backgroundBehavior;var oldEditor=settings.editorInputBehaviorInPlayMode;
var physical=UnityEngine.InputSystem.Keyboard.current;bool physicalEnabled=physical!=null&&physical.enabled;
settings.backgroundBehavior=UnityEngine.InputSystem.InputSettings.BackgroundBehavior.IgnoreFocus;settings.editorInputBehaviorInPlayMode=UnityEngine.InputSystem.InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
var keyboard=UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Keyboard>();if(physicalEnabled)UnityEngine.InputSystem.InputSystem.DisableDevice(physical);keyboard.MakeCurrent();
OopsieClocksie.ClocksieGame Current()=>UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClocksieGame>();var game=Current();
void Input(int horizontal=0,bool jump=false,int vertical=0){var keys=new System.Collections.Generic.List<UnityEngine.InputSystem.Key>();if(horizontal>0)keys.Add(UnityEngine.InputSystem.Key.D);if(horizontal<0)keys.Add(UnityEngine.InputSystem.Key.A);if(jump)keys.Add(UnityEngine.InputSystem.Key.Space);if(vertical>0)keys.Add(UnityEngine.InputSystem.Key.UpArrow);if(vertical<0)keys.Add(UnityEngine.InputSystem.Key.DownArrow);UnityEngine.InputSystem.InputSystem.QueueStateEvent(keyboard,new UnityEngine.InputSystem.LowLevel.KeyboardState(keys.ToArray()));}
async System.Threading.Tasks.Task Wait(System.Func<bool> ready,string label,float seconds=6){double end=UnityEngine.Time.realtimeSinceStartupAsDouble+seconds;while(!ready()&&UnityEngine.Time.realtimeSinceStartupAsDouble<end)await System.Threading.Tasks.Task.Delay(10);Check(ready(),label);}
async System.Threading.Tasks.Task Load(int n){Input();Current().LoadChapter(n,true);await Wait(()=>Current()!=null&&Current().LevelNumber==n&&Current().State==OopsieClocksie.RunState.Running,"native chapter "+n+" starts",12);game=Current();}
async System.Threading.Tasks.Task Fresh(float x,float y=.86f){Input();game.PrepareNewRun();game.StartGameplay();game.player.ResetAt(new UnityEngine.Vector2(x,y));await System.Threading.Tasks.Task.Delay(160);}
OopsieClocksie.GagTrap Gag(string prefix){foreach(var g in UnityEngine.Object.FindObjectsByType<OopsieClocksie.GagTrap>(UnityEngine.FindObjectsSortMode.None))if(g.name.StartsWith(prefix))return g;throw new System.Exception("Missing "+prefix);}
void Capture(string name){game.worldCamera.Render();var old=UnityEngine.RenderTexture.active;UnityEngine.RenderTexture.active=game.View;var t=new UnityEngine.Texture2D(640,360,UnityEngine.TextureFormat.RGBA32,false);t.ReadPixels(new UnityEngine.Rect(0,0,640,360),0,0);t.Apply();UnityEngine.RenderTexture.active=old;var p=t.GetPixels32();var hud=game.GetComponent<OopsieClocksie.PixelHud>().Frame.GetPixels32();for(int i=0;i<p.Length;i++){float a=hud[i].a/255f;p[i]=(UnityEngine.Color)hud[i]*a+(UnityEngine.Color)p[i]*(1-a);p[i].a=255;}t.SetPixels32(p);t.Apply();System.IO.File.WriteAllBytes("Verification/Current/"+name+".png",UnityEngine.ImageConversion.EncodeToPNG(t));UnityEngine.Object.Destroy(t);}
void Restore(){Input();if(Current()!=null&&Current().Opening!=null)Current().Opening.ReturnToMenu();foreach(var key in keys){if(saved.TryGetValue(key,out var value))UnityEngine.PlayerPrefs.SetInt(key,value);else UnityEngine.PlayerPrefs.DeleteKey(key);}UnityEngine.PlayerPrefs.Save();if(Current()!=null)typeof(OopsieClocksie.ClocksieGame).GetProperty("Deaths").SetValue(Current(),UnityEngine.PlayerPrefs.GetInt("Clocksie.CampaignDeaths",0));UnityEngine.InputSystem.InputSystem.RemoveDevice(keyboard);if(physicalEnabled)UnityEngine.InputSystem.InputSystem.EnableDevice(physical);if(physical!=null)physical.MakeCurrent();settings.backgroundBehavior=oldBackground;settings.editorInputBehaviorInPlayMode=oldEditor;}


try
{
 game.Opening.ReturnToMenu();ClocksieRelease.ExportBrand();
 ClocksieRelease.StartRecording("menu");await System.Threading.Tasks.Task.Delay(3200);ClocksieRelease.StopRecording();Capture("release-menu");
 return "Menu recording and native brand exports complete";
}
finally{ClocksieRelease.StopRecording();Restore();}
