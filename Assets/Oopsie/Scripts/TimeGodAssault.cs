using UnityEngine;

namespace OopsieClocksie
{
    // A visible opponent during chapter five only. Attack schedules live in native GodAttackWave objects.
    public sealed class TimeGodAssault : MonoBehaviour
    {
        public Transform body;
        ClocksieGame game;
        GodAttackWave[] waves;
        SpriteRenderer art;
        void Awake() { game = FindFirstObjectByType<ClocksieGame>(); waves = FindObjectsByType<GodAttackWave>(FindObjectsSortMode.None); art = body.GetComponent<SpriteRenderer>(); }
        void LateUpdate()
        {
            bool active = game.State == RunState.Running || game.State == RunState.Paused || game.State == RunState.Dead || game.State == RunState.EndingTransition;
            body.gameObject.SetActive(active);
            if (!active) return;
            float t = game.AttemptTime;
            bool throwing = false; foreach (var wave in waves) if (wave.WindingUp) throwing = true;
            body.position = new Vector3(Mathf.Clamp(game.player.Body.position.x + 7, 12, game.FinishX), 10.6f + Mathf.Sin(t * 2) * .35f + (throwing ? .2f : 0), 0);
            body.localScale = new Vector3(1.6f, throwing ? 1.75f : 1.6f, 1);
            body.localRotation = Quaternion.Euler(0, 0, throwing ? -9 : Mathf.Sin(t * 1.3f) * 3);
            art.sortingOrder = -1; art.color = throwing ? Color.Lerp(Color.white, PixelArt.Red, .4f) : Color.white;
        }
    }
}
