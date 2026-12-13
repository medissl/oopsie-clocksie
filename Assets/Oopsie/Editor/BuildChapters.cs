using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace OopsieClocksie.Editor
{
    public static partial class BuildFirstPlayable
    {
        [MenuItem("Oopsie Clocksie/Rebuild Five Chapters")]
        public static void ApplyThreeChapters()
        {
            if(EditorApplication.isPlaying) throw new System.InvalidOperationException("Stop Play mode before authoring chapters.");
            BakeGardenArt();
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/OopsieClocksie.unity",OpenSceneMode.Single);
            var paths=new string[ClockChapter.Count];for(int i=0;i<paths.Length;i++)paths[i]="Assets/Scenes/"+ClockChapter.SceneName(i+1)+".unity";
            for(int number=1;number<=ClockChapter.Count;number++)
            {
                AuthorChapter(number);EditorSceneManager.SaveScene(scene,paths[number-1]);
            }
            var entries=new EditorBuildSettingsScene[paths.Length];for(int i=0;i<paths.Length;i++)entries[i]=new EditorBuildSettingsScene(paths[i],true);EditorBuildSettings.scenes=entries;
            AssetDatabase.SaveAssets();EditorSceneManager.OpenScene(paths[0],OpenSceneMode.Single);
        }
        static void AuthorChapter(int number)
        {
            var game=Object.FindFirstObjectByType<ClocksieGame>();
            game.player.transform.SetParent(null);game.god.SetParent(null);game.alarm.transform.SetParent(null);
            foreach(var name in new[]{"TERRAIN - edit platforms here","TRAPS - deterministic on every retry","SCENERY - original pixel art"})
            {var old=GameObject.Find(name);if(old!=null)Object.DestroyImmediate(old);}
            terrain=new GameObject("TERRAIN - edit platforms here").transform;
            threats=new GameObject("TRAPS - deterministic on every retry").transform;
            scenery=new GameObject("SCENERY - original pixel art").transform;
            game.god.SetParent(scenery);game.alarm.transform.SetParent(scenery);game.player.transform.SetParent(terrain);
            game.player.transform.position=new Vector3(3,1,0);game.player.GetComponent<Rigidbody2D>().position=new Vector2(3,1);
            game.player.frames=new[]{Sprite("player0"),Sprite("player1"),Sprite("player2"),Sprite("player3"),Sprite("player4"),Sprite("player5")};
            game.player.airFrames=new[]{Sprite("playerRise"),Sprite("playerApex"),Sprite("playerFall")};game.player.landFrame=Sprite("playerLand");game.player.brakeFrame=Sprite("playerBrake");
            spriteMaterial=AssetDatabase.LoadAssetAtPath<Material>(Root+"/Art/PixelUnlit.mat");
            var chapter=game.GetComponent<ClockChapter>();if(chapter==null)chapter=game.gameObject.AddComponent<ClockChapter>();
            chapter.number=number;chapter.finishX=number==1?112:number==2?144:number==3?176:number==4?208:240;
            if(number==1)HonestCourse();else if(number==2)GagChapterTwo();else if(number==3)GagChapterThree();else if(number==4)GagChapterFour();else GagChapterFive();
            Physics2D.SyncTransforms();ChapterScenery(number,chapter.finishX+8);
            var exit=Art(number<ClockChapter.Count?"Time machine to the next chapter":"The honest final throne",number<ClockChapter.Count?"timemachine":"gate",chapter.finishX,2.5f,3,scenery);
            var trigger=exit.gameObject.AddComponent<BoxCollider2D>();trigger.isTrigger=true;trigger.size=new Vector2(1.5f,4);exit.gameObject.AddComponent<ThroneDoor>();
            game.worldCamera.backgroundColor=PixelArt.Hex(number==1?"b2c6db":number==2?"a6b9c4":number==3?"7c91ad":number==4?"655479":"302b4b");
        }


        static void TimeColumn(float x)
        {var sr=Art("Solid winding-clock plinth","timecolumn",x,1,2,terrain);sr.gameObject.layer=6;sr.gameObject.AddComponent<BoxCollider2D>().size=new Vector2(1.7f,2);}
        static void Perch(float x,float top){Plank("Safe brass perch",x,top,1.2f,.5f,terrain);}
        static void Bricks(float x,float y,int count,BlockReward? content=null)
        {
            y=Mathf.Min(y,4.1f);
            int chapter=Object.FindFirstObjectByType<ClockChapter>().number;
            var reward=chapter==1?(x<30?BlockReward.Coin:x<100?BlockReward.BorrowedTime:BlockReward.RewindTrap):(x<70||x>140?BlockReward.RewindTrap:BlockReward.BorrowedTime);
            if(content.HasValue)reward=content.Value;
            for(int i=0;i<count;i++){
                var sr=Art(i%3==1?"Bumpable clock cache":"Breakable clock masonry",i%3==1?"block":"breakbrick",x+i,y,2,terrain);sr.gameObject.layer=6;sr.gameObject.AddComponent<BoxCollider2D>().size=Vector2.one;
                var cache=sr.gameObject.AddComponent<ChronoBlock>();cache.breakable=i%3!=1;cache.reward=cache.breakable?BlockReward.Coin:reward;cache.usedSprite=Sprite("usedblock");cache.coinSprite=Sprite("coin");
            }
        }
        static void StealJump(float x)
        {var t=MakeTrap("The god steals half a second",TrapKind.PlayerRewind,new Rect(x,1.3f,1.8f,4));t.requireAirborne=true;}
        static void Rewinder(float from,float to,float phase=0)
        {
            var t=MakeTrap("Always running rewind saw",TrapKind.RewindSaw,new Rect());t.continuous=true;t.phaseOffset=phase;
            t.primary=Saw("Rewinding clock blade",from,1.15f,t.transform);t.primaryTarget=new Vector3(to,1.15f,0);Rail(from,to,1.15f);
        }
        static void Swing(float x,float y,float length,bool pair,float phase=0)
        {
            var t=MakeTrap("Always running stop and catch-up pendulum",TrapKind.EchoHands,new Rect());t.continuous=true;t.phaseOffset=phase;
            t.primary=Pendulum("Lead clock hand",x,y,length,t.transform,-65);
            if(pair)t.secondary=Pendulum("Delayed clock hand",x+2.5f,y+.1f,length-.2f,t.transform,65);
        }
        static void FallingClock(float x,float triggerX,bool frozen,float delay=.06f)
        {
            var t=MakeTrap("Hidden overhead clock",frozen?TrapKind.BellWeight:TrapKind.RefugeDrop,new Rect(triggerX,-1,2.5f,7));
            t.primary=Weight("Offscreen clock weight",x,22,t.transform);t.primaryTarget=new Vector3(x,1,0);
            t.delay=delay;t.duration=.34f;t.movingDanger=DangerMask(t.primary,1.65f,1.9f);
        }
        static void HiddenTeeth(float x,float triggerX)
        {
            var t=MakeTrap("Hidden teeth beneath paving",TrapKind.FloorTeeth,new Rect(triggerX,-1,2.4f,6));
            var tooth=new GameObject("Retracted floor teeth").transform;tooth.SetParent(t.transform);tooth.position=new Vector3(x,-1.1f,0);
            DangerousSpike(x,-1.1f,0,tooth);t.primary=tooth;t.primaryTarget=new Vector3(x,.5f,0);t.delay=.07f;t.duration=.13f;tooth.gameObject.SetActive(false);
        }
        static void HiddenBonk(float x,float triggerX)
        {
            var t=MakeTrap("Hidden block catches a jump",TrapKind.FloorTeeth,new Rect(triggerX,1.5f,2.7f,4));t.requireAirborne=true;
            t.primary=Plank("The block you did not order",x,4.7f,1.4f,.6f,t.transform);t.primaryTarget=t.primary.localPosition;t.primary.gameObject.SetActive(false);t.delay=0;t.duration=.06f;
        }
        static void SlowPocket(float x,float end)
        {
            var t=MakeTrap("Slow feet and an approaching blade",TrapKind.SlowAmbush,new Rect(x-.6f,-1,2,6));t.influence=new Rect(x,-.5f,end-x,5);
            t.primary=Saw("The unslowed pursuer",end,1.1f,t.transform);t.primaryTarget=new Vector3(x-1.1f,1.1f,0);t.delay=.35f;t.duration=1.9f;
            TimePaving(x,end,new Color(.45f,.7f,1));TimeDial(t,x+.6f,4.7f);
        }
        static void FastPocket(float x,float end,bool roof)
        {
            var t=MakeTrap("Fast feet and a bad landing",TrapKind.FastCorridor,new Rect(x,-1,1.8f,6));t.influence=new Rect(x,-.5f,end-x+1,5);
            t.primary=Saw("Fast-forwarded blade",end-2,1.05f,t.transform);t.primaryTarget=new Vector3(end,1.05f,0);t.duration=.65f;
            TimePaving(x,end,PixelArt.Red);TimeDial(t,x+.6f,5.8f);
            if(roof)for(int i=0;i<3;i++){Art("Low ceiling","stone",x+.7f+i,4.55f,2,threats);DangerousSpike(x+.7f+i,3.75f,180,threats);}
        }
        static void FalseFloor(float x,float triggerX,bool falling)
        {
            var t=MakeTrap("Dishonest paving",falling?TrapKind.LastBridge:TrapKind.LateFloor,new Rect(triggerX,-1,4,6));
            t.primary=Plank("Disguised normal floor",x,0,3,.5f,t.transform);DisguiseSoil(t.primary,3);t.primaryTarget=falling?new Vector3(x,-2,0):new Vector3(x+3.5f,0,0);
            t.delay=.08f;t.duration=.30f;
            var lower=new GameObject("Hidden maintenance shelf").transform;lower.SetParent(t.transform);
            Platform(x-2.5f,x+2.5f,-2).SetParent(lower);Platform(x-.4f,x+.4f,-.5f).SetParent(lower);GroundSpikes(x+.6f,-2,1,lower);
            t.reveal=lower.gameObject;lower.gameObject.SetActive(false);
        }
        static void ShyPlatform(float x,float triggerX)
        {
            var t=MakeTrap("The landing rewinds away",TrapKind.ShyLanding,new Rect(triggerX,-1,3,6));
            t.primary=Plank("Unreliable landing",x,.8f,3,.5f,t.transform);t.primaryTarget=new Vector3(x-2.7f,1.1f,0);Rail(x-2.7f,x+2.4f,-.1f);
        }
        static void ReversingBridge(float x,float triggerX)
        {
            var t=MakeTrap("The bridge un-happens",TrapKind.Branch,new Rect(triggerX,-1,3,6));
            var arm=new GameObject("Bridge axle").transform;arm.SetParent(t.transform);arm.position=new Vector3(x,1.2f,0);
            Plank("Reversing brass bridge",x+2.2f,1.45f,4.4f,.45f,arm);DangerousSpike(x+4.5f,1.35f,-90,arm);
            arm.localRotation=Quaternion.Euler(0,0,90);arm.gameObject.SetActive(false);t.primary=arm;Art("Visible axle","dial",x,1.2f,3,threats);
        }
        static void RisingStep(float x,float triggerX)
        {
            var t=MakeTrap("Floor rewinds into a tower",TrapKind.RisingDais,new Rect(triggerX,-1,3,6));t.primary=Plank("Rising step",x,0,2,2,t.transform);t.primaryTarget=new Vector3(x,1.8f,0);
            var teeth=new GameObject("Concealed side teeth").transform;teeth.SetParent(t.primary);DangerousSpike(x-1.15f,-.7f,90,teeth);DangerousSpike(x+1.15f,-.7f,-90,teeth);teeth.gameObject.SetActive(false);t.reveal=teeth.gameObject;
            Platform(x-3.2f,x-1.8f,.7f);Platform(x+2,x+3.4f,.7f);
        }
        static void FalseExit(float x,float triggerX)
        {
            var t=MakeTrap("A time machine with commitment issues",TrapKind.EvasiveDoor,new Rect(triggerX,-1,3,6));
            t.primary=Art("Fake time machine","timemachine",x,2.5f,2,t.transform).transform;t.primaryTarget=new Vector3(x+7,2.5f,0);
            t.secondary=Weight("Hidden exit shutter",x-.5f,22,t.transform);t.secondaryTarget=new Vector3(x-.5f,1,0);t.movingDanger=DangerMask(t.secondary,1.65f,1.9f);Rail(x,x+7,-.14f);
        }
        static void ChapterScenery(int number,float length)
        {
            var tint=number==1?Color.white:number==2?new Color(.9f,.91f,1):new Color(.68f,.75f,.95f);
            for(int i=0;i<length/11+1;i++)
            {
                var hill=Art("Stepped distant hills","hill",-4+i*11,1.5f,-15,scenery);hill.transform.localScale=Vector3.one*2;hill.color=tint;
                var cloud=Art("Sleepy cloud","cloud",i*11+2,10+i%3*2,-12,scenery);cloud.transform.localScale=Vector3.one*(i%3==0?2:1);cloud.color=tint;
            }
            for(int x=2;x<length;x+=13)
            {
                if(number<5&&StableFooting(x,.65f)&&(number<4||x%3==2))Art("Square-leaf garden tree","tree",x,1.5f,-5,scenery).color=tint;
                if(number<5&&StableFooting(x+2,1))Art("Low pixel hedge","bush",x+2,.5f,-6,scenery).color=tint;
                if(number<5&&StableFooting(x+3.3f,.35f))Art("Wildflower","flower",x+3.3f,.5f,-3,scenery);
            }
            foreach(float x in new[]{18f,46,68,98,124,155,181,216})if(x<length)
            {if(!StableFooting(x,.5f))continue;for(int y=0;y<4;y++)Art("Distant clock column","brick",x,y+.5f,-9,scenery).color=tint;Art("Garden clock ruin","dial",x,4.5f,-8,scenery).color=tint;}
            for(int i=0;i<(number==5?0:length/55);i++){
                var sr=Art("Sky duck - decoration only","duck0",i*55+5,11+i%2*1.5f,-11,scenery);var bird=sr.gameObject.AddComponent<SkyBird>();
                bird.frames=new[]{Sprite("duck0"),Sprite("duck1"),Sprite("duck2")};bird.left=i*55;bird.right=Mathf.Min(length,i*55+70);bird.height=11+i%2*1.5f;bird.speed=3.2f+i*.4f;bird.phase=.12f+i*.19f;bird.rightward=i%2==0;
            }
        }
        static bool StableFooting(float x,float halfWidth)
        {
            foreach(Transform child in terrain)if(child.name.StartsWith("Ground ")){
                var box=child.GetComponent<BoxCollider2D>();if(box==null)continue;var b=box.bounds;
                if(x-halfWidth>=b.min.x+.05f && x+halfWidth<=b.max.x-.05f && Mathf.Abs(b.max.y)<.05f)return true;
            }return false;
        }
    }
}


