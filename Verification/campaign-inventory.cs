var lines = new System.Collections.Generic.List<string>();
void Check(bool pass,string label){if(!pass)throw new System.Exception(label);}
for(int n=1;n<=5;n++)
{
    UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/"+OopsieClocksie.ClockChapter.SceneName(n)+".unity");
    var chapter=UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClockChapter>();
    var traps=UnityEngine.Object.FindObjectsByType<OopsieClocksie.ScriptedEncounter>(UnityEngine.FindObjectsSortMode.None);
    var old=UnityEngine.Object.FindObjectsByType<OopsieClocksie.DeceptiveTrap>(UnityEngine.FindObjectsSortMode.None);
    var waves=UnityEngine.Object.FindObjectsByType<OopsieClocksie.GodAttackWave>(UnityEngine.FindObjectsSortMode.None);
    Check(chapter.number==n&&chapter.finishX==80+n*32,"chapter metadata "+n);
    Check(UnityEngine.Object.FindObjectsByType<OopsieClocksie.CheckpointFlag>(UnityEngine.FindObjectsSortMode.None).Length==0,"no checkpoints "+n);
    Check(UnityEngine.Object.FindObjectsByType<OopsieClocksie.TimeParadox>(UnityEngine.FindObjectsSortMode.None).Length==0,"no repeated old paradox course "+n);
    Check(old.Length==(n==4?1:0),"only chapter four has the single false-exit callback");
    foreach(var t in old)Check(t.dial==null&&t.kind==OopsieClocksie.TrapKind.EvasiveDoor,"no old speed pockets or timing dials");
    if(n==1)
    {
        Check(traps.Length==0&&UnityEngine.Object.FindObjectsByType<OopsieClocksie.SpikeTrap>(UnityEngine.FindObjectsSortMode.None).Length==0,"chapter one has no hidden or spike traps");
        foreach(var b in UnityEngine.Object.FindObjectsByType<OopsieClocksie.ChronoBlock>(UnityEngine.FindObjectsSortMode.None))Check(b.reward==OopsieClocksie.BlockReward.Coin,"chapter one has only honest item rewards");
    }
    if(n==2)foreach(var t in traps)Check(t.kind==OopsieClocksie.EncounterKind.Reveal||t.kind==OopsieClocksie.EncounterKind.Drop||t.kind==OopsieClocksie.EncounterKind.Slide||t.kind==OopsieClocksie.EncounterKind.FallingFloor,"chapter two has no time manipulation");
    foreach(var t in traps)Check(!string.IsNullOrEmpty(t.solution)&&t.zone.width>0,"every encounter has an authored solution");
    Check(waves.Length==(n==5?10:0),"god attacks only in chapter five");
    Check(UnityEngine.Object.FindObjectsByType<OopsieClocksie.TimeGodAssault>(UnityEngine.FindObjectsSortMode.None).Length==(n==5?1:0),"god follows only in chapter five");
    int shots=0,solid=0;
    foreach(var wave in waves)
    {
        Check(wave.bolts.Length>0&&!string.IsNullOrEmpty(wave.solution),"authored wave solution");
        foreach(var b in wave.bolts){Check(b.body!=null&&b.travel>.1f&&b.delay>=.3f,"valid fixed projectile");shots++;if(b.landing!=null)solid++;}
    }
    if(n==5)Check(solid==3,"three god-thrown obstacles settle into solid clocks");
    var door=UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ThroneDoor>();Check(door!=null&&UnityEngine.Mathf.Abs(door.transform.position.x-chapter.finishX)<.01f,"native exit position");
    lines.Add("Chapter "+n+": finish "+chapter.finishX+", encounters "+traps.Length+", god waves "+waves.Length+", shots "+shots+", solid throws "+solid+"; identity and solution checks passed.");
}
Check(UnityEditor.EditorBuildSettings.scenes.Length==5,"all five transition scenes included");
UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/OopsieClocksie.unity");
System.IO.File.WriteAllText("Verification/Current/campaign-inventory-result.txt",string.Join("\n",lines));return string.Join("\n",lines);
