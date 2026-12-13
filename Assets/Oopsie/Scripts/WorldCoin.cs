using UnityEngine;

namespace OopsieClocksie
{
    public sealed class WorldCoin : MonoBehaviour
    {
        public bool Collected { get; private set; }
        ClocksieGame game;
        SpriteRenderer art;
        Collider2D hitbox;
        Vector3 start;
        void Awake() { game = FindFirstObjectByType<ClocksieGame>(); art = GetComponent<SpriteRenderer>(); hitbox = GetComponent<Collider2D>(); start = transform.localPosition; }
        void Update()
        {
            if (!Collected && game.State == RunState.Running) transform.localPosition = start + Vector3.up * (Mathf.Sin(game.AttemptTime * 4 + start.x) * .08f);
        }
        void OnTriggerEnter2D(Collider2D other)
        {
            if (Collected || game.State != RunState.Running || other.GetComponent<ClocklingController>() == null) return;
            Collected = true; art.enabled = false; hitbox.enabled = false;
            game.GiveBlockReward(BlockReward.Coin, transform.position);
        }
        public void ResetCoin() { Collected = false; art.enabled = true; hitbox.enabled = true; transform.localPosition = start; }
    }
}
