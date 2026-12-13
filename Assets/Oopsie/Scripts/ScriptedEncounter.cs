using UnityEngine;

namespace OopsieClocksie
{
    public enum EncounterTrigger { Enter, Jump, Land }
    public enum EncounterKind { Reveal, Drop, FallingFloor, Slide, SlowJump, HangJump, RushJump, ReturnShot, RewindLanding, DoubleTake, LandingDebt, Lift, DoubleSweep, SplitFloor }

    // One authored joke per attempt. Activation is spatial/input-driven, never random or periodic.
    public sealed class ScriptedEncounter : MonoBehaviour
    {
        public EncounterKind kind;
        public EncounterTrigger activation;
        public Rect zone;
        public Transform primary, secondary;
        public Vector3 destination, secondaryDestination;
        public GameObject danger;
        public float delay = .15f, travel = .4f;
        [TextArea] public string solution;
        public bool Triggered { get; private set; }
        public bool Finished { get; private set; }
        public float Age { get; private set; }
        ClocksieGame game;
        Vector3 start, otherStart;
        bool visible, otherVisible, dangerVisible, effectApplied;

        void Awake()
        {
            game = FindFirstObjectByType<ClocksieGame>();
            if (primary != null) { start = primary.position; visible = primary.gameObject.activeSelf; }
            if (secondary != null) { otherStart = secondary.position; otherVisible = secondary.gameObject.activeSelf; }
            dangerVisible = danger != null && danger.activeSelf;
        }
        public void TryTrigger(EncounterTrigger cause, Vector2 position)
        {
            if (Triggered || game.State != RunState.Running || activation != cause || !zone.Contains(position)) return;
            Triggered = true; Age = 0;
            if (primary != null) primary.gameObject.SetActive(true);
            if (danger != null) danger.SetActive(true);
            if (kind == EncounterKind.SlowJump || kind == EncounterKind.DoubleTake) game.player.AlterJump(JumpClock.Slow, 1.05f);
            if (kind == EncounterKind.RushJump) game.player.AlterJump(JumpClock.Rush, .9f);
            game.PlaySound(kind == EncounterKind.Reveal || kind == EncounterKind.Drop || kind == EncounterKind.FallingFloor || kind == EncounterKind.Slide ? SoundCue.Warning : SoundCue.Soul);
        }
        void FixedUpdate()
        {
            if (game.State != RunState.Running) return;
            if (activation == EncounterTrigger.Enter) TryTrigger(EncounterTrigger.Enter, game.player.Body.position);
            if (!Triggered || Finished) return;
            Age += Time.fixedDeltaTime;
            float t = Mathf.Clamp01((Age - delay) / Mathf.Max(.05f, travel));
            switch (kind)
            {
                case EncounterKind.Reveal:
                case EncounterKind.Slide:
                case EncounterKind.FallingFloor:
                case EncounterKind.RewindLanding:
                case EncounterKind.LandingDebt:
                case EncounterKind.Lift:
                    Move(primary, start, destination, t);
                    if (t >= 1) Settle();
                    break;
                case EncounterKind.Drop:
                    Move(primary, start, destination, t * t);
                    if (t >= 1) { if (danger != null) danger.SetActive(false); Settle(); }
                    break;
                case EncounterKind.HangJump:
                    if (!effectApplied && Age >= .16f) { effectApplied = true; game.player.AlterJump(JumpClock.Hang, .48f); }
                    Sweep(t);
                    break;
                case EncounterKind.SlowJump:
                    Sweep(t);
                    break;
                case EncounterKind.RushJump:
                    if (Age > 1.1f) Finished = true;
                    break;
                case EncounterKind.ReturnShot:
                    // The return is a separate, fixed beat, rather than a random direction flip.
                    float path = Age < delay + travel ? t : 1 - Mathf.Clamp01((Age - delay - travel - .32f) / .48f);
                    Move(primary, start, destination, path);
                    if (Age > delay + travel + .85f) { primary.gameObject.SetActive(false); Finished = true; }
                    break;
                case EncounterKind.DoubleTake:
                    Move(primary, start, destination, t);
                    if (Age > delay + travel + .1f) primary.gameObject.SetActive(false);
                    if (Age >= .9f)
                    {
                        secondary.gameObject.SetActive(true);
                        Move(secondary, otherStart, secondaryDestination, Mathf.Clamp01((Age - .9f) / .35f));
                    }
                    if (Age > 1.8f) { secondary.gameObject.SetActive(false); Finished = true; }
                    break;
                case EncounterKind.DoubleSweep:
                    Move(primary, start, destination, t);
                    if (Age > delay + travel + .1f) primary.gameObject.SetActive(false);
                    if (Age >= 1.05f)
                    {
                        secondary.gameObject.SetActive(true);
                        Move(secondary, otherStart, secondaryDestination, Mathf.Clamp01((Age - 1.05f) / .72f));
                    }
                    if (Age > 1.9f) { secondary.gameObject.SetActive(false); Finished = true; }
                    break;
                case EncounterKind.SplitFloor:
                    Move(primary, start, destination, t);
                    Move(secondary, otherStart, secondaryDestination, Mathf.Clamp01((Age - .95f) / .3f));
                    if (Age > 1.3f) Settle();
                    break;
            }
        }
        static void Move(Transform item, Vector3 from, Vector3 to, float t)
        { if (item != null) item.position = Vector3.Lerp(from, to, t); }
        void Sweep(float t)
        {
            Move(primary, start, destination, t);
            if (Age > delay + travel + .15f) { if (primary != null) primary.gameObject.SetActive(false); Finished = true; }
        }
        void Settle()
        {
            Finished = true;
            if (primary != null && Mathf.Abs(primary.position.x - game.player.Body.position.x) < 18)
            { game.Burst(primary.position, kind == EncounterKind.RewindLanding ? PixelArt.Mint : PixelArt.Gold, 5); game.PlaySound(SoundCue.Smash); }
        }
        public void ResetAttempt()
        {
            Triggered = Finished = effectApplied = false; Age = 0;
            if (primary != null) { primary.position = start; primary.gameObject.SetActive(visible); }
            if (secondary != null) { secondary.position = otherStart; secondary.gameObject.SetActive(otherVisible); }
            if (danger != null) danger.SetActive(dangerVisible);
        }
        void OnDrawGizmosSelected()
        { Gizmos.color = PixelArt.Gold; Gizmos.DrawWireCube(zone.center, zone.size); }
    }
}
