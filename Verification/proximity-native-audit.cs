var report=new System.Collections.Generic.List<string>();int total=0;
void Check(bool pass,string label){if(!pass)throw new System.Exception(label);}
for(int n=2;n<=5;n++)
{
    var scene=UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/"+OopsieClocksie.ClockChapter.SceneName(n)+".unity");
    Check(UnityEngine.Object.FindObjectsByType<OopsieClocksie.ScriptedEncounter>(UnityEngine.FindObjectsSortMode.None).Length==0,"former scripted encounters remain in "+n);
    Check(UnityEngine.Object.FindObjectsByType<OopsieClocksie.DeceptiveTrap>(UnityEngine.FindObjectsSortMode.None).Length==0,"former deceptive traps remain in "+n);
    Check(UnityEngine.Object.FindObjectsByType<OopsieClocksie.TimeParadox>(UnityEngine.FindObjectsSortMode.None).Length==0,"former paradox traps remain in "+n);
    Check(UnityEngine.Object.FindObjectsByType<OopsieClocksie.CheckpointFlag>(UnityEngine.FindObjectsSortMode.None).Length==0,"real checkpoint remains in "+n);
    var gags=UnityEngine.Object.FindObjectsByType<OopsieClocksie.GagTrap>(UnityEngine.FindObjectsSortMode.None);
    Check(gags.Length==(n==2||n==4?11:10),"native gag inventory "+n);total+=gags.Length;
    foreach(var g in gags)
    {
        Check(g.name.StartsWith("GAG ")&&!string.IsNullOrEmpty(g.solution),"gag has no authored solution");
        if(g.kind==OopsieClocksie.GagKind.DropGift||g.kind==OopsieClocksie.GagKind.FalseCheckpoint||g.kind==OopsieClocksie.GagKind.WaitingRoom||g.kind==OopsieClocksie.GagKind.CeilingInvoice||g.kind==OopsieClocksie.GagKind.LowCeiling)
            Check(g.primary.position.y>=22&&!g.primary.gameObject.activeSelf,"overhead surprise exposed before trigger: "+g.name);
        if(g.kind==OopsieClocksie.GagKind.Teeth&&!g.name.StartsWith("GAG 22")||g.kind==OopsieClocksie.GagKind.BehindYou||g.kind==OopsieClocksie.GagKind.FinishTape||g.kind==OopsieClocksie.GagKind.ReverseDrop)
            Check(g.primary.position.y<0&&!g.primary.gameObject.activeSelf,"underground surprise exposed: "+g.name);
        if(g.kind==OopsieClocksie.GagKind.FourNope)Check(!g.reveal.activeSelf&&g.secondary.GetComponent<UnityEngine.BoxCollider2D>().size.y>6,"ladder/gate geometry");
    }
    var waves=UnityEngine.Object.FindObjectsByType<OopsieClocksie.GodAttackWave>(UnityEngine.FindObjectsSortMode.None);Check(waves.Length==(n==5?6:0),"boss wave count");
    foreach(var wave in waves)Check(wave.name.StartsWith("APPOINTMENT "),"old boss score remains");
    int panels=UnityEngine.Object.FindObjectsByType<OopsieClocksie.WorldSign>(UnityEngine.FindObjectsSortMode.None).Length;Check(panels==(n==2||n==4?1:0),"only terminal dead-end punchline boards remain");report.Add("Chapter "+n+": "+panels+" terminal punchline boards; "+gags.Length+" gags; "+waves.Length+" newly authored boss waves; old course components absent; surprise rigs concealed.");
}
Check(total==42,"42 authored encounters including secret and fake exits");
UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/OopsieClocksie.unity");
report.Add("Total: 42 authored encounters, including secret vault and false chapter machines. Chapter one was not regenerated.");
System.IO.File.WriteAllText("Verification/Current/absurd-native-result.txt",string.Join("\n",report));return string.Join("\n",report);


