using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace OopsieClocksie.Editor
{
    public static partial class BuildFirstPlayable
    {
        [MenuItem("Oopsie Clocksie/Apply Designed Campaign")]
        public static void ApplyDesignedCampaign()
        {
            if (EditorApplication.isPlaying) throw new System.InvalidOperationException("Stop Play mode before authoring.");
            var current = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (current.isDirty) EditorSceneManager.SaveScene(current);
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/OopsieClocksie.unity");
            var entries = new EditorBuildSettingsScene[ClockChapter.Count];
            for (int n = 1; n <= ClockChapter.Count; n++)
            {
                AuthorChapter(n); string path = "Assets/Scenes/" + ClockChapter.SceneName(n) + ".unity";
                EditorSceneManager.SaveScene(scene, path); entries[n - 1] = new EditorBuildSettingsScene(path, true);
            }
            EditorBuildSettings.scenes = entries; AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(entries[0].path);
        }
        static void HonestCourse()
        {
            Ground(0,29); Ground(31,58); Ground(60,120);
            Bricks(12,3.5f,3,BlockReward.Coin); Bricks(38,3.6f,3,BlockReward.Coin); Bricks(77,3.6f,3,BlockReward.Coin);
            Enemy(22,26,.6f); Enemy(68,73,.7f);
            LowPlinth(46,1); LowPlinth(88,.7f); LowPlinth(90,1.4f); LowPlinth(92,2.1f);
            CoinLine(6,6,1.2f); CoinArc(28,32); CoinLine(48,4,2.2f); CoinArc(57,61); CoinLine(96,8,1.2f);
        }




        static ScriptedEncounter Encounter(string name,EncounterKind kind,EncounterTrigger activation,float x,float width,string solution)
        {
            var t=new GameObject(name).AddComponent<ScriptedEncounter>(); t.transform.SetParent(threats); t.kind=kind; t.activation=activation; t.zone=new Rect(x,-2,width,7); t.solution=solution; return t;
        }
        static Transform ToothGroup(float x,float y,int count,Transform parent)
        {
            var root=new GameObject("Retractable tooth strip").transform; root.SetParent(parent); root.position=new Vector3(x,y,0);
            for(int i=0;i<count;i++)DangerousSpike(x+i,y,0,root); return root;
        }
        static void Teeth(string name,float x,float triggerX,int count,string solution)
        {
            var t=Encounter(name,EncounterKind.Reveal,EncounterTrigger.Enter,triggerX,3,solution); t.primary=ToothGroup(x,-1,count,t.transform);
            t.destination=new Vector3(x,.5f,0); t.primary.gameObject.SetActive(false); t.delay=.08f; t.travel=.12f;
        }
        static void DropGag(string name,float x,float triggerX,EncounterTrigger activation,string solution,float width=3)
        {
            var t=Encounter(name,EncounterKind.Drop,activation,triggerX,width,solution); t.primary=Weight("Concealed falling clock",x,22,t.transform);
            t.destination=new Vector3(x,1,0); t.danger=DangerMask(t.primary,1.65f,1.9f); t.delay=.16f; t.travel=.42f;
        }
        static void FloorGag(string name,float x,float triggerX,float width)
        {
            var t=Encounter(name,EncounterKind.FallingFloor,EncounterTrigger.Enter,triggerX,3,"Jump the paving, or use the visible lower maintenance route after it falls.");
            t.primary=Plank("Looks like ordinary ground",x,0,width,.5f,t.transform); DisguiseSoil(t.primary,Mathf.RoundToInt(width));
            t.destination=t.primary.position+Vector3.down*7; t.delay=.16f; t.travel=.38f;
        }
        static Transform ClockBullet(string name,float x,float y,Transform parent)
        {
            var sr=Art(name,"clockweight",x,y,5,parent); sr.transform.localScale=Vector3.one*.55f;
            var hit=sr.gameObject.AddComponent<CircleCollider2D>(); hit.isTrigger=true; hit.radius=.66f; sr.gameObject.AddComponent<SpikeTrap>(); return sr.transform;
        }
        static void JumpSweep(string name,EncounterKind kind,float x,string solution)
        {
            var t=Encounter(name,kind,EncounterTrigger.Jump,x-1,7,solution); t.primary=ClockBullet("The world did not slow with you",x+7,3.1f,t.transform);
            t.destination=new Vector3(x+.4f,3.1f,0); t.delay=.18f; t.travel=.75f; t.primary.gameObject.SetActive(false);
            if(kind==EncounterKind.DoubleTake)
            {
                t.secondary=ClockBullet("The retreat was recorded",x-.7f,12,t.transform); t.secondaryDestination=new Vector3(x-.7f,.9f,0); t.secondary.gameObject.SetActive(false);
            }
        }
        static void RushGag(string name,float x,bool ceiling)
        {
            Encounter(name,EncounterKind.RushJump,EncounterTrigger.Jump,x-1,7,"Release jump and brake before the far spike strip; full commitment overshoots.");
            if(ceiling)CeilingTeeth(x+2,x+7,4.7f);
        }
        static void ReturnGag(string name,float x,float from,float to)
        {
            var t=Encounter(name,EncounterKind.ReturnShot,EncounterTrigger.Enter,x,2,"Use the raised refuge until the clock completes both passes.");
            t.primary=ClockBullet("A clock with unfinished business",from,1.05f,t.transform); t.destination=new Vector3(to,1.05f,0); t.delay=.2f; t.travel=.65f; t.primary.gameObject.SetActive(false);
        }
        static void LowPlinth(float x,float height)
        { Plank("Honest low clock pedestal",x,height,1.7f,height,terrain); Art("Winding face","dial",x,height*.5f,3,terrain).transform.localScale=Vector3.one*.45f; }
        static void Coin(float x,float y)
        {
            var sr=Art("Collectible chronon","coin",x,y,4,terrain); var c=sr.gameObject.AddComponent<CircleCollider2D>(); c.isTrigger=true; c.radius=.38f; sr.gameObject.AddComponent<WorldCoin>();
        }
        static void CoinLine(float x,int count,float y) { for(int i=0;i<count;i++)Coin(x+i*.9f,y); }
        static void CoinArc(float from,float to) { for(int i=0;i<5;i++){float t=i/4f;Coin(Mathf.Lerp(from,to,t),1.3f+Mathf.Sin(t*Mathf.PI)*1.2f);} }
        static void CeilingTeeth(float from,float to,float y)
        { for(float x=from+.5f;x<to;x++){Art("Low brass soffit","stone",x,y+.6f,2,terrain);DangerousSpike(x,y,180,threats);} }
        static void LaboratoryArches(int from,int to)
        {
            for(int x=from;x<to;x+=34){var lintel=Art("Laboratory arch lintel","stone",x,7,-9,scenery);lintel.transform.localScale=new Vector3(7,.35f,1);lintel.color=PixelArt.Hex("8e9baf");
                for(int side=-1;side<=1;side+=2){var post=Art("Laboratory arch pier","brick",x+side*3.3f,1,-9,scenery);post.transform.localScale=new Vector3(.5f,12,1);post.color=PixelArt.Hex("8e9baf");}}
        }
        static GodAttackWave Wave(string name,float x,string solution)
        { var w=new GameObject(name).AddComponent<GodAttackWave>();w.transform.SetParent(threats);w.triggerX=x;w.solution=solution;w.bolts=new GodAttackWave.Bolt[0];return w; }
        static void Bolt(GodAttackWave wave,float fromX,float fromY,float toX,float toY,float delay,float duration,float hold=0,bool reverse=false,bool solid=false)
        {
            var bolt=new GodAttackWave.Bolt{body=ClockBullet("God-thrown chronal bolt",fromX,fromY,wave.transform),from=new Vector2(fromX,fromY),to=new Vector2(toX,toY),delay=delay,travel=duration,hold=hold,reverse=reverse};
            if (solid)
            {
                Object.DestroyImmediate(bolt.body.gameObject);
                bolt.body=Weight("God-thrown clock / solid after impact",fromX,fromY,wave.transform);
                bolt.landing=bolt.body.GetComponent<BoxCollider2D>(); bolt.landing.enabled=false;
                bolt.danger=DangerMask(bolt.body,1.65f,1.9f);
            }
            bolt.body.gameObject.SetActive(false); var list=new System.Collections.Generic.List<GodAttackWave.Bolt>(wave.bolts);list.Add(bolt);wave.bolts=list.ToArray();
        }
    }
}




