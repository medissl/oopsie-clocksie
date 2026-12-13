// One bounded smoke pass through scene exits; no automated level playthroughs.
int originalSeen=UnityEngine.PlayerPrefs.GetInt("Clocksie.IntroSeen",0), originalUnlock=UnityEngine.PlayerPrefs.GetInt("Clocksie.UnlockedLevel",0);
var checks=new System.Collections.Generic.List<string>();
OopsieClocksie.ClocksieGame Current()=>UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClocksieGame>();
void Check(bool pass,string label){if(!pass)throw new System.Exception(label);checks.Add(label);}
async System.Threading.Tasks.Task Wait(System.Func<bool> ready,float seconds=10){double until=UnityEngine.Time.realtimeSinceStartupAsDouble+seconds;while(!ready()&&UnityEngine.Time.realtimeSinceStartupAsDouble<until)await System.Threading.Tasks.Task.Delay(25);Check(ready(),"transition/state completed");}
void World(string name,float x){var g=Current();var camera=g.worldCamera;camera.transform.position=new UnityEngine.Vector3(x,6.5f,-10);camera.Render();var prior=UnityEngine.RenderTexture.active;UnityEngine.RenderTexture.active=g.View;var t=new UnityEngine.Texture2D(640,360,UnityEngine.TextureFormat.RGBA32,false);t.ReadPixels(new UnityEngine.Rect(0,0,640,360),0,0);t.Apply();UnityEngine.RenderTexture.active=prior;System.IO.File.WriteAllBytes("Verification/Current/"+name+".png",UnityEngine.ImageConversion.EncodeToPNG(t));UnityEngine.Object.Destroy(t);}
try{
    await Wait(()=>Current()!=null&&Current().Opening!=null);
    var game=Current();UnityEngine.PlayerPrefs.SetInt("Clocksie.IntroSeen",0);game.Opening.ReturnToMenu();await System.Threading.Tasks.Task.Delay(1300);
    System.IO.File.WriteAllBytes("Verification/Current/menu-chapters.png",UnityEngine.ImageConversion.EncodeToPNG(game.GetComponent<OopsieClocksie.PixelHud>().Frame));
    var art=new OopsieClocksie.OpeningArt();var surface=new OopsieClocksie.PixelSurface();
    art.Ceiling(surface,new UnityEngine.Rect(0,0,640,360),4,false);surface.Upload();System.IO.File.WriteAllBytes("Verification/Current/ceiling-up.png",UnityEngine.ImageConversion.EncodeToPNG(surface.Texture));
    foreach(float t in new[]{4.8f,9.85f,10.38f,11.8f}){
        surface.Clear(OopsieClocksie.OpeningArt.Night);art.Room(surface,t<5?new UnityEngine.Vector2(320,180):t<10.42f?new UnityEngine.Vector2(297,227):new UnityEngine.Vector2(390,303),t<5?1:t<10.42f?1.5f:3.3f,t,false);surface.Upload();
        System.IO.File.WriteAllBytes("Verification/Current/room-"+t.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture)+".png",UnityEngine.ImageConversion.EncodeToPNG(surface.Texture));
    }
    surface.Dispose();
    game.PrepareNewRun();game.StartGameplay();
    for(int number=1;number<=3;number++){
        game=Current();Check(game.LevelNumber==number,"chapter "+number+" loaded");
        Check(game.FinishX>=(number==1?140:number==2?185:230),"chapter "+number+" authored length");
        Check(UnityEngine.Object.FindObjectsByType<OopsieClocksie.CheckpointFlag>(UnityEngine.FindObjectsSortMode.None).Length==0,"no checkpoints in chapter "+number);
        var traps=UnityEngine.Object.FindObjectsByType<OopsieClocksie.DeceptiveTrap>(UnityEngine.FindObjectsSortMode.None);int hidden=0,continuous=0;
        foreach(var trap in traps){if(trap.continuous)continuous++;else if(trap.primary!=null&&(!trap.primary.gameObject.activeSelf||trap.primary.position.y>20))hidden++;}
        Check(continuous>=2,"continuous hazards in chapter "+number);Check(hidden>=(number==1?1:5),"concealed surprises in chapter "+number);
        bool pipe=false;foreach(var sr in UnityEngine.Object.FindObjectsByType<UnityEngine.SpriteRenderer>(UnityEngine.FindObjectsSortMode.None))if(sr.sprite!=null&&sr.sprite.name=="pipe")pipe=true;
        Check(!pipe,"clock housings replace pipes in chapter "+number);
        OopsieClocksie.DeceptiveTrap swing=null;foreach(var trap in traps)if(trap.kind==OopsieClocksie.TrapKind.EchoHands){swing=trap;break;}
        float before=swing.Age;await System.Threading.Tasks.Task.Delay(180);Check(swing.Triggered&&swing.Age>before,"distant pendulum clock advances at spawn "+number);
        World("chapter-"+number,number==1?30:number==2?65:119);
        game.player.ResetAt(new UnityEngine.Vector2(game.FinishX,1));
        if(number<3){int next=number+1;await Wait(()=>Current()!=null&&Current().LevelNumber==next&&Current().State==OopsieClocksie.RunState.Running);Check(UnityEngine.PlayerPrefs.GetInt("Clocksie.UnlockedLevel",0)>=next,"portal unlocks chapter "+next);}
        else {await Wait(()=>game.State==OopsieClocksie.RunState.Won);Check(game.LevelNumber==3,"final throne wins without another teleport");}
    }
    game=Current();game.PrepareNewRun();game.StartGameplay();
    OopsieClocksie.DeceptiveTrap teeth=null;foreach(var trap in UnityEngine.Object.FindObjectsByType<OopsieClocksie.DeceptiveTrap>(UnityEngine.FindObjectsSortMode.None))if(trap.kind==OopsieClocksie.TrapKind.FloorTeeth&&!trap.requireAirborne){teeth=trap;break;}
    game.player.ResetAt(teeth.trigger.center);await Wait(()=>teeth.Triggered);game.player.ResetAt(new UnityEngine.Vector2(3,1));game.Die("RESET CHECK");await Wait(()=>game.State==OopsieClocksie.RunState.Running);
    Check(!teeth.Triggered&&!teeth.primary.gameObject.activeSelf,"death hides revealed teeth again");Check(game.LevelNumber==3&&game.player.Body.position.x<3.1f,"death restarts current chapter, not campaign");
    game.Opening.ReturnToMenu();game.Opening.BeginIntro();await Wait(()=>Current()!=null&&Current().LevelNumber==1&&Current().State==OopsieClocksie.RunState.Intro);
    string result="PASSED chapter flow and reset checks\n"+string.Join("\n",checks.FindAll(s=>!s.StartsWith("no pipe art")));System.IO.File.WriteAllText("Verification/Current/chapters-result.txt",result);return result;
}
finally{var g=Current();if(g!=null&&g.Opening!=null)g.Opening.ReturnToMenu();UnityEngine.PlayerPrefs.SetInt("Clocksie.IntroSeen",originalSeen);UnityEngine.PlayerPrefs.SetInt("Clocksie.UnlockedLevel",originalUnlock);UnityEngine.PlayerPrefs.Save();}
