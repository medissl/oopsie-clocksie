// One short live state/reset check, not an automated course playthrough.
var game=UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClocksieGame>();
var traps=UnityEngine.Object.FindObjectsByType<OopsieClocksie.DeceptiveTrap>(UnityEngine.FindObjectsSortMode.None);
var checks=new System.Collections.Generic.List<string>();
void Check(bool pass,string name){if(!pass)throw new System.Exception(name);checks.Add(name);}
OopsieClocksie.DeceptiveTrap Trap(OopsieClocksie.TrapKind kind){foreach(var t in traps)if(t.kind==kind)return t;throw new System.Exception("Missing "+kind);}
async System.Threading.Tasks.Task Until(System.Func<bool> ready,float seconds=3.5f){double end=UnityEngine.Time.realtimeSinceStartupAsDouble+seconds;while(!ready()&&UnityEngine.Time.realtimeSinceStartupAsDouble<end)await System.Threading.Tasks.Task.Delay(8);Check(ready(),"timed state reached");}
void Capture(string name,float x){var camera=game.worldCamera;camera.transform.position=new UnityEngine.Vector3(x,6.5f,-10);camera.Render();var previous=UnityEngine.RenderTexture.active;UnityEngine.RenderTexture.active=game.View;var image=new UnityEngine.Texture2D(640,360,UnityEngine.TextureFormat.RGBA32,false);image.ReadPixels(new UnityEngine.Rect(0,0,640,360),0,0);image.Apply();UnityEngine.RenderTexture.active=previous;System.IO.File.WriteAllBytes("Verification/Current/"+name+".png",UnityEngine.ImageConversion.EncodeToPNG(image));UnityEngine.Object.Destroy(image);}
try{
    game.PrepareNewRun();game.StartGameplay();await System.Threading.Tasks.Task.Delay(100);
    Check(UnityEngine.Object.FindObjectsByType<OopsieClocksie.CheckpointFlag>(UnityEngine.FindObjectsSortMode.None).Length==0,"no checkpoint flags");
    Check(traps.Length==11,"eleven authored encounters");Capture("time-garden",26);Capture("time-corridor",74);
    var rewind=Trap(OopsieClocksie.TrapKind.RewindSaw);
    game.player.ResetAt(new UnityEngine.Vector2(8.7f,2.7f));await Until(()=>rewind.Triggered);game.player.ResetAt(new UnityEngine.Vector2(3,1));
    await Until(()=>rewind.Age>1.4f);float outX=rewind.primary.position.x;await Until(()=>rewind.Age>2.2f);
    Check(rewind.primary.position.x<outX-4,"saw reverses along its path");
    var slow=Trap(OopsieClocksie.TrapKind.SlowAmbush);game.player.ResetAt(new UnityEngine.Vector2(61.15f,3.2f));await Until(()=>slow.Triggered);game.player.ResetAt(new UnityEngine.Vector2(3,1));
    Check(game.MovementRate(new UnityEngine.Vector2(63,2))<.5f && game.MovementRate(new UnityEngine.Vector2(3,1))==1,"slow pocket is local");
    var fast=Trap(OopsieClocksie.TrapKind.FastCorridor);game.player.ResetAt(new UnityEngine.Vector2(78.5f,1));await Until(()=>fast.Triggered);game.player.ResetAt(new UnityEngine.Vector2(3,1));
    Check(game.MovementRate(new UnityEngine.Vector2(81,1))>1.6f,"fast pocket changes pace");
    var bell=Trap(OopsieClocksie.TrapKind.BellWeight);game.player.ResetAt(new UnityEngine.Vector2(25,2.7f));await Until(()=>bell.Triggered);game.player.ResetAt(new UnityEngine.Vector2(3,1));
    await Until(()=>bell.Age>.4f);float stoppedY=bell.primary.position.y;await Until(()=>bell.Age>.95f);
    Check(UnityEngine.Mathf.Abs(stoppedY-bell.primary.position.y)<.01f,"clock weight freezes in midair");await Until(()=>bell.Settled);
    Check(bell.primary.position.y<stoppedY-2,"frozen weight fast-forwards down");
    OopsieClocksie.ClockworkEnemy enemy=null;foreach(var e in UnityEngine.Object.FindObjectsByType<OopsieClocksie.ClockworkEnemy>(UnityEngine.FindObjectsSortMode.None))if(e.left<10)enemy=e;
    game.player.ResetAt((UnityEngine.Vector2)enemy.transform.position+UnityEngine.Vector2.up*1.65f);game.player.Body.linearVelocity=UnityEngine.Vector2.down*8;
    await Until(()=>!enemy.GetComponent<UnityEngine.Collider2D>().enabled);Check(game.ImpactElapsed<0,"enemy kill remains particles only");
    game.player.ResetAt(new UnityEngine.Vector2(3,1));game.Die("RESET CHECK");await Until(()=>game.State==OopsieClocksie.RunState.Running);
    foreach(var t in traps)Check(!t.Triggered&&!t.Settled,"reset "+t.kind);
    Check(enemy.GetComponent<UnityEngine.Collider2D>().enabled,"enemy restored on death");
    Check(UnityEngine.Mathf.Abs(game.player.Body.position.x-3)<.1f,"soul returns to level start");
    var result="PASSED "+checks.Count+" focused checks\n"+string.Join("\n",checks);System.IO.File.WriteAllText("Verification/Current/time-garden-result.txt",result);return result;
}
finally{game.Opening.ReturnToMenu();}
