using UnityEngine;

namespace OopsieClocksie
{
    public sealed class ClockChapter : MonoBehaviour
    {
        public const int Count = 5;
        [Range(1, Count)] public int number = 1;
        public float finishX = 144;
        public static string SceneName(int number)
        { number=Mathf.Clamp(number,1,Count);return number==1?"OopsieClocksie":"OopsieClocksie_"+number.ToString("00"); }
    }
}
