using UnityEngine;

namespace OopsieClocksie
{
    public enum TrapKind { LateFloor, BellWeight, Branch, ShyLanding, RefugeDrop, EchoHands, RisingDais, EvasiveDoor, LastBridge, RewindSaw, SlowAmbush, FastCorridor, FloorTeeth, PlayerRewind }

    // A fixed local time gag. Each death restores its authored pose and phase.
    public sealed class DeceptiveTrap : MonoBehaviour
    {
        public TrapKind kind;
        public Rect trigger;
        public bool requireAirborne;
        public bool continuous;
        public float phaseOffset;
        public Transform primary, secondary;
        public Vector3 primaryTarget, secondaryTarget;
        public GameObject reveal, movingDanger;
        public float delay = .12f, duration = .4f;
        public Rect influence;
        public Transform dialHand;
        public SpriteRenderer dial;
        public bool Triggered { get; private set; }
        public bool Settled { get; private set; }
        public float Age { get; private set; }
        ClocksieGame game;
        Vector3 primaryStart, secondaryStart;
        Quaternion primaryRotation, secondaryRotation;
        bool primaryVisible, secondaryVisible, revealVisible, dangerVisible;
        float trailBeat;
        int previousBeat = -1;
        bool playerRewound;

        // These are local time pockets, never an input lock or a global Time.timeScale change.
        public float MovementRate(Vector2 position)
        {
            if (!Triggered || !influence.Contains(position)) return 1;
            if (kind == TrapKind.SlowAmbush && Age < 3.2f) return Age<2.3f ? .5f : 1.35f;
            if (kind == TrapKind.FastCorridor) {float b=Age%3.2f;return b<1.15f ? 1.6f : b<1.6f ? .55f : 1;}
            return 1;
        }

        void Awake()
        {
            game = FindFirstObjectByType<ClocksieGame>();
            if (primary != null) { primaryStart = primary.localPosition; primaryRotation = primary.localRotation; primaryVisible = primary.gameObject.activeSelf; }
            if (secondary != null) { secondaryStart = secondary.localPosition; secondaryRotation = secondary.localRotation; secondaryVisible = secondary.gameObject.activeSelf; }
            revealVisible = reveal != null && reveal.activeSelf; dangerVisible = movingDanger != null && movingDanger.activeSelf;
        }
        void Update()
        {
            if (game.State != RunState.Running && game.State != RunState.Dead) return;
            if (continuous && !Triggered) { Triggered = true; Age = phaseOffset; }
            if (!Triggered && game.State == RunState.Running && trigger.Contains(game.player.Body.position)
                && (!requireAirborne || (!game.player.Grounded && game.player.Body.position.y > 1.3f))) Activate();
            if (!Triggered) return;
            bool loop = kind == TrapKind.EchoHands || kind == TrapKind.RewindSaw || kind == TrapKind.FastCorridor;
            bool pocket = (kind == TrapKind.SlowAmbush && Age < 3.8f) || (kind == TrapKind.FastCorridor && Age < 2.8f);
            if (Settled && !loop && !pocket) return;
            Age += Time.deltaTime;
            TickTimeTell();
            float t = Mathf.Clamp01((Age - delay) / Mathf.Max(.05f, duration));
            float eased = t * t * (3 - 2 * t);
            switch (kind)
            {
                case TrapKind.PlayerRewind:
                    if(!playerRewound && Age>.12f){playerRewound=true;game.RewindPlayer();}t=Age/.2f;break;
                case TrapKind.FastCorridor:
                    float rush=Age%3.2f;
                    float travel=rush<.65f?rush/.65f:rush<1.4f?1:rush<1.75f?1-(rush-1.4f)/.35f:0;
                    if(primary!=null)primary.localPosition=Vector3.Lerp(primaryStart,primaryTarget,travel);return;
                case TrapKind.Branch:
                    // It appears to finish, rewinds under the first landing, then becomes a real bridge.
                    float angle = Age < .34f ? Mathf.Lerp(90, 0, Mathf.Clamp01(Age / .34f))
                        : Age < .72f ? 0 : Age < .88f ? Mathf.Lerp(0, 58, (Age - .72f) / .16f)
                        : Age < 1.25f ? 58 : Mathf.Lerp(58, 0, Mathf.Clamp01((Age - 1.25f) / .40f));
                    if (primary != null) primary.localRotation = Quaternion.Euler(0, 0, angle);
                    t = Age / 1.65f;
                    break;
                case TrapKind.EchoHands:
                    float beat = Age % 4.4f;
                    float clock = beat < 1.05f ? beat : beat < 1.85f ? 1.05f : beat < 2.3f ? 1.05f + (beat - 1.85f) * 2.5f : 2.175f + (beat - 2.3f) * (.6175268f / 2.1f);
                    if (primary != null) primary.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(clock * 2.25f) * 68);
                    if (secondary != null) secondary.localRotation = Quaternion.Euler(0, 0, Mathf.Sin((clock - .65f) * 2.25f) * 68);
                    return;
                case TrapKind.RewindSaw:
                    float cycle = Age % 3.6f;
                    float path = cycle < 1.3f ? cycle / 1.3f : cycle < 1.72f ? 1
                        : cycle < 2.14f ? 1 - (cycle - 1.72f) / .42f : 0;
                    if (primary != null) primary.localPosition = Vector3.Lerp(primaryStart, primaryTarget, path);
                    return;
                case TrapKind.EvasiveDoor:
                    float rewind = Age < .6f ? Mathf.Clamp01(Age / .6f) : Age < .92f ? 1 : 1 - Mathf.Clamp01((Age - .92f) / .26f);
                    if (primary != null) primary.localPosition = Vector3.Lerp(primaryStart, primaryTarget, rewind);
                    if (secondary != null) secondary.localPosition = Vector3.Lerp(secondaryStart, secondaryTarget, Mathf.Clamp01((Age - .40f) / .38f));
                    t = Mathf.Clamp01(Age / 1.18f);
                    break;
                case TrapKind.BellWeight:
                    float freeze = Mathf.Clamp(Mathf.InverseLerp(primaryStart.y, primaryTarget.y, 4.2f), .1f, .95f);
                    float fall = Age < .30f ? Mathf.Clamp01((Age - .08f) / .22f) * freeze
                        : Age < 1.16f ? freeze : Mathf.Lerp(freeze, 1, Mathf.Clamp01((Age - 1.16f) / .18f));
                    if (primary != null) primary.localPosition = Vector3.Lerp(primaryStart, primaryTarget, fall);
                    t = fall;
                    break;
                case TrapKind.ShyLanding:
                    Vector3 fakeLanding = primaryStart + Vector3.right * 2.4f;
                    if (primary != null) primary.localPosition = Age < .52f
                        ? Vector3.Lerp(primaryStart, fakeLanding, Mathf.Clamp01(Age / .52f))
                        : Vector3.Lerp(fakeLanding, primaryTarget, Mathf.Clamp01((Age - .70f) / .28f));
                    t = Age / .98f;
                    break;
                case TrapKind.LastBridge:
                    float drop = Age < .16f ? Age / .16f * .25f : Age < 1.02f ? .25f : Mathf.Lerp(.25f, 1, Mathf.Clamp01((Age - 1.02f) / .18f));
                    if (primary != null) primary.localPosition = Vector3.Lerp(primaryStart, primaryTarget, drop);
                    t = drop;
                    break;
                default:
                    if (primary != null) primary.localPosition = Vector3.Lerp(primaryStart, primaryTarget, eased);
                    break;
            }
            if (!Settled && t >= 1)
            {
                Settled = true;
                if (movingDanger != null && (kind == TrapKind.RefugeDrop || kind == TrapKind.EvasiveDoor || kind == TrapKind.BellWeight)) movingDanger.SetActive(false);
                if (primary != null) game.Burst(primary.position, PixelArt.Gold, 5);
                game.PlaySound(SoundCue.Smash);
            }
        }
        void TickTimeTell()
        {
            float rate = 1;
            if (kind == TrapKind.RewindSaw) { float b = Age % 3.6f; rate = b < 1.3f ? 1 : b < 1.72f ? 0 : b < 2.14f ? -3.2f : 0; }
            else if (kind == TrapKind.BellWeight) rate = Age < .30f ? 1 : Age < 1.16f ? 0 : Age < 1.34f ? 5 : 0;
            else if (kind == TrapKind.Branch) rate = Age < .34f ? 2 : Age < .72f ? 0 : Age < .88f ? -4 : Age < 1.25f ? 0 : 2;
            else if (kind == TrapKind.ShyLanding) rate = Age < .52f ? .5f : Age < .70f ? 0 : -4;
            else if (kind == TrapKind.SlowAmbush) rate = Age < 2.3f ? .3f : Age<3.2f?3:1;
            else if (kind == TrapKind.FastCorridor) {float b=Age%3.2f;rate=b<1.15f ? 4 : b<1.6f ? .4f : 1;}
            else if (kind == TrapKind.EchoHands) { float b = Age % 4.4f; rate = b < 1.05f ? 1 : b < 1.85f ? 0 : b < 2.3f ? 4 : .74f; }
            else if (kind == TrapKind.LastBridge) rate = Age < .16f ? 1 : Age < 1.02f ? 0 : 5;
            else if (kind == TrapKind.EvasiveDoor) rate = Age < .6f ? 2 : Age < .92f ? 0 : -4;
            Color tint = rate < 0 ? PixelArt.Hex("cc92ef") : rate == 0 ? PixelArt.Hex("a9efff") : rate > 1.5f ? PixelArt.Red : rate < .7f ? PixelArt.Hex("7cb9ff") : PixelArt.Gold;
            if (dialHand != null) dialHand.Rotate(0, 0, -120 * rate * Time.deltaTime);
            if (dial != null) dial.color = tint;
            if(primary!=null && kind==TrapKind.RewindSaw)primary.Rotate(0,0,-180*rate*Time.deltaTime);
            int stage = rate < 0 ? -1 : rate == 0 ? 0 : rate > 1.5f ? 2 : 1;
            bool nearby = primary != null && Mathf.Abs(primary.position.x - game.player.Body.position.x) < 19;
            if (stage != previousBeat && dial != null) { if(nearby) { game.Burst(dial.transform.position, tint, 4); game.PlaySound(SoundCue.Warning); } previousBeat = stage; }
            trailBeat += Time.deltaTime;
            if (nearby && (rate < 0 || rate > 1.5f) && trailBeat > .1f)
            { trailBeat = 0; game.Burst(primary.position, tint, 1); }
        }
        void Activate()
        {
            Triggered = true; Age = 0;
            if (primary != null) primary.gameObject.SetActive(true);
            if (secondary != null) secondary.gameObject.SetActive(true);
            if (reveal != null) reveal.SetActive(true);
            if (movingDanger != null) movingDanger.SetActive(true);
            game.PlaySound(SoundCue.Warning); game.Burst(new Vector3(trigger.center.x, .6f, 0), PixelArt.Gold, 5);
        }
        public void ResetRun()
        {
            Triggered = false; Settled = false; Age = 0; previousBeat = -1; trailBeat = 0;playerRewound=false;
            if (dialHand != null) dialHand.localRotation = Quaternion.identity;
            if (dial != null) dial.color = Color.white;
            if (primary != null) { primary.localPosition = primaryStart; primary.localRotation = primaryRotation; primary.gameObject.SetActive(primaryVisible); }
            if (secondary != null) { secondary.localPosition = secondaryStart; secondary.localRotation = secondaryRotation; secondary.gameObject.SetActive(secondaryVisible); }
            if (reveal != null) reveal.SetActive(revealVisible);
            if (movingDanger != null) movingDanger.SetActive(dangerVisible);
        }
        void OnDrawGizmosSelected()
        { Gizmos.color = PixelArt.Gold; Gizmos.DrawWireCube(new Vector3(trigger.center.x, trigger.center.y, 0), new Vector3(trigger.width, trigger.height, 0)); }
    }
}
