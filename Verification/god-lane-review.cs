UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/OopsieClocksie_05.unity");
var report=new System.Collections.Generic.List<string>();int checkedLanes=0;
foreach(var wave in UnityEngine.Object.FindObjectsByType<OopsieClocksie.GodAttackWave>(UnityEngine.FindObjectsSortMode.None))
{
    if(wave.triggerX!=57&&wave.triggerX!=157&&wave.triggerX!=209)continue;
    foreach(var bolt in wave.bolts)
    {
        float target=wave.triggerX+7*(bolt.delay+.24f+bolt.travel);
        if(UnityEngine.Mathf.Abs(bolt.to.x-target)>.7f)throw new System.Exception("Drop misses the normal forward route: "+wave.name);
        if(bolt.landing!=null&&bolt.landing.isTrigger)throw new System.Exception("Thrown obstacle must be solid after impact");
        report.Add(wave.name+": drop at "+bolt.to.x+", running reference "+target.ToString("0.00"));checkedLanes++;
    }
}
if(checkedLanes!=9)throw new System.Exception("Missing rain lanes");
UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/OopsieClocksie.unity");
System.IO.File.WriteAllText("Verification/Current/god-lane-review.txt","PASSED nine fixed rain lanes intercept the normal forward trajectory. This is an arrival-time check, not a full boss clear.\n"+string.Join("\n",report));
return "Nine authored rain lanes intersect the normal forward trajectory; boss opening/boomerang timings unchanged.";
