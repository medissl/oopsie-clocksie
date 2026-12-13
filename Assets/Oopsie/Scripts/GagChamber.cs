using UnityEngine;

namespace OopsieClocksie
{
    public sealed class GagChamber : MonoBehaviour
    {
        public Rect area;
        public float floor = -20;
        public bool Contains(Vector2 p) => area.Contains(p);
    }
}
