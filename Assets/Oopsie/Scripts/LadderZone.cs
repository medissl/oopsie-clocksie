using UnityEngine;

namespace OopsieClocksie
{
    public sealed class LadderZone : MonoBehaviour
    {
        public Rect area;
        public GameObject rungs;
        public bool Contains(Vector2 point) => rungs != null && rungs.activeInHierarchy && area.Contains(point);
    }
}
