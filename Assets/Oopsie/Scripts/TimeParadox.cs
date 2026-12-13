using UnityEngine;

namespace OopsieClocksie
{
    public enum ParadoxKind { PastSelf, SwapPair, StopShot, ReverseRain, PhaseGate, OrbitClock }

    // Spatial time tricks, separate from the earlier speed pockets and concealed spike gags.
    public sealed class TimeParadox : MonoBehaviour
    {
        public ParadoxKind kind;
        public Rect trigger;
        public bool continuous, airborneOnly;
        public float phaseOffset;
        public Transform primary, secondary;
        public GameObject danger;
        public BoxCollider2D solid;
        public Vector2 orbitCenter, orbitRadius=new Vector2(2.5f,2);
        public Vector3 destination;
        public bool Triggered { get; private set; }
        public bool Settled { get; private set; }
        public float Age { get; private set; }
        public bool Frozen { get; private set; }
        ClocksieGame game;
        Vector3 start, otherStart;
        Quaternion rotation;
        bool visible, otherVisible, dangerVisible, solidEnabled;
        Collider2D echoCollider;
        SpriteRenderer[] art;
        Color[] colors;
        float trail;

        void Awake()
        {
            game=FindFirstObjectByType<ClocksieGame>();start=primary.localPosition;rotation=primary.localRotation;visible=primary.gameObject.activeSelf;
            if(secondary!=null){otherStart=secondary.localPosition;otherVisible=secondary.gameObject.activeSelf;}
            dangerVisible=danger!=null&&danger.activeSelf;solidEnabled=solid!=null&&solid.enabled;
            echoCollider=kind==ParadoxKind.PastSelf?primary.GetComponent<Collider2D>():null;
            art=primary.GetComponentsInChildren<SpriteRenderer>(true);colors=new Color[art.Length];for(int i=0;i<art.Length;i++)colors[i]=art[i].color;
        }
        void Update()
        {
            if(game.State!=RunState.Running&&game.State!=RunState.Dead)return;
            if(!Triggered){
                if(continuous){Triggered=true;Age=phaseOffset;}
                else if(game.State==RunState.Running&&trigger.Contains(game.player.Body.position)&&(!airborneOnly||!game.player.Grounded))Activate();
            }
            if(!Triggered||Settled)return;
            Age+=Time.deltaTime;bool wasFrozen=Frozen;
            switch(kind)
            {
                case ParadoxKind.PastSelf:
                    bool lethal=Age>=.65f&&Age<1.65f;echoCollider.enabled=lethal;
                    Tint(lethal?new Color(1,.35f,.45f,.85f):new Color(.65f,.9f,1,Mathf.Lerp(.4f,0,Mathf.InverseLerp(1.65f,1.95f,Age))));
                    if(Age>=1.95f){primary.gameObject.SetActive(false);Settled=true;}
                    break;
                case ParadoxKind.SwapPair:
                    float swap=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.12f,.65f,Age)),arc=Mathf.Sin(swap*Mathf.PI)*.7f;
                    primary.localPosition=Vector3.Lerp(start,new Vector3(otherStart.x,start.y,start.z),swap)+Vector3.up*arc;
                    secondary.localPosition=Vector3.Lerp(otherStart,new Vector3(start.x,otherStart.y,otherStart.z),swap)+Vector3.up*arc;
                    if(Age>=.65f){Settled=true;game.Burst(primary.position,PixelArt.Mint,7);}
                    break;
                case ParadoxKind.StopShot:
                    float shot=Age%3.8f;Frozen=shot>=.5f&&shot<1.8f;
                    bool flying=shot<2.25f;primary.gameObject.SetActive(flying);
                    float path=shot<.5f?shot/.5f:shot<1.8f?1:1-Mathf.Clamp01((shot-1.8f)/.45f);
                    primary.localPosition=Vector3.Lerp(start,destination,path);solid.enabled=Frozen;danger.SetActive(flying&&!Frozen);
                    Tint(Frozen?PixelArt.Mint:PixelArt.Red);if(!Frozen&&flying)Trail(PixelArt.Red);
                    break;
                case ParadoxKind.ReverseRain:
                    float rise=Age<.48f?Mathf.SmoothStep(0,1,Age/.48f):1;
                    if(Age<1.12f)primary.localPosition=Vector3.Lerp(start,new Vector3(start.x,5.2f,start.z),rise);
                    else primary.localPosition=Vector3.Lerp(new Vector3(start.x,5.2f,start.z),destination,Mathf.Clamp01((Age-1.12f)/.3f));
                    Frozen=Age>=.48f&&Age<1.12f;
                    Tint(Frozen?PixelArt.Mint:Color.white);
                    if(Age>=1.42f){Settled=true;danger.SetActive(false);game.Burst(primary.position,PixelArt.Gold,8);game.PlaySound(SoundCue.Smash);}
                    break;
                case ParadoxKind.PhaseGate:
                    bool wantsSolid=Age%3.2f<1.5f;var center=(Vector2)primary.TransformPoint(solid.offset);
                    var size=Vector2.Scale(solid.size,primary.lossyScale);
                    bool occupied=Mathf.Abs(game.player.Body.position.x-center.x)<size.x/2+.4f&&Mathf.Abs(game.player.Body.position.y-center.y)<size.y/2+.8f;
                    solid.enabled=wantsSolid&&(!occupied||solid.enabled);Frozen=solid.enabled;
                    Tint(Frozen?Color.white:new Color(.6f,1,1,.28f));
                    break;
                case ParadoxKind.OrbitClock:
                    float beat=Age%5.2f,u=beat<2.4f?beat/2.4f:beat<3.2f?1:beat<3.9f?1-(beat-3.2f)/.7f:0;
                    float angle=u*Mathf.PI*2;primary.localPosition=new Vector3(orbitCenter.x+Mathf.Cos(angle)*orbitRadius.x,orbitCenter.y+Mathf.Sin(angle)*orbitRadius.y,0);
                    Frozen=beat>=2.4f&&beat<3.2f||beat>=3.9f;
                    primary.localRotation=Quaternion.Euler(0,0,-u*360);
                    if(beat>=3.2f&&beat<3.9f)Trail(PixelArt.Hex("c09ad9"));
                    break;
            }
            if(Frozen!=wasFrozen&&primary.gameObject.activeInHierarchy&&Mathf.Abs(primary.position.x-game.player.Body.position.x)<18)
            {game.Burst(primary.position,Frozen?PixelArt.Mint:PixelArt.Hex("c09ad9"),5);game.PlaySound(SoundCue.Warning);}
        }
        void Activate()
        {
            Triggered=true;Age=0;primary.gameObject.SetActive(true);if(secondary!=null)secondary.gameObject.SetActive(true);
            if(kind==ParadoxKind.PastSelf){
                primary.position=game.player.Body.position;echoCollider.enabled=false;
                var pose=game.player.GetComponent<SpriteRenderer>();art[0].sprite=pose.sprite;art[0].flipX=pose.flipX;
            }
            if(danger!=null)danger.SetActive(true);
            game.PlaySound(SoundCue.Soul);
        }
        void Tint(Color color){foreach(var sprite in art)sprite.color=color;}
        void Trail(Color tint)
        {
            trail+=Time.deltaTime;if(trail>.1f&&Mathf.Abs(primary.position.x-game.player.Body.position.x)<18){trail=0;game.Burst(primary.position,tint,1);}
        }
        public void ResetAttempt()
        {
            Triggered=false;Settled=false;Frozen=false;Age=0;trail=0;
            primary.localPosition=start;primary.localRotation=rotation;primary.gameObject.SetActive(visible);
            if(secondary!=null){secondary.localPosition=otherStart;secondary.gameObject.SetActive(otherVisible);}
            if(solid!=null)solid.enabled=solidEnabled;if(danger!=null)danger.SetActive(dangerVisible);
            if(echoCollider!=null)echoCollider.enabled=false;for(int i=0;i<art.Length;i++)art[i].color=colors[i];
        }
    }
}
