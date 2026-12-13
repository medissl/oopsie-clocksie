using UnityEngine;

namespace OopsieClocksie
{
    public sealed class ClockworkEnemy : MonoBehaviour
    {
        public float left, right, speed = 1.7f;
        public bool scripted;
        Vector3 initial;
        ClocksieGame game;
        SpriteRenderer art;
        bool defeated;
        void Awake() { initial = transform.position; game = FindFirstObjectByType<ClocksieGame>(); art = GetComponent<SpriteRenderer>(); }
        void Update()
        {
            if (game.State != RunState.Running || defeated || scripted) return;
            float x = left + Mathf.PingPong(game.AttemptTime * speed, right - left);
            art.flipX = x < transform.position.x; transform.position = new Vector3(x, initial.y + Mathf.Sin(game.AttemptTime * 9) * .035f, 0);
        }
        void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponent<ClocklingController>(); if (player == null || defeated) return;
            if (player.Body.linearVelocity.y < -1 && player.transform.position.y > transform.position.y + .65f)
            { defeated = true; art.enabled = false; GetComponent<Collider2D>().enabled = false; player.Body.linearVelocity = new Vector2(player.Body.linearVelocity.x, 8); game.Burst(transform.position, PixelArt.Red, 12); game.PlaySound(SoundCue.Smash); }
            else game.Die("EVEN THE ALARM CLOCKS HOLD A GRUDGE.", true);
        }
        public void ResetActor() { defeated = false; transform.position = initial; art.enabled = true; GetComponent<Collider2D>().enabled = true; }
    }
}
