// Static geometry/placement audit. It does not claim to solve moving-hazard timing.
var lines=new System.Collections.Generic.List<string>();
for(int number=1;number<=OopsieClocksie.ClockChapter.Count;number++){
    var scene=UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/"+(number==1?"OopsieClocksie":"OopsieClocksie_0"+number)+".unity");
    var game=UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClocksieGame>();var grounds=new System.Collections.Generic.List<UnityEngine.Bounds>();var nodes=new System.Collections.Generic.List<UnityEngine.Vector3>();
    foreach(var root in scene.GetRootGameObjects())foreach(var box in root.GetComponentsInChildren<UnityEngine.BoxCollider2D>(true)){
        if(box.gameObject.layer!=6||box.isTrigger||box.GetComponent<OopsieClocksie.ClocklingController>()!=null||box.GetComponent<OopsieClocksie.ChronoBlock>()!=null)continue;
        var trap=box.GetComponentInParent<OopsieClocksie.DeceptiveTrap>();if(trap!=null&&box.name!="Stepping stone")continue;
        if(box.GetComponentInParent<OopsieClocksie.TimeParadox>()!=null||box.GetComponent<OopsieClocksie.TemporalTile>()!=null||box.GetComponentInParent<OopsieClocksie.GodAttackWave>()!=null)continue;
        var center=box.transform.TransformPoint(box.offset);var size=UnityEngine.Vector2.Scale(box.size,box.transform.lossyScale);
        var bounds=new UnityEngine.Bounds(center,size);if(box.name.StartsWith("Ground "))grounds.Add(bounds);
        if(bounds.max.y<9)nodes.Add(new UnityEngine.Vector3(bounds.min.x,bounds.max.x,bounds.max.y));
    }
    int supported=0;foreach(var sr in UnityEngine.Object.FindObjectsByType<UnityEngine.SpriteRenderer>(UnityEngine.FindObjectsSortMode.None)){
        float half=sr.name=="Square-leaf garden tree"?.65f:sr.name=="Low pixel hedge"?1:sr.name=="Wildflower"?.35f:0;if(half==0)continue;
        bool footing=false;foreach(var b in grounds)if(sr.transform.position.x-half>=b.min.x && sr.transform.position.x+half<=b.max.x)footing=true;
        if(!footing)throw new System.Exception("Floating scenery: "+sr.name+" in "+number+" at "+sr.transform.position);supported++;
    }
    foreach(var trap in UnityEngine.Object.FindObjectsByType<OopsieClocksie.DeceptiveTrap>(UnityEngine.FindObjectsSortMode.None))if(trap.requireAirborne&&trap.primary!=null){
        var roof=trap.primary.GetComponent<UnityEngine.BoxCollider2D>();if(roof!=null){float bottom=trap.primary.position.y+roof.offset.y-roof.size.y/2;if(bottom<4)throw new System.Exception("Cramped concealed ceiling in "+number);}
    }
    // Reachability of fixed/recovery surfaces with the actual run speed and asymmetric gravity.
    float jump=game.player.jumpSpeed,gUp=29.43f,gDown=43.164f,apex=jump*jump/(2*gUp),upTime=jump/gUp;
    var reachable=new bool[nodes.Count];for(int i=0;i<nodes.Count;i++)if(nodes[i].x<=3&&nodes[i].y>=3&&UnityEngine.Mathf.Abs(nodes[i].z)<.1f)reachable[i]=true;
    for(int pass=0;pass<nodes.Count;pass++){bool changed=false;for(int a=0;a<nodes.Count;a++)if(reachable[a])for(int b=0;b<nodes.Count;b++)if(!reachable[b]){
        float rise=nodes[b].z-nodes[a].z;if(rise>apex-.15f)continue;
        float gap=UnityEngine.Mathf.Max(0,UnityEngine.Mathf.Max(nodes[b].x-nodes[a].y,nodes[a].x-nodes[b].y));float flight=upTime+UnityEngine.Mathf.Sqrt(2*(apex-rise)/gDown);
        if(gap+.5f<=game.player.runSpeed*flight-.4f){reachable[b]=true;changed=true;}
    }if(!changed)break;}
    bool finish=false;float end=UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClockChapter>().finishX;
    for(int i=0;i<nodes.Count;i++)if(reachable[i]&&nodes[i].x<=end&&nodes[i].y>=end&&UnityEngine.Mathf.Abs(nodes[i].z)<.1f)finish=true;
    if(!finish)throw new System.Exception("Disconnected recovery route in chapter "+number);
    lines.Add("Chapter "+number+": initial/recovery surfaces connect start to exit; "+supported+" scenery props supported.");
}
UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/OopsieClocksie.unity");
System.IO.File.WriteAllText("Verification/Current/campaign-geometry-result.txt",string.Join("\n",lines));return string.Join("\n",lines);

