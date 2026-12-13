using UnityEngine;

namespace OopsieClocksie
{
    public sealed class SpikeTrap : MonoBehaviour
    {
        public bool surprise;
        float warning = -1;
        ClocksieGame game;
        SpriteRenderer art;
        Collider2D hitbox;
        void Awake() { game = FindFirstObjectByType<ClocksieGame>(); art = GetComponent<SpriteRenderer>(); hitbox = GetComponent<Collider2D>(); ResetActor(); }
        void Update()
        {
            if (!surprise || game.State != RunState.Running) return;
            if (warning < 0 && Mathf.Abs(game.player.transform.position.x - transform.position.x) < 3.5f)
            { warning = .6f; }
            if (warning > 0) { warning -= Time.deltaTime; art.color = PixelArt.Red; art.enabled = Mathf.FloorToInt(warning * 14) % 2 == 0; }
            else if (warning != -1) { art.color = Color.white; art.enabled = true; hitbox.enabled = true; }
        }
        void OnTriggerEnter2D(Collider2D other) { if (other.GetComponent<ClocklingController>() != null) game.Die(surprise ? "THE GRASS HAD OTHER PLANS." : "SHARP. VERY SHARP."); }
        public void ResetActor() { warning = -1; if (art != null) { art.enabled = !surprise; art.color = Color.white; } if (hitbox != null) hitbox.enabled = !surprise; }
    }
}
