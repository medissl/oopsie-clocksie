using UnityEngine;

namespace OopsieClocksie
{
    public sealed class WorldSign : MonoBehaviour
    {
        [TextArea] public string message;
        public bool visible = true, smug;
        public float width = 210;
        string original;
        bool wasVisible;
        void Awake() { original = message; wasVisible = visible; }
        public void ResetSign() { message = original; visible = wasVisible; }
    }
}
