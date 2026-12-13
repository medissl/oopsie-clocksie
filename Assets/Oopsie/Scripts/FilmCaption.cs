using UnityEngine;

namespace OopsieClocksie
{
    public static class FilmCaption
    {
        public static int Count(string text, float elapsed) => Mathf.Clamp(Mathf.FloorToInt(elapsed * 28), 0, text.Length);
        public static void Draw(PixelSurface s, string who, string text, int letters)
        {
            s.Rect(0, 286, 640, 74, OpeningArt.Night);
            s.Rect(24, 286, 592, 2, who == "DEATH" ? PixelArt.Red : PixelArt.Gold);
            s.Text(who, 30, 296, 1, who == "YOU" ? PixelArt.Mint : PixelArt.Gold);
            var rows = text.Substring(0, Mathf.Clamp(letters, 0, text.Length)).Split('\n');
            for (int i = 0; i < rows.Length; i++) s.Text(rows[i], 30, 311 + i * 20, 2, OpeningArt.Paper);
        }
    }
}
