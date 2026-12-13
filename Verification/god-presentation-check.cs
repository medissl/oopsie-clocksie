OopsieClocksie.ClocksieGame Current()=>UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClocksieGame>();
async System.Threading.Tasks.Task Wait(System.Func<bool> done){double end=UnityEngine.Time.realtimeSinceStartupAsDouble+12;while(!done()&&UnityEngine.Time.realtimeSinceStartupAsDouble<end)await System.Threading.Tasks.Task.Delay(10);if(!done())throw new System.Exception("Boss capture readiness");}
await Wait(()=>Current()!=null&&Current().Opening!=null);
Current().LoadChapter(5,true);await Wait(()=>Current()!=null&&Current().LevelNumber==5&&Current().State==OopsieClocksie.RunState.Running);
var game=Current();await System.Threading.Tasks.Task.Delay(650);game.PrepareNewRun();game.StartGameplay();game.player.ResetAt(new UnityEngine.Vector2(12,.86f));
var controller=game.player;controller.enabled=false;controller.Body.simulated=false;
try{
    var waves=UnityEngine.Object.FindObjectsByType<OopsieClocksie.GodAttackWave>(UnityEngine.FindObjectsSortMode.None);OopsieClocksie.GodAttackWave opening=null;foreach(var w in waves)if(w.triggerX==10)opening=w;
    await Wait(()=>opening.Age>=.48f);
    if(!game.god.gameObject.activeSelf||!game.god.GetComponent<UnityEngine.SpriteRenderer>().enabled||!opening.bolts[0].released||!opening.bolts[0].body.gameObject.activeSelf)throw new System.Exception("God and actual throw must both be visible");
    if(UnityEngine.Vector2.Distance(opening.bolts[0].releasePoint,(UnityEngine.Vector2)game.god.position)>1)throw new System.Exception("Throw must originate from the god");
    game.worldCamera.transform.position=new UnityEngine.Vector3(20,6.5f,-10);game.worldCamera.Render();
    var old=UnityEngine.RenderTexture.active;UnityEngine.RenderTexture.active=game.View;var image=new UnityEngine.Texture2D(640,360,UnityEngine.TextureFormat.RGBA32,false);image.ReadPixels(new UnityEngine.Rect(0,0,640,360),0,0);image.Apply();UnityEngine.RenderTexture.active=old;
    var pixels=image.GetPixels32();var overlay=game.GetComponent<OopsieClocksie.PixelHud>().Frame.GetPixels32();for(int i=0;i<pixels.Length;i++){float a=overlay[i].a/255f;pixels[i]=(UnityEngine.Color)overlay[i]*a+(UnityEngine.Color)pixels[i]*(1-a);pixels[i].a=255;}image.SetPixels32(pixels);image.Apply();System.IO.File.WriteAllBytes("Verification/Current/designed-chapter-5.png",UnityEngine.ImageConversion.EncodeToPNG(image));UnityEngine.Object.Destroy(image);
    game.PrepareNewRun();if(opening.Triggered||opening.bolts[0].released)throw new System.Exception("Throw snapshot must reset");
    System.IO.File.WriteAllText("Verification/Current/god-presentation-result.txt","PASSED: visible god and projectile; throw releases at the god's position; reset clears release snapshot. Final follow/throw presentation inspected without replaying courses.");
    return "God and projectile visible; release point follows the god; reset clears throw snapshot.";
}finally{controller.enabled=true;controller.Body.simulated=true;game.Opening.ReturnToMenu();}
