using System;
using System.Collections.Generic;
using UnityEngine;

namespace OopsieClocksie
{
    // One small pixel framebuffer: the same pixel grid for typography, puppets and scenery.
    // Drawing is independent of the window size, so zooms never introduce filtered edges.
    public sealed class PixelSurface : IDisposable
    {
        public const int Width = 640, Height = 360;
        public Texture2D Texture { get; }
        readonly Color32[] pixels = new Color32[Width * Height];
        static readonly Dictionary<char, string[]> letters = MakeLetters();
        public RectInt Clip { get; set; } = new RectInt(0, 0, Width, Height);

        public PixelSurface()
        { Texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false) { name = "Opening pixel canvas", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; }
        static Dictionary<char, string[]> MakeLetters()
        {
            var result = new Dictionary<char, string[]>(); foreach (var glyph in PixelArt.Glyphs) result[glyph.Key] = glyph.Value.Split('/');
            result['o'] = "00000/00000/01110/10001/10001/10001/01110".Split('/');
            result['p'] = "00000/00000/11110/10001/10001/11110/10000/10000".Split('/');
            result['s'] = "00000/00000/01111/10000/01110/00001/11110".Split('/');
            result['i'] = "010/000/110/010/010/010/111".Split('/');
            result['e'] = "00000/00000/01110/10001/11111/10000/01111".Split('/');
            result['l'] = "110/010/010/010/010/010/111".Split('/');
            result['c'] = "00000/00000/01111/10000/10000/10000/01111".Split('/');
            result['k'] = "10000/10000/10010/10100/11000/10100/10010".Split('/');
            return result;
        }
        static bool Letter(char c, out string[] rows) => letters.TryGetValue(c, out rows) || letters.TryGetValue(char.ToUpperInvariant(c), out rows);
        public void Clear(Color32 color) { Array.Fill(pixels, color); Clip = new RectInt(0, 0, Width, Height); }
        public void Upload() { Texture.SetPixels32(pixels); Texture.Apply(false); }
        public void Dispose() { if (Texture != null) UnityEngine.Object.Destroy(Texture); }
        public void Dot(int x, int y, Color32 color)
        {
            if (x < Clip.xMin || x >= Clip.xMax || y < Clip.yMin || y >= Clip.yMax || x < 0 || x >= Width || y < 0 || y >= Height || color.a == 0) return;
            int index = (Height - 1 - y) * Width + x;
            if (color.a == 255) { pixels[index] = color; return; }
            var bg = pixels[index]; int a = color.a, inv = 255 - a;
            // Straight alpha, including the transparent gameplay overlay.
            int outAlpha = a + bg.a * inv / 255;
            if (outAlpha == 0) return;
            pixels[index] = new Color32((byte)((color.r * a + bg.r * bg.a * inv / 255) / outAlpha),
                (byte)((color.g * a + bg.g * bg.a * inv / 255) / outAlpha), (byte)((color.b * a + bg.b * bg.a * inv / 255) / outAlpha), (byte)outAlpha);
        }
        public void Rect(float x, float y, float w, float h, Color color)
        {
            int x0 = Mathf.Max(0, Mathf.Max(Clip.xMin, Mathf.RoundToInt(x))), x1 = Mathf.Min(Width, Mathf.Min(Clip.xMax, Mathf.RoundToInt(x + w)));
            int y0 = Mathf.Max(0, Mathf.Max(Clip.yMin, Mathf.RoundToInt(y))), y1 = Mathf.Min(Height, Mathf.Min(Clip.yMax, Mathf.RoundToInt(y + h)));
            Color32 c = color; if (c.a == 0 || x1 <= x0 || y1 <= y0) return;
            for (int yy = y0; yy < y1; yy++)
            {
                if (c.a == 255) Array.Fill(pixels, c, (Height - 1 - yy) * Width + x0, x1 - x0);
                else for (int xx = x0; xx < x1; xx++) Dot(xx, yy, c);
            }
        }
        public void Disc(float x, float y, float radius, Color color)
        {
            int r = Mathf.RoundToInt(radius), cx = Mathf.RoundToInt(x), cy = Mathf.RoundToInt(y);
            for (int yy = -r; yy <= r; yy++) { int half = Mathf.FloorToInt(Mathf.Sqrt(r * r - yy * yy)); Rect(cx - half, cy + yy, half * 2 + 1, 1, color); }
        }
        public void Line(Vector2 from, Vector2 to, Color color, int thickness = 1)
        {
            int steps = Mathf.CeilToInt(Mathf.Max(Mathf.Abs(to.x - from.x), Mathf.Abs(to.y - from.y)));
            for (int i = 0; i <= steps; i++) { var p = Vector2.Lerp(from, to, steps == 0 ? 0 : (float)i / steps); Rect(p.x - thickness / 2, p.y - thickness / 2, thickness, thickness, color); }
        }
        public void Polygon(Color color, params Vector2[] vertices)
        {
            float top = Height, bottom = 0; foreach (var p in vertices) { top = Mathf.Min(top, p.y); bottom = Mathf.Max(bottom, p.y); }
            for (int y = Mathf.Max(0, Mathf.Max(Clip.yMin, Mathf.FloorToInt(top))); y <= Mathf.Min(Height - 1, Mathf.Min(Clip.yMax - 1, Mathf.CeilToInt(bottom))); y++)
            {
                float min = Width, max = 0;
                for (int i = 0, j = vertices.Length - 1; i < vertices.Length; j = i++)
                {
                    var a = vertices[i]; var b = vertices[j];
                    if ((a.y <= y && b.y > y) || (b.y <= y && a.y > y))
                    { float x = a.x + (y - a.y) * (b.x - a.x) / (b.y - a.y); min = Mathf.Min(min, x); max = Mathf.Max(max, x); }
                }
                if (max >= min) Rect(Mathf.Ceil(min), y, Mathf.Floor(max) - Mathf.Ceil(min) + 1, 1, color);
            }
        }
        public static float TextWidth(string text, int scale = 1)
        {
            float width = 0; foreach (char value in text) width += (Letter(value, out var rows) ? rows[0].Length + 1 : 4) * scale;
            return Mathf.Max(0, width - scale);
        }
        public void Text(string text, float x, float y, int scale, Color color, bool center = false)
        {
            if (center) x -= TextWidth(text, scale) / 2;
            // Snap the origin once so one-pixel glyph strokes never round to zero width.
            x = Mathf.Round(x); y = Mathf.Round(y);
            foreach (char value in text)
            {
                if (!Letter(value, out var rows)) { x += 4 * scale; continue; }
                for (int yy = 0; yy < rows.Length; yy++) for (int xx = 0; xx < rows[yy].Length; xx++)
                    if (rows[yy][xx] == '1') Rect(x + xx * scale, y + yy * scale, scale, scale, color);
                x += (rows[0].Length + 1) * scale;
            }
        }
        public void Image(PixelImage image, Vector2 center, Vector2 size, float angle = 0, float opacity = 1)
        {
            float radians = angle * Mathf.Deg2Rad, cos = Mathf.Cos(radians), sin = Mathf.Sin(radians);
            float bx = (Mathf.Abs(size.x * cos) + Mathf.Abs(size.y * sin)) / 2, by = (Mathf.Abs(size.x * sin) + Mathf.Abs(size.y * cos)) / 2;
            int left = Mathf.Max(0, Mathf.Max(Clip.xMin, Mathf.FloorToInt(center.x - bx))), right = Mathf.Min(Width, Mathf.Min(Clip.xMax, Mathf.CeilToInt(center.x + bx)));
            int top = Mathf.Max(0, Mathf.Max(Clip.yMin, Mathf.FloorToInt(center.y - by))), bottom = Mathf.Min(Height, Mathf.Min(Clip.yMax - 1, Mathf.CeilToInt(center.y + by)));
            for (int y = top; y < bottom; y++) for (int x = left; x < right; x++)
            {
                float dx = x - center.x, dy = y - center.y;
                float u = (dx * cos + dy * sin) / size.x + .5f, v = (-dx * sin + dy * cos) / size.y + .5f;
                if (u < 0 || u >= 1 || v < 0 || v >= 1) continue;
                var c = image.pixels[(image.height - 1 - (int)(v * image.height)) * image.width + (int)(u * image.width)];
                if (opacity < 1) c.a = (byte)(c.a * opacity); Dot(x, y, c);
            }
        }
    }

    public sealed class PixelImage
    {
        public readonly int width, height;
        public readonly Color32[] pixels;
        public PixelImage(Texture2D texture) { width = texture.width; height = texture.height; pixels = texture.GetPixels32(); }
        PixelImage(int width, int height, Color32[] pixels) { this.width = width; this.height = height; this.pixels = pixels; }
        public PixelImage Slice(RectInt region)
        {
            var part = new Color32[region.width * region.height];
            for (int y = 0; y < region.height; y++) Array.Copy(pixels, (region.y + y) * width + region.x, part, y * region.width, region.width);
            return new PixelImage(region.width, region.height, part);
        }
    }

    public readonly struct PixelCamera
    {
        public readonly PixelSurface screen;
        readonly Vector2 center, offset;
        public readonly float zoom;
        public PixelCamera(PixelSurface screen, Vector2 center, float zoom, Rect viewport)
        { this.screen = screen; this.center = center; this.zoom = zoom; offset = viewport.center; screen.Clip = new RectInt((int)viewport.x, (int)viewport.y, (int)viewport.width, (int)viewport.height); }
        public Vector2 Point(Vector2 p) => offset + (p - center) * zoom;
        public void Rect(float x, float y, float w, float h, Color c) { var p = Point(new Vector2(x, y)); screen.Rect(p.x, p.y, w * zoom, h * zoom, c); }
        public void Disc(float x, float y, float r, Color c) { var p = Point(new Vector2(x, y)); screen.Disc(p.x, p.y, r * zoom, c); }
        public void Line(Vector2 from, Vector2 to, Color c, int width = 1) => screen.Line(Point(from), Point(to), c, Mathf.Max(1, Mathf.RoundToInt(width * zoom)));
        public void Image(PixelImage image, Vector2 p, Vector2 size, float angle = 0, float opacity = 1) => screen.Image(image, Point(p), size * zoom, angle, opacity);
        public void Polygon(Color c, params Vector2[] points) { var transformed = new Vector2[points.Length]; for (int i = 0; i < points.Length; i++) transformed[i] = Point(points[i]); screen.Polygon(c, transformed); }
    }
}
