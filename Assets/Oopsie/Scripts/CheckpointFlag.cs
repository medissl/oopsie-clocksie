using UnityEngine;

namespace OopsieClocksie
{
    public sealed class CheckpointFlag : MonoBehaviour
    {
        public int number;
        public Vector2 spawn;
        void OnTriggerEnter2D(Collider2D other)
        { if (other.GetComponent<ClocklingController>() != null) FindFirstObjectByType<ClocksieGame>().Checkpoint(this); }
    }
}
