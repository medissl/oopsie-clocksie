using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace OopsieClocksie.Editor
{
    public static partial class BuildFirstPlayable
    {
        [MenuItem("Oopsie Clocksie/Rework 3 and Add 4-5")]
        public static void ApplyParadoxExpansion()
        {
            if(EditorApplication.isPlaying)throw new System.InvalidOperationException("Stop Play mode before scene authoring.");
            // Chapters one and two are deliberately left untouched, including manual scene edits.
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/OopsieClocksie_03.unity");
            for(int n=3;n<=ClockChapter.Count;n++){AuthorChapter(n);EditorSceneManager.SaveScene(scene,"Assets/Scenes/"+ClockChapter.SceneName(n)+".unity");}
            var entries=new EditorBuildSettingsScene[ClockChapter.Count];for(int i=0;i<entries.Length;i++)entries[i]=new EditorBuildSettingsScene("Assets/Scenes/"+ClockChapter.SceneName(i+1)+".unity",true);
            EditorBuildSettings.scenes=entries;AssetDatabase.SaveAssets();EditorSceneManager.OpenScene("Assets/Scenes/OopsieClocksie.unity");
        }



        static TimeParadox Paradox(string name,ParadoxKind kind,Rect trigger)
        {var go=new GameObject(name);go.transform.SetParent(threats);var t=go.AddComponent<TimeParadox>();t.kind=kind;t.trigger=trigger;return t;}
        static void Recovery(float from,float to){Platform(from,to,-1.8f);}
        static void PastSelf(float x)
        {
            var t=Paradox("Your past self becomes a trap",ParadoxKind.PastSelf,new Rect(x,-2.5f,1.5f,7));
            var ghost=Art("A delayed echo of you","player0",x,1,5,t.transform);var box=ghost.gameObject.AddComponent<BoxCollider2D>();box.isTrigger=true;box.size=new Vector2(.72f,1.5f);ghost.gameObject.AddComponent<SpikeTrap>();t.primary=ghost.transform;ghost.gameObject.SetActive(false);
        }
        static void PhaseWall(float x,float phase=0)
        {
            var t=Paradox("Time-running gate becomes intangible",ParadoxKind.PhaseGate,new Rect());t.continuous=true;t.phaseOffset=phase;
            t.primary=Plank("Freeze-solid clock shutter",x,2.2f,1.2f,2.2f,t.transform);t.solid=t.primary.GetComponent<BoxCollider2D>();
            Art("Shutter clock face","dial",x,1.25f,3,t.primary);
        }
        static void SwapLanding(float future,float past)
        {
            var t=Paradox("The god exchanges past and future",ParadoxKind.SwapPair,new Rect(past-1.8f,1.3f,3,4));t.airborneOnly=true;
            t.primary=Plank("The future safe landing",future,1,2.2f,.45f,t.transform);
            var pod=new GameObject("The past spike pod").transform;pod.SetParent(t.transform);pod.position=new Vector3(past,.5f,0);
            DangerousSpike(past-.4f,.5f,0,pod);DangerousSpike(past+.4f,.5f,0,pod);t.secondary=pod;
            Art("Past clock seal","dial",past,.05f,2,t.transform);Art("Future clock seal","dial",future,.05f,2,t.transform);
        }
        static void AgedSpan(float from,int count)
        {
            // Raised tiles leave jump clearance on the lower route. The final open slot and stair
            // let a fallen player get out even when the untouched tiles have not aged yet.
            for(int i=0;i<count-1;i++){var tile=Plank("A second of borrowed floor",from+1+i*2,1.8f,1.92f,.45f,terrain);tile.gameObject.AddComponent<TemporalTile>();}
            float end=from+count*2;Recovery(from-1,end+1);Plank("Permanent aging-floor exit step",end-.65f,-.65f,.8f,.5f,terrain);
        }
        static void StoppedShot(float from,float to,float y,float phase=0)
        {
            var t=Paradox("A stopped projectile becomes a platform",ParadoxKind.StopShot,new Rect());t.continuous=true;t.phaseOffset=phase;
            t.primary=Plank("Chrono-bolt",from,y,2.2f,.45f,t.transform);t.destination=new Vector3(to,y,0);t.solid=t.primary.GetComponent<BoxCollider2D>();t.solid.enabled=false;
            t.danger=DangerMask(t.primary,2.1f,.55f);TimeColumn(from);Art("Projectile clock core","dial",from,y-.2f,3,t.primary);t.primary.gameObject.SetActive(false);
        }
        static void BuriedClock(float x,float triggerX)
        {
            var t=Paradox("An impact rewinds out of the ground",ParadoxKind.ReverseRain,new Rect(triggerX,-1,2.5f,7));
            t.primary=Weight("Clock rising from its own impact",x,-3,t.transform);t.destination=new Vector3(x,1,0);t.danger=DangerMask(t.primary,1.65f,1.9f);t.primary.gameObject.SetActive(false);
        }
        static void Orbit(float x,float y,float rx,float ry,float phase=0)
        {
            var t=Paradox("The orbit takes back an entire revolution",ParadoxKind.OrbitClock,new Rect());t.continuous=true;t.phaseOffset=phase;t.orbitCenter=new Vector2(x,y);t.orbitRadius=new Vector2(rx,ry);
            var head=Art("Orbiting brass clock","clockweight",x+rx,y,4,t.transform);var box=head.gameObject.AddComponent<CircleCollider2D>();box.isTrigger=true;box.radius=.75f;head.gameObject.AddComponent<SpikeTrap>();t.primary=head.transform;
            Art("Orbit clock pivot","dial",x,y,2,t.transform);
            for(int i=0;i<12;i++){float angle=i*Mathf.PI/6;var stud=Art("Orbital track rivet","stone",x+Mathf.Cos(angle)*rx,y+Mathf.Sin(angle)*ry,-2,t.transform);stud.transform.localScale=Vector3.one*.12f;stud.color=PixelArt.Gold;}
        }
        static void FoundryBraces(int from,int to)
        {
            for(int x=from;x<to;x+=28){var beam=Art("Distant foundry crossbeam","stone",x,7,-10,scenery);beam.transform.localScale=new Vector3(8,.22f,1);beam.color=new Color(.55f,.65f,.72f);
                for(int y=-5;y<7;y++)Art("Distant foundry upright","brick",x-3.5f,y+.5f,-10,scenery).color=new Color(.55f,.65f,.72f);}
        }
    }
}

