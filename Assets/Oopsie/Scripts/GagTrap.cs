using UnityEngine;

namespace OopsieClocksie
{
    public enum GagCue { Enter, Jump, Land, Block, Turn }
    public enum GagKind { RewardPit, Teeth, PaperWall, DropGift, ShyReward, Cardboard, FalseCheckpoint, Punchline, SlowDebt, MissingFloor, CeilingInvoice, FloorRefund, WaitingRoom, ReverseDrop, Commuter, HelpfulStep, FourNope, BehindYou, BoxBaby, Elevator, FinishTape, LiteralDuck, Sticker, FakeDeath, Coward, JumpSlide, HangDebt, RushDebt, FalseExit, LowCeiling }

    // The joke's trigger, response and punchline are authored together. No surprise is rerolled.
    public sealed class GagTrap : MonoBehaviour
    {
        public GagKind kind;
        public GagCue cue;
        public Rect zone;
        public Transform primary, secondary;
        public Vector3 destination, secondaryTarget;
        public GameObject reveal, damage;
        public WorldSign sign, extraSign;
        public float delay = .1f, duration = .3f;
        [TextArea] public string solution;
        public bool Triggered { get; private set; }
        public bool Finished { get; private set; }
        public int Responses { get; private set; }
        public float Age { get; private set; }
        public float PortalFade => kind == GagKind.FalseExit && Triggered && !Finished ? Mathf.Min(Mathf.Clamp01(Age / .35f), Mathf.Clamp01((.9f - Age) / .35f)) : 0;
        ClocksieGame game;
        Vector3 start, otherStart, scale, from, target;
        Quaternion rotation;
        bool visible, otherVisible, revealVisible, damageVisible, colliderEnabled, applied;
        Collider2D primaryCollider;

        void Awake()
        {
            game = FindFirstObjectByType<ClocksieGame>();
            if (primary != null)
            {
                start = primary.position; scale = primary.localScale; rotation = primary.localRotation; visible = primary.gameObject.activeSelf;
                primaryCollider = primary.GetComponent<Collider2D>(); colliderEnabled = primaryCollider != null && primaryCollider.enabled;
            }
            if (secondary != null) { otherStart = secondary.position; otherVisible = secondary.gameObject.activeSelf; }
            revealVisible = reveal != null && reveal.activeSelf; damageVisible = damage != null && damage.activeSelf;
        }
        public void TryTrigger(GagCue action, Vector2 position)
        {
            bool repeat = kind == GagKind.ShyReward || kind == GagKind.FourNope;
            int limit = kind == GagKind.FourNope ? 4 : 8;
            if (!isActiveAndEnabled || game.State != RunState.Running || action != cue || !zone.Contains(position)
                || (Triggered && (!repeat || Responses >= limit || Age < .25f))) return;
            // Each refusal follows the obstacle, so four jumps at one safe spot cannot open the gate.
            if (kind == GagKind.FourNope && (position.x < primary.position.x - 3.5f || position.x > primary.position.x - 1.3f)) return;
            Triggered = true; Finished = false; Age = 0; Responses++;
            if (primary != null) { from = primary.position; target = destination; primary.gameObject.SetActive(true); }
            if (damage != null) damage.SetActive(true);
            if (kind == GagKind.ShyReward) target = start + Vector3.up * (Responses * .72f);
            if (kind == GagKind.FourNope)
            {
                target = Responses < 4 ? start + Vector3.right * (Responses * 1.15f) : start + Vector3.down * 4;
                if (Responses == 4) { reveal.SetActive(true); game.PlaySound(SoundCue.Checkpoint); if (extraSign != null) extraSign.visible = true; }
            }
            if (kind == GagKind.Punchline || kind == GagKind.MissingFloor) ShowSign();
            if (kind == GagKind.FakeDeath) game.PlaySound(SoundCue.Death);
            game.PlaySound(kind == GagKind.SlowDebt || kind == GagKind.ReverseDrop ? SoundCue.Soul : SoundCue.Warning);
        }
        void FixedUpdate()
        {
            if (game.State != RunState.Running) return;
            if (cue == GagCue.Enter) TryTrigger(GagCue.Enter, game.player.Body.position);
            if (cue == GagCue.Turn && game.player.MoveInput < -.3f) TryTrigger(GagCue.Turn, game.player.Body.position);
            if (!Triggered || Finished) return;
            Age += Time.fixedDeltaTime;
            float t = Mathf.Clamp01((Age - delay) / Mathf.Max(.05f, duration));
            switch (kind)
            {
                case GagKind.SlowDebt:
                case GagKind.HangDebt:
                case GagKind.RushDebt:
                    // Let the takeoff happen before stealing it. A remains usable throughout.
                    if (!applied && Age >= delay)
                    {
                        applied = true;
                        game.player.AlterJump(kind == GagKind.SlowDebt ? JumpClock.Crawl : kind == GagKind.HangDebt ? JumpClock.Hang : JumpClock.Rush, duration);
                        game.Burst(game.player.Body.position, PixelArt.Mint, 10);
                    }
                    if (Age > delay + duration) Finish();
                    break;
                case GagKind.RewardPit:
                    if (Age > .05f && primaryCollider != null) primaryCollider.enabled = false;
                    Move(primary, Vector3.Lerp(from, target, t * t));
                    if (t == 1) { primary.gameObject.SetActive(false); Finish(); }
                    break;
                case GagKind.Teeth:
                case GagKind.BehindYou:
                case GagKind.FinishTape:
                case GagKind.HelpfulStep:
                case GagKind.ShyReward:
                case GagKind.JumpSlide:
                    Move(primary, Vector3.Lerp(from, target, Mathf.SmoothStep(0, 1, t)));
                    if (kind == GagKind.HelpfulStep && secondary != null && Age > .12f) { secondary.gameObject.SetActive(true); Move(secondary, Vector3.Lerp(otherStart, secondaryTarget, Mathf.Clamp01((Age-.12f)/.12f))); }
                    if (t == 1) { ShowSign(); Finished = true; }
                    break;
                case GagKind.DropGift:
                case GagKind.FalseCheckpoint:
                case GagKind.WaitingRoom:
                case GagKind.CeilingInvoice:
                case GagKind.LowCeiling:
                    Move(primary, Vector3.Lerp(from, target, t * t));
                    if (t == 1)
                    {
                        if (damage != null) damage.SetActive(false);
                        Finish();
                    }
                    break;
                case GagKind.PaperWall:
                case GagKind.Sticker:
                    if (primary != null) primary.localScale = new Vector3(scale.x * (1 - t), scale.y, scale.z);
                    if (t == 1) { primary.gameObject.SetActive(false); if (reveal != null) reveal.SetActive(true); Finish(); }
                    break;
                case GagKind.Cardboard:
                    primary.localScale = new Vector3(scale.x, Mathf.Lerp(scale.y, .12f, t), scale.z);
                    if (Age > .7f) { secondary.gameObject.SetActive(true); Move(secondary, Vector3.Lerp(otherStart, secondaryTarget, Mathf.Clamp01((Age - .7f) / .12f))); }
                    if (Age > .95f) Finish();
                    break;
                case GagKind.FloorRefund:
                    Move(primary, Vector3.Lerp(from, target, t));
                    if (Age > .2f) { secondary.gameObject.SetActive(true); Move(secondary, Vector3.Lerp(otherStart, secondaryTarget, Mathf.Clamp01((Age - .2f) / .4f))); }
                    if (Age > .65f) Finish();
                    break;
                case GagKind.MissingFloor:
                    if (reveal != null && Age > .35f) reveal.SetActive(false);
                    if (Age > .5f) Finish();
                    break;
                case GagKind.ReverseDrop:
                    var overhead = new Vector3(start.x, 5.4f, 0);
                    Move(primary, Age < .45f ? Vector3.Lerp(start, overhead, Mathf.SmoothStep(0, 1, Age / .45f))
                        : Age < .85f ? overhead : Vector3.Lerp(overhead, destination, Mathf.Clamp01((Age - .85f) / .32f)));
                    if (Age > 1.17f) { if (damage != null) damage.SetActive(false); Finish(); }
                    break;
                case GagKind.Commuter:
                    float ride = Age < 6 ? Mathf.SmoothStep(0, 1, Age / 6) : 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(6.8f, 12.8f, Age));
                    Move(primary, Vector3.Lerp(start, destination, ride), true);
                    if (Age > 12.8f) { game.PlaySound(SoundCue.Checkpoint); Finish(); }
                    break;
                case GagKind.Coward:
                    Move(primary, Vector3.Lerp(from, target, t));
                    if (t == 1) { primary.gameObject.SetActive(false); Finish(); }
                    break;
                case GagKind.FourNope:
                    Move(primary, Vector3.Lerp(from, target, t));
                    if (Responses == 4) Move(secondary, Vector3.Lerp(otherStart, secondaryTarget, t));
                    if (t == 1) Finished = true;
                    break;
                case GagKind.BoxBaby:
                    Move(primary, Vector3.Lerp(from, target, t) + Vector3.up * (Mathf.Sin(t * Mathf.PI) * .7f));
                    if (t == 1) { primary.gameObject.SetActive(false); Finish(); }
                    break;
                case GagKind.Elevator:
                    Move(primary, Vector3.Lerp(start, destination, t), true);
                    if (Age > .25f) { secondary.gameObject.SetActive(true); Move(secondary, Vector3.Lerp(otherStart, secondaryTarget, Mathf.Clamp01((Age - .25f) / .32f))); }
                    if (t == 1) Finish();
                    break;
                case GagKind.LiteralDuck:
                    Move(primary, Vector3.Lerp(from, target, t * t));
                    if (t == 1) Finish();
                    break;
                case GagKind.FakeDeath:
                    if (Age > 1.4f) Finish();
                    break;
                case GagKind.FalseExit:
                    if (!applied && Age >= .45f)
                    {
                        applied = true;
                        game.player.ResetAt(destination);
                        game.worldCamera.transform.position = new Vector3(Mathf.Clamp(destination.x + 8, 16, game.FinishX - 9), 6.5f, -10);
                        game.PlaySound(SoundCue.Soul);
                    }
                    if (Age >= .9f) { primary.localScale = new Vector3(scale.x, scale.y * .12f, scale.z); Finish(); }
                    break;
                default:
                    if (Age > .5f) Finish();
                    break;
            }
        }
        void Move(Transform item, Vector3 point, bool carry = false)
        {
            if (item == null) return;
            if (carry && primaryCollider != null && game.player.Grounded)
            {
                var b = primaryCollider.bounds; var feet = game.player.Body.position + Vector2.down * .76f;
                if (Mathf.Abs(feet.y - b.max.y) < .25f && feet.x > b.min.x && feet.x < b.max.x)
                    game.player.Body.position += (Vector2)(point - item.position);
            }
            item.position = point;
        }
        void ShowSign() { if (sign != null) sign.visible = true; }
        void Finish()
        {
            Finished = true; ShowSign();
            if (primary != null && Mathf.Abs(primary.position.x - game.player.Body.position.x) < 18)
                game.Burst(primary.position, PixelArt.Gold, 5);
        }
        public void ResetAttempt()
        {
            Triggered = Finished = applied = false; Responses = 0; Age = 0;
            if (primary != null) { primary.position = start; primary.localScale = scale; primary.localRotation = rotation; primary.gameObject.SetActive(visible); }
            if (primaryCollider != null) primaryCollider.enabled = colliderEnabled;
            if (secondary != null) { secondary.position = otherStart; secondary.gameObject.SetActive(otherVisible); }
            if (reveal != null) reveal.SetActive(revealVisible);
            if (damage != null) damage.SetActive(damageVisible);
        }
        void OnDrawGizmosSelected() { Gizmos.color = PixelArt.Gold; Gizmos.DrawWireCube(zone.center, zone.size); }
    }
}
