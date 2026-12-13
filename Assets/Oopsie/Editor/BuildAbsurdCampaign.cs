using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace OopsieClocksie.Editor
{
    public static partial class BuildFirstPlayable
    {
        [MenuItem("Oopsie Clocksie/Replace 2-5 With Absurd Campaign")]
        public static void ApplyAbsurdCampaign()
        {
            if (EditorApplication.isPlaying) throw new System.InvalidOperationException("Stop Play mode before authoring.");
            var current=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(current.isDirty)EditorSceneManager.SaveScene(current);
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/OopsieClocksie_02.unity");
            for(int n=2;n<=5;n++){AuthorChapter(n);EditorSceneManager.SaveScene(scene,"Assets/Scenes/"+ClockChapter.SceneName(n)+".unity");}
            EditorSceneManager.OpenScene("Assets/Scenes/OopsieClocksie.unity");AssetDatabase.SaveAssets();
        }
        static void GagChapterTwo()
        {
            Ground(0,10);Ground(20,152);
            // 01. A genuine cache opens an entirely optional, entirely useless basement.
            var pit=Gag("GAG 01 / the bonus basement",GagKind.RewardPit,GagCue.Block,13,7,"Ignore the cache on retry; the basement is an intentional dead end with reachable reset spikes.");
            pit.primary=Plank("Paving under the tempting cache",15,0,10,.5f,pit.transform);DisguiseSoil(pit.primary,10);pit.destination=new Vector3(15,-7,0);pit.delay=.04f;pit.duration=.24f;
            Reward(16,3.5f);CoinLine(5,4,1.2f);Bricks(26,3.5f,3,BlockReward.Coin);
            Basement();
            // 02. A normal flower has a terrible root system.
            ConcealedGag("GAG 02 / invasive species",GagKind.Teeth,40,39.3f,2,"Jump the flower's paving square after learning its position.");Art("Entirely normal flower","flower",40,.5f,3,scenery);
            // 03. A tall wall is merely paint, rather than a broken collision system.
            var wall=Gag("GAG 03 / solid confidence",GagKind.PaperWall,GagCue.Enter,51.8f,3,"Walk through the painted wall.");
            wall.primary=Art("A convincing painted wall","stone",54,3.5f,3,wall.transform).transform;wall.primary.localScale=new Vector3(2,7,1);wall.duration=.35f;GroundSpikes(53,0,1,threats);
            JumpSlide("GAG 03b / the landing has moved",61);
            
            // 04. Not the same consequence as the basement: collect, then move.
            ClockStamp("GAG 04 / express delivery",GagKind.DropGift,GagCue.Block,67,64,7,"Take the coin and leave the delivery lane.",.35f);Reward(67,3.5f);
            // 05. The reward is always just outside an ordinary jump.
            var shy=Gag("GAG 05 / inflation",GagKind.ShyReward,GagCue.Jump,82,2,"The optional cache rises three times; walk past its refusal.");shy.primary=Reward(84,4.5f).transform;shy.duration=.22f;
            
            // 06. The obviously dangerous thing is cardboard. The retreat is the real problem.
            CardboardGag("GAG 06 / suspicion is expensive",100,97.5f);
            // 07. Progress has been emotionally saved, not physically saved.
            Art("A reassuring flag that saves nothing","checkpoint",119,1.2f,3,scenery);
            var flag=ClockStamp("GAG 07 / emotional checkpoint",GagKind.FalseCheckpoint,GagCue.Enter,119,118.2f,1.6f,"Pass promptly or jump over the flag's ground mat.",.02f);flag.zone.height=2.2f;flag.duration=.2f;
            FalseExit("GAG 07b / next chapter allegedly",131,103);
            
            // 08. A harmless insult is useful punctuation between lethal jokes.
            var coward=Gag("GAG 08 / the enemy has plans",GagKind.Coward,GagCue.Enter,133,5,"The enemy flees toward the exit. Chasing its stomp reward is wasted effort.");
            var runner=Art("The last alarm would rather leave","enemy",137,.75f,4,coward.transform);var hit=runner.gameObject.AddComponent<BoxCollider2D>();hit.isTrigger=true;hit.size=new Vector2(1.05f,1.1f);
            var enemy=runner.gameObject.AddComponent<ClockworkEnemy>();enemy.left=137;enemy.right=151;enemy.scripted=true;coward.primary=runner.transform;coward.destination=new Vector3(133,.75f,0);coward.duration=.48f;coward.solution="The fleeing alarm runs toward you. Stomp it or jump over it.";CoinLine(137,4,1.2f);
        }
        static void GagChapterThree()
        {
            Ground(0,36);Ground(43,74);Ground(79,133);Ground(142,184);
            SlowDebt("GAG 09 / one second on credit",17,21.5f);
            MissingFloor("GAG 10 / physics disagrees",36,43);
            CheatVault();
            Invoice("GAG 11 / overhead charges",58,55);Reward(58,3.5f);
            Refund("GAG 12 / floor refund",74,79,76,GagCue.Enter);Coin(76,2.4f);
            
            LocalTime("GAG 13 / overtime",GagKind.RushDebt,92.6f,1.8f,.06f,.75f);
            GroundSpikes(95,0,2,threats);GroundSpikes(101,0,3,threats);Coin(99,1.2f);
            var reverse=Gag("GAG 14 / a previous impact",GagKind.ReverseDrop,GagCue.Enter,113.5f,4,"Bait the clock from the left; cross after the repeated impact.");
            reverse.primary=Weight("An impact returning from underground",117,-3,reverse.transform);reverse.primary.gameObject.SetActive(false);reverse.destination=new Vector3(117,1,0);reverse.damage=DangerMask(reverse.primary,1.65f,1.9f);
            
            var rewind=Gag("GAG 15 / yesterday's landing",GagKind.HelpfulStep,GagCue.Jump,131,2,"Bait the jump before the wide gap. The landing rewinds left; land on it, then jump to the right bank.");
            rewind.primary=Plank("The landing rewinds out of a committed jump",139.5f,0,3,.5f,rewind.transform);rewind.destination=new Vector3(136.5f,0,0);rewind.delay=.06f;rewind.duration=.22f;
            Bricks(148,3.5f,3,BlockReward.Coin);
            LocalTime("GAG 16 / hold that thought",GagKind.HangDebt,158.5f,1.8f,.04f,.7f);GroundSpikes(161,0,2,threats);
            FalseExit("GAG 16b / tomorrow is yesterday",170,146);CoinLine(176,3,1.2f);
            LaboratoryArches(30,167);
        }
        static void GagChapterFour()
        {
            Ground(0,99);Ground(106,139);Ground(143,216);
            FourNopeShortcut();
            JumpSlide("GAG 17b / no, land HERE",44);
            LowJump("GAG 18b / do not overreact",70);
            var behind=ConcealedGag("GAG 18 / just checking",GagKind.BehindYou,62,60.5f,1,"Ignore the request to look behind, or jump instead of walking backward.");behind.cue=GagCue.Turn;behind.zone.width=8;behind.delay=.03f;
            
            Baby("GAG 19 / family business",82,79);Reward(82,3.5f);
            var lift=Gag("GAG 20 / terms are overhead",GagKind.Elevator,GagCue.Enter,99,4,"Get off the lift early to the right, before the overhead terms arrive.");
            lift.primary=Plank("Free lift",102.5f,0,7,.5f,lift.transform);lift.destination=new Vector3(102.5f,3.2f,0);lift.delay=.25f;lift.duration=1.1f;
            lift.secondary=new GameObject("Concealed overhead terms").transform;lift.secondary.SetParent(lift.transform);lift.secondary.position=new Vector3(100.5f,22,0);
            for(int i=0;i<4;i++)DangerousSpike(100.5f+i,22,180,lift.secondary);
            lift.secondaryTarget=new Vector3(100.5f,4.8f,0);lift.secondary.gameObject.SetActive(false);
            
            var ride=Gag("GAG 21 / scenic route included",GagKind.Commuter,GagCue.Land,119,4,"The lift rises into a sealed sightseeing shaft. It returns after twelve seconds; there is no forward shortcut.");
            ride.primary=Plank("The commuter",121,.5f,3,.5f,ride.transform);ride.destination=new Vector3(121,8,0);
            Plank("Scenic shaft / left",118.8f,13,.6f,10,terrain);Plank("Scenic shaft / right",123.2f,13,.6f,10,terrain);Plank("Scenic shaft / sealed cap",121,13,5,.6f,terrain);
            var coin=Art("Scenic souvenir","coin",121,1.7f,4,ride.primary);var cb=coin.gameObject.AddComponent<CircleCollider2D>();cb.isTrigger=true;cb.radius=.38f;coin.gameObject.AddComponent<WorldCoin>();
            var refund=Gag("GAG 22 / the floor leaves first",GagKind.RewardPit,GagCue.Enter,139.2f,1.4f,"Jump from the left lip across the four-unit gap; walking onto the apparently ordinary floor drops it.");
            refund.primary=Plank("One-way paving",141,0,4,.5f,refund.transform);DisguiseSoil(refund.primary,4);refund.destination=new Vector3(141,-7,0);refund.duration=.16f;
            var fake=Gag("GAG 23 / false alarm",GagKind.FakeDeath,GagCue.Block,159,7,"The fake failure does not stop movement or count a death. Keep your real coin.");Reward(162,3.5f);
            Bricks(173,3.5f,3,BlockReward.Coin);
            var tape=ConcealedGag("GAG 24 / finish-ish",GagKind.FinishTape,191,187,3,"Hop the false finish after the ribbon turns sharp.");
            Art("The suspiciously early finish ribbon","block",192,2.2f,3,scenery).transform.localScale=new Vector3(4,.2f,1);
            FalseExit("GAG 24b / victory lap",199,169);
            CoinLine(204,3,1.2f);FoundryBraces(8,202);
        }
        static void GagChapterFive()
        {
            Ground(0,96);Ground(103,181);Ground(186,248);
            JumpSlide("GAG 25 / time to reconsider",26);
            var duck=Gag("GAG 26 / literal instructions",GagKind.LiteralDuck,GagCue.Enter,41,4,"The duck is literal decoration. The god's real low shot still needs a jump.");
            duck.primary=Art("The literal duck","duck0",45,22,4,duck.transform).transform;duck.primary.localScale=Vector3.one*3;duck.primary.gameObject.SetActive(false);duck.destination=new Vector3(45,.7f,0);duck.duration=.65f;
            
            LowJump("GAG 26b / duck was a hint",58);
            Baby("GAG 27 / another precious son",70,67);Reward(70,3.5f);Bricks(77,3.5f,3,BlockReward.Coin);
            Refund("GAG 28 / the future is cancelled",96,103,99,GagCue.Enter);
            GroundSpikes(87,0,2,threats);
            SlowDebt("GAG 29 / personal time management",123,129);
            
            var wait=ClockStamp("GAG 30 / certified safety",GagKind.WaitingRoom,GagCue.Enter,154,151,4,"The safe spot is being audited. Keep moving through the fixed rain lanes.",1.1f);
            CoinLine(152.5f,4,1.2f);
            Refund("GAG 31 / the last refund",181,186,183.5f,GagCue.Enter);Coin(183,2.3f);
            var last=Gag("GAG 32 / the last polite lie",GagKind.PaperWall,GagCue.Enter,209,5,"The arrow peels away; hop the exposed tooth strip before the honest throne approach.");
            last.primary=Art("A very helpful direction board","block",213,1.2f,3,last.transform).transform;last.primary.localScale=new Vector3(3,2.4f,1);last.duration=.25f;
            last.reveal=new GameObject("Last concealed tooth strip");last.reveal.transform.SetParent(last.transform);GroundSpikes(214,0,2,last.reveal.transform);last.reveal.SetActive(false);
            
            FalseExit("GAG 32b / the throne is another way",225,202);
            GroundSpikes(232,0,3,threats);CoinLine(236,2,1.2f);
            var boss=new GameObject("TIME GOD / petty appointment").AddComponent<TimeGodAssault>();boss.transform.SetParent(threats);boss.body=Object.FindFirstObjectByType<ClocksieGame>().god;
            var w=Wave("APPOINTMENT 1 / greeting shot",20,"Jump the low greeting while leaving the placard behind.");Bolt(w,36,1.05f,19,1.05f,.35f,1.1f);CloseRetreat(w);
            w=Wave("APPOINTMENT 2 / not that kind of duck",52,"Stay under the high shot, then jump the delayed low shot.");Bolt(w,69,3.35f,51,3.35f,.3f,1.1f);Bolt(w,70,1.05f,52,1.05f,1.25f,1.1f);CloseRetreat(w);
            w=Wave("APPOINTMENT 3 / keep the receipt",84,"Leave the fixed falling lanes, then use the new solid clock.");Bolt(w,93,11,93,1,.3f,.7f);Bolt(w,98,11,98,1,.9f,.7f,solid:true);Bolt(w,84.5f,11,84.5f,1,.45f,.7f);Bolt(w,87.5f,11,87.5f,1,1.1f,.7f);
            w=Wave("APPOINTMENT 4 / before and after",115,"Stay low while spending the local slowdown, then cross after the high boomerang completes its return.");Bolt(w,133,3.35f,115,3.35f,.35f,1.05f,.25f,true);CloseRetreat(w);
            w=Wave("APPOINTMENT 5 / audited by appointment",156,"Move between the authored rain impacts; do not wait on the certified safe spot.");Bolt(w,165,11,165,1,.35f,.7f);Bolt(w,171,11,171,1,1.1f,.7f);Bolt(w,176,11,176,1,1.75f,.7f,solid:true);Bolt(w,174,1.05f,155,1.05f,.5f,1.1f);Bolt(w,175,3.35f,156,3.35f,1.4f,1.1f);
            w=Wave("APPOINTMENT 6 / the closing argument",199,"Jump the first low shot, land under the high shot, then avoid the last thrown clock.");Bolt(w,216,1.05f,198,1.05f,.35f,1.1f);Bolt(w,218,3.35f,200,3.35f,1.3f,1.1f);Bolt(w,222,11,220,1,2.05f,.7f,solid:true);CloseRetreat(w);
            for(int x=12;x<240;x+=28){var column=Art("Astral appointment column","stone",x,4,-12,scenery);column.transform.localScale=new Vector3(.45f,15,1);column.color=PixelArt.Hex("56496b");var cap=Art("Brass capital","block",x,11.5f,-11,scenery);cap.transform.localScale=new Vector3(2,.5f,1);cap.color=PixelArt.Hex("96816b");}
        }
        static void CheatVault()
        {
            var secret=Gag("GAG 10b / definitely a developer shortcut",GagKind.FalseExit,GagCue.Enter,38.4f,1.2f,"Jump into the tiny secret machine above the fake bridge. The supposed developer shortcut seals you in a coin vault. Hold R to explode and restart the chapter.");
            secret.primary=Art("A tempting secret machine above the route","timemachine",39,2.8f,3,secret.transform).transform;secret.primary.localScale=Vector3.one*.55f;
            secret.zone=new Rect(38.4f,1.8f,1.2f,2);secret.destination=new Vector3(104,8.86f,0);
            Plank("Secret developer room / floor",104,8,11,.6f,terrain);
            Plank("Secret developer room / left wall",98.5f,16,1,8,terrain);
            Plank("Secret developer room / right wall",109.5f,16,1,8,terrain);
            Plank("Secret developer room / sealed roof",104,16,12,.6f,terrain);
            CoinLine(101,7,9.2f);
        }
        static void CloseRetreat(GodAttackWave wave)
        {
            wave.retreatGate=Plank("The god closes yesterday",wave.triggerX-1.7f,-1,.6f,8,wave.transform);
            Art("Minute hand on the closed past","dial",wave.triggerX-1.7f,-2,3,wave.retreatGate);
        }
        static GagTrap Gag(string name,GagKind kind,GagCue cue,float x,float width,string solution)
        {var g=new GameObject(name).AddComponent<GagTrap>();g.transform.SetParent(threats);g.kind=kind;g.cue=cue;g.zone=new Rect(x,-1,width,7);g.solution=solution;return g;}
        static WorldSign Board(float x,float y,string text,bool visible,bool smug=false)
        {var s=new GameObject("End-of-detour punchline").AddComponent<WorldSign>();s.transform.SetParent(scenery);s.transform.position=new Vector3(x,y,0);s.message=text;s.visible=visible;s.smug=smug;s.width=210;return s;}
        static SpriteRenderer Reward(float x,float y)
        {var sr=Art("An ordinary gold cache. Allegedly.","block",x,y,3,terrain);sr.gameObject.layer=6;sr.gameObject.AddComponent<BoxCollider2D>().size=Vector2.one;var b=sr.gameObject.AddComponent<ChronoBlock>();b.reward=BlockReward.Coin;b.usedSprite=Sprite("usedblock");b.coinSprite=Sprite("coin");return sr;}
        static GagTrap ConcealedGag(string name,GagKind kind,float x,float triggerX,int count,string solution)
        {var g=Gag(name,kind,GagCue.Enter,triggerX,4,solution);g.primary=ToothGroup(x,-1.2f,count,g.transform);g.primary.gameObject.SetActive(false);g.destination=new Vector3(x,.5f,0);g.zone.height=2.3f;g.delay=.025f;g.duration=.12f;return g;}
        static GagTrap ClockStamp(string name,GagKind kind,GagCue cue,float x,float trigger,float width,string solution,float delay)
        {var g=Gag(name,kind,cue,trigger,width,solution);g.primary=Weight("A surprise from beyond the camera",x,22,g.transform);g.primary.gameObject.SetActive(false);g.destination=new Vector3(x,1,0);g.damage=DangerMask(g.primary,1.65f,1.9f);g.delay=delay;g.duration=.4f;return g;}

        static void CardboardGag(string name,float x,float trigger)
        {
            var g=Gag(name,GagKind.Cardboard,GagCue.Enter,trigger,7,"Walk through the fake teeth; retreating reaches the real concealed tooth.");
            var root=new GameObject("Clearly deadly cardboard").transform;root.SetParent(g.transform);root.position=new Vector3(x,.5f,0);
            for(int i=0;i<4;i++)Art("Cardboard tooth / deliberately no collider","spike",x+i,.5f,4,root);g.primary=root;
            g.secondary=ToothGroup(x-1,-1.2f,1,g.transform);g.secondaryTarget=new Vector3(x-1,.5f,0);g.secondary.gameObject.SetActive(false);
        }
        static void SlowDebt(string name,float trigger,float spike)
        {
            var g=LocalTime(name,GagKind.SlowDebt,spike-2.8f,1.8f,.08f,1.05f);
            GroundSpikes(spike,0,2,threats);
        }
        static GagTrap LocalTime(string name,GagKind kind,float x,float width,float delay,float duration)
        {
            var g=Gag(name,kind,GagCue.Jump,x,width,"Bait the sabotage with a local jump, steer left onto the safe apron, then cross after time returns to normal.");
            g.zone.height=2.4f;g.delay=delay;g.duration=duration;return g;
        }
        static void JumpSlide(string name,float x)
        {
            var g=Gag(name,GagKind.JumpSlide,GagCue.Jump,x-3,1.9f,"The teeth slide under the expected landing. Bait a jump and brake left; approach their settled position and cross normally.");
            g.primary=ToothGroup(x,.5f,2,g.transform);g.destination=new Vector3(x+2.4f,.5f,0);g.delay=.08f;g.duration=.2f;
        }
        static void LowJump(string name,float x)
        {
            GroundSpikes(x,0,1,threats);
            var g=Gag(name,GagKind.LowCeiling,GagCue.Jump,x-2.5f,2,"Release jump early. A short hop clears the single floor tooth below the newly lowered ceiling; a held jump hits visible overhead teeth.");
            g.primary=new GameObject("A ceiling borrowing your jump height").transform;g.primary.SetParent(g.transform);g.primary.position=new Vector3(x-1,22,0);
            for(int i=0;i<5;i++)DangerousSpike(x-1+i,22,180,g.primary);
            g.primary.gameObject.SetActive(false);g.destination=new Vector3(x-1,3.6f,0);g.delay=.025f;g.duration=.12f;
        }
        static void FalseExit(string name,float x,float back)
        {
            var g=Gag(name,GagKind.FalseExit,GagCue.Enter,x-.6f,1.2f,"The fake chapter machine rewinds you to an earlier safe stretch. Its squashed clock is the punchline. Pass it on the second approach; no score or death changes.");
            g.primary=Art("Fraudulent next chapter time machine","timemachine",x,2.5f,3,g.transform).transform;g.zone.height=2.4f;g.destination=new Vector3(back,.86f,0);
        }
        static void MissingFloor(string name,float from,float to)
        {
            var g=Gag(name,GagKind.MissingFloor,GagCue.Enter,from-1,4,"The floor is invisible, not absent. Walk across the apparent rendering mistake.");
            g.primary=Plank("Invisible but fully solid bridge",(from+to)/2,0,to-from,.5f,g.transform);foreach(var sr in g.primary.GetComponentsInChildren<SpriteRenderer>())sr.enabled=false;
            var checker=new GameObject("Intentional missing-texture joke");checker.transform.SetParent(g.transform);
            for(int i=0;i<4;i++){var s=Art("Deliberately painted checker","stone",from+.25f+i*.25f,-.2f,3,checker.transform);s.transform.localScale=new Vector3(.25f,.4f,1);s.color=i%2==0?PixelArt.Hex("ae5bb0"):PixelArt.Ink;}
            g.reveal=checker;CoinLine(from+.4f,5,1.2f);
        }
        static void Invoice(string name,float x,float trigger)
        {
            var g=Gag(name,GagKind.CeilingInvoice,GagCue.Block,trigger,7,"Skip the cache, or bait from the edge and then walk beneath the settled stamp.");
            g.primary=Plank("The concealed overhead invoice",x,22,5,.5f,g.transform);g.primary.gameObject.SetActive(false);g.destination=new Vector3(x,3,0);g.delay=.28f;g.duration=.4f;
            g.damage=DangerMask(g.primary,4.9f,.45f);
            for(int i=-2;i<=2;i++)DangerousSpike(x+i,21.5f,180,g.primary);
        }
        static void Refund(string name,float from,float to,float trigger,GagCue cue)
        {
            var g=Gag(name,GagKind.FloorRefund,cue,from,to-from,"Stay calm on the replacement shelf, then jump out to the right.");
            g.primary=Plank("The refundable floor",(from+to)/2,0,to-from,.5f,g.transform);g.destination=g.primary.position+Vector3.down*7;g.duration=.3f;
            g.secondary=Plank("Replacement floor / cheaper model",(from+to)/2,-3,to-from,.5f,g.transform);g.secondaryTarget=new Vector3((from+to)/2,-.8f,0);g.secondary.gameObject.SetActive(false);
            
        }
        static void Baby(string name,float x,float trigger)
        {var g=Gag(name,GagKind.BoxBaby,GagCue.Block,trigger,7,"Collect and move; the extra clock follows a fixed bounce.");g.primary=ClockBullet("The cache has a family",x+1,3.5f,g.transform);g.primary.gameObject.SetActive(false);g.destination=new Vector3(x+5,1,0);g.delay=.15f;g.duration=.75f;}
        static void Basement()
        {
            var room=new GameObject("The entirely optional LONG bonus basement").AddComponent<GagChamber>();room.transform.SetParent(terrain);room.area=new Rect(8,-28,120,25);room.floor=-20;
            Plank("Basement floor",68,-20,120,3,terrain);Plank("Basement left wall",8,0,1.5f,24,terrain);Plank("Basement right wall",128,0,1.5f,24,terrain);
            for(int x=9;x<128;x++)for(int y=-1;y>-20;y--){var sr=Art("Deep old basement masonry","brick",x+.5f,y-.5f,-18,scenery);sr.color=(x+y)%2==0?PixelArt.Hex("544256"):PixelArt.Hex("493b50");}
            for(int x=26;x<=110;x+=12)GroundSpikes(x,-20,2,threats);
            CoinLine(17,3,-18.8f);for(int x=33;x<=105;x+=24)CoinLine(x,3,-18.8f);
            var fake=Gag("GAG 01b / the return device is a sticker",GagKind.Sticker,GagCue.Enter,116,10,"At the far end of eight easy spike hops, the portal is fake. Reachable spikes and R return you to the chapter start.");fake.zone=new Rect(116,-22,10,7);
            fake.primary=Art("An extremely convincing portal sticker","timemachine",122,-17.5f,3,fake.transform).transform;fake.duration=.4f;
            fake.sign=Board(121,-15,"Return trip sold separately.\nTouch a spike. Try again. :D",false,true);fake.sign.width=220;
        }
        static void FourNopeShortcut()
        {
            var g=Gag("GAG 17 / four nopes and a free shortcut",GagKind.FourNope,GagCue.Jump,19.5f,13,"Approach the relocated teeth before each jump, steer back four times, then use the opened ground route. The ladder is a useless optional detour.");
            g.primary=ToothGroup(23,.5f,4,g.transform);g.secondary=Plank("The gate to the shortcut department",32,9,.75f,9,g.transform);g.secondaryTarget=new Vector3(32,-12,0);g.duration=.22f;
            
            var roof=new GameObject("Free shortcut / no exit at far end");roof.transform.SetParent(g.transform);
            Plank("An empty reassuring LONG upper walk",60.5f,7.8f,81,.6f,roof.transform);Plank("The unjumpable end of the shortcut",101,14,1,6.2f,roof.transform);
            for(float y=.5f;y<8.7f;y+=.6f){var r=Art("Ladder rung","brick",19,y,3,roof.transform);r.transform.localScale=new Vector3(1.2f,.14f,1);r.color=PixelArt.Gold;}
            for(int side=-1;side<=1;side+=2){var r=Art("Ladder rail","brick",19+side*.5f,4,3,roof.transform);r.transform.localScale=new Vector3(.12f,8,1);r.color=PixelArt.Gold;}
            var ladder=new GameObject("Climbable free-skip ladder").AddComponent<LadderZone>();ladder.transform.SetParent(g.transform);ladder.area=new Rect(18.2f,0,1.6f,9);ladder.rungs=roof;
            for(int i=-2;i<=2;i++){var a=Art("Silent shortcut arrow","brick",19+i*.23f,9.9f-Mathf.Abs(i)*.23f,4,roof.transform);a.transform.localScale=new Vector3(.23f,.23f,1);a.color=PixelArt.Gold;}
            roof.SetActive(false);g.reveal=roof;g.extraSign=Board(97,10.1f,"NO EXIT.\nBack the way you came.\nScenic, though.",false,true);
        }
    }
}

