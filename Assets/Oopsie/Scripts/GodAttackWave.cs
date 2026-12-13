using UnityEngine;

namespace OopsieClocksie
{
    public sealed class GodAttackWave : MonoBehaviour
    {
        [System.Serializable]
        public sealed class Bolt
        {
            public Transform body;
            public Vector2 from, to;
            public float delay, travel = .8f, hold;
            public bool reverse;
            public BoxCollider2D landing;
            public GameObject danger;
            [System.NonSerialized] public bool landed;
            [System.NonSerialized] public SpriteRenderer art;
            [System.NonSerialized] public Vector2 releasePoint;
            [System.NonSerialized] public bool released;
        }
        public float triggerX;
        public Bolt[] bolts;
        public Transform retreatGate;
        [TextArea] public string solution;
        public bool Triggered { get; private set; }
        public float Age { get; private set; }
        public bool WindingUp
        {
            get
            {
                if (!Triggered) return false;
                foreach (var bolt in bolts) if (Age >= Mathf.Max(0, bolt.delay - .28f) && Age < bolt.delay + .24f) return true;
                return false;
            }
        }
        ClocksieGame game;
        Vector3 gateStart;
        void Awake()
        {
            game = FindFirstObjectByType<ClocksieGame>();
            if (retreatGate != null) gateStart = retreatGate.position;
            foreach (var bolt in bolts) bolt.art = bolt.body.GetComponentInChildren<SpriteRenderer>(true);
            ResetAttempt();
        }
        void FixedUpdate()
        {
            if (game.State != RunState.Running) return;
            if (!Triggered && game.player.Body.position.x >= triggerX)
            { Triggered = true; Age = 0; game.PlaySound(SoundCue.Warning); }
            if (!Triggered) return;
            Age += Time.fixedDeltaTime;
            if (retreatGate != null) retreatGate.position = gateStart + Vector3.up * (9 * Mathf.Clamp01(Age / .12f));
            foreach (var bolt in bolts)
            {
                float t = Age - bolt.delay;
                const float throwingTime = .24f;
                float life = throwingTime + bolt.travel + bolt.hold + (bolt.reverse ? bolt.travel : 0) + .12f;
                bool active = t >= 0 && (bolt.landing != null || t < life);
                bolt.body.gameObject.SetActive(active);
                if (!active) continue;
                if (!bolt.released) { bolt.released = true; bolt.releasePoint = (Vector2)game.god.position + Vector2.down * .5f; }
                if (t < throwingTime)
                {
                    float arc = t / throwingTime;
                    bolt.body.position = Vector2.Lerp(bolt.releasePoint, bolt.from, arc) + Vector2.up * (Mathf.Sin(arc * Mathf.PI) * 1.2f);
                    continue;
                }
                t -= throwingTime;
                bool settled = bolt.landing != null && t >= bolt.travel;
                if (bolt.landing != null)
                {
                    bolt.landing.enabled = settled; bolt.danger.SetActive(!settled);
                    if (settled && !bolt.landed) { bolt.landed = true; game.Burst(bolt.to, PixelArt.Gold, 6); game.PlaySound(SoundCue.Smash); }
                }
                float u = t < bolt.travel ? t / bolt.travel : t < bolt.travel + bolt.hold ? 1
                    : bolt.reverse ? 1 - (t - bolt.travel - bolt.hold) / bolt.travel : 1;
                bolt.body.position = Vector2.Lerp(bolt.from, bolt.to, Mathf.Clamp01(u));
                bool stopped = t >= bolt.travel && t < bolt.travel + bolt.hold;
                bolt.art.color = stopped ? PixelArt.Mint : bolt.reverse && t >= bolt.travel + bolt.hold ? PixelArt.Hex("c09ad9") : Color.white;
                bolt.body.rotation = Quaternion.Euler(0, 0, stopped || bolt.landing != null ? 0 : -t * 240);
            }
        }
        public void ResetAttempt()
        {
            Triggered = false; Age = 0;
            if (retreatGate != null) retreatGate.position = gateStart;
            foreach (var bolt in bolts) if (bolt.body != null)
            {
                bolt.landed = bolt.released = false; bolt.body.position = bolt.from; bolt.body.gameObject.SetActive(false);
                bolt.body.rotation = Quaternion.identity;
                if (bolt.art != null) bolt.art.color = Color.white;
                if (bolt.landing != null) { bolt.landing.enabled = false; bolt.danger.SetActive(false); }
            }
        }
    }
}

