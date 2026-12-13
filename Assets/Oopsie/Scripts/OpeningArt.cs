using UnityEngine;

namespace OopsieClocksie
{
    // Original pixel sets and a jointed actor. Camera movement and pose curves live in OpeningSequence.
    public sealed class OpeningArt
    {
        public static readonly Color Night = PixelArt.Ink, Deep = PixelArt.Hex("474567"), Paper = PixelArt.Cream,
            Rust = PixelArt.Red, Warm = PixelArt.Gold, Dust = PixelArt.Hex("a4b8c6");
        public readonly PixelImage clock, broken, god;
        readonly PixelImage face;
        readonly PixelImage clockLeft, clockRight;

        public OpeningArt()
        {
            clock = Bake("clock"); broken = Bake("broken"); god = Bake("god");
            clockLeft = clock.Slice(new RectInt(0, 0, 11, 24)); clockRight = clock.Slice(new RectInt(13, 0, 11, 24));
            var source = PixelArt.Make("god");
            var portrait = new Texture2D(80, 76, TextureFormat.RGBA32, false);
            portrait.SetPixels(source.GetPixels(8, 28, 80, 76)); portrait.Apply();
            face = new PixelImage(portrait); Object.Destroy(source); Object.Destroy(portrait);
        }
        static PixelImage Bake(string name) { var t = PixelArt.Make(name); var image = new PixelImage(t); Object.Destroy(t); return image; }
        public static Color Alpha(Color color, float alpha) { color.a = alpha; return color; }
        static Vector2 V(float x, float y) => new Vector2(x, y);

        public void Ceiling(PixelSurface screen, Rect viewport, float time, bool reduced)
        {
            float w = viewport.width, h = viewport.height;
            var p = new PixelCamera(screen, V(w / 2, h / 2), 1, viewport);
            var a = V(-w * .18f, -h * .35f); var b = V(w * 1.25f, -h * .25f);
            var c = V(w * .94f, h * .91f); var d = V(-w * .08f, h * 1.17f);
            // Looking UP from the pillow: four walls recede to a plaster ceiling, not a front-facing wall.
            p.Rect(0, 0, w, h, Night);
            p.Polygon(PixelArt.Hex("b78a78"), V(0, 0), a, d, V(0, h));
            p.Polygon(PixelArt.Hex("a28ba1"), b, V(w, 0), V(w, h), c);
            p.Polygon(PixelArt.Hex("b98e84"), d, c, V(w, h), V(0, h));
            p.Polygon(PixelArt.Hex("eed4a4"), a, b, c, d);
            p.Line(a, b, Paper, 3); p.Line(b, c, Paper, 3);
            p.Line(c, d, Warm, 4); p.Line(d, a, Paper, 3);
            p.Line(d + V(0, 7), c + V(0, 7), Deep, 3);
            // An oblique slice of the window and its projected sunlight establish the room's orientation.
            p.Polygon(PixelArt.Hex("8bd4ec"), V(w - 10, h*.69f), V(w, h*.61f), V(w, h), V(w - 6, h*.94f));
            p.Line(V(w - 9, h*.72f), V(w - 5, h*.96f), Deep, 3);
            p.Polygon(Alpha(Warm, .34f), V(w, h*.68f), V(w, h*.84f), V(w*.16f,h*.57f),V(w*.21f,h*.43f));
            p.Polygon(Alpha(Paper, .28f), V(w, h*.7f), V(w,h*.74f), V(w*.22f,h*.48f),V(w*.23f,h*.45f));
            p.Line(V(w * .78f, 42), V(w * .75f, 56), Alpha(Night, .4f));
            p.Line(V(w * .75f, 56), V(w * .765f, 67), Alpha(Night, .4f));
            // Supine view: the shade is seen almost straight through its open underside.
            // The mount sits behind it; a long vertical cord would turn this into a side view.
            float lx = w * .52f, ly = h * .43f;
            Ellipse(p,lx-5,ly-10,20,18,PixelArt.Hex("d3b186"));
            Ellipse(p,lx,ly,44,38,Night);Ellipse(p,lx,ly-1,41,35,Warm);
            Ellipse(p,lx,ly,35,30,PixelArt.Hex("b97d50"));Ellipse(p,lx,ly+1,31,27,Paper);
            for(int i=0;i<6;i++){float angle=i*Mathf.PI/3; p.Line(V(lx+Mathf.Cos(angle)*12,ly+Mathf.Sin(angle)*10),V(lx+Mathf.Cos(angle)*32,ly+Mathf.Sin(angle)*27),Warm,2);}
            Ellipse(p,lx,ly+1,12,11,Warm);Ellipse(p,lx,ly+2,8,8,Paper);p.Rect(lx-3,ly-2,3,4,Color.white);
            for (int i = 0; i < 17; i++)
            {
                float x = w * .2f + (i * 47 % Mathf.Max(1, (int)(w * .7f))), y = 185 + (i * 17 + time * (1 + i % 3)) % 65;
                p.Rect(x, y, i % 4 == 0 ? 2 : 1, 1, Alpha(Paper, .15f + i % 3 * .08f));
            }
            p.Rect(0, 0, w, h, Alpha(Night, .035f));
            screen.Clip = new RectInt(0, 0, 640, 360);
        }
        static void Ellipse(PixelCamera p, float x, float y, int rx, int ry, Color color)
        { for (int yy = -ry; yy <= ry; yy++) { float half = rx * Mathf.Sqrt(Mathf.Max(0, 1 - (float)(yy * yy) / (ry * ry))); p.Rect(x - half, y + yy, half * 2 + 1, 1, color); } }
        static void Lamp(PixelCamera p, float x, float y, float sway)
        {
            p.Line(V(x, -80), V(x + sway, y), Night, 3); x += sway;
            p.Rect(x - 6, y - 3, 12, 5, Warm); p.Rect(x - 3, y + 2, 6, 13, Paper);
            p.Polygon(Night, V(x - 13, y + 12), V(x + 13, y + 12), V(x + 30, y + 39), V(x - 30, y + 39));
            p.Polygon(PixelArt.Hex("af8359"), V(x - 10, y + 14), V(x + 10, y + 14), V(x + 25, y + 35), V(x - 25, y + 35));
            p.Rect(x - 24, y + 34, 49, 4, Warm); p.Rect(x - 20, y + 38, 40, 2, Paper);
        }
        public void AngryGod(PixelSurface screen, Rect view, float time, bool reduced)
        {
            screen.Clip = new RectInt((int)view.x, (int)view.y, (int)view.width, (int)view.height);
            screen.Rect(view.x, view.y, view.width, view.height, Deep);
            float cx = view.center.x, cy = view.center.y + 3;
            for (int r = 180; r > 120; r -= 12) screen.Disc(cx, cy, r, r % 24 == 0 ? PixelArt.Hex("486482") : Deep);
            float bob = reduced ? 0 : Mathf.Round(Mathf.Sin(time * 1.2f) * 2);
            screen.Image(face, V(cx, cy + bob), V(340, 323), reduced ? 0 : Mathf.Sin(time * .7f) * 1.5f);
            // The eye line, rather than a text label, tells you what he thinks of you.
            screen.Line(V(cx - 72, cy - 16 + bob), V(cx - 23, cy + 2 + bob), Night, 7);
            screen.Line(V(cx + 25, cy + 2 + bob), V(cx + 73, cy - 16 + bob), Night, 7);
            screen.Rect(cx - 15, cy + 72 + bob, 31, 4, Rust);
            screen.Rect(view.x, view.y, view.width, 12, Alpha(Night, .4f));
            screen.Rect(view.x, view.yMax - 18, view.width, 18, Alpha(Night, .4f));
            screen.Clip = new RectInt(0, 0, 640, 360);
        }

        public void Room(PixelSurface screen, Vector2 center, float zoom, float time, bool reduced)
        {
            var p = new PixelCamera(screen, center, zoom, new Rect(0, 0, 640, 360));
            float dread = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(14.3f, 16.2f, time));
            Color wall = Color.Lerp(PixelArt.Hex("dfb98d"), PixelArt.Hex("9391b5"), dread);
            p.Rect(-500, -500, 1640, 1360, wall);
            p.Rect(-500, -500, 1640, 550, PixelArt.Hex("7e7391")); p.Rect(0, 48, 640, 4, Warm); p.Rect(0, 52, 640, 3, Night);
            for (int x = 10; x < 640; x += 24) for (int y = 67; y < 280; y += 22)
            { p.Rect(x, y, 2, 3, Alpha(Paper, .1f)); p.Rect(x - 2, y + 3, 6, 1, Alpha(Paper, .1f)); }
            p.Rect(0, 280, 640, 80, PixelArt.Hex("926d54")); p.Rect(0, 278, 640, 6, Night); p.Rect(0, 278, 640, 2, Warm);
            for (int y = 294; y < 380; y += 19) p.Line(V(-80, y), V(730, y), PixelArt.Hex("674f44"), 2);
            for (int x = -200; x < 900; x += 58) p.Line(V(320 + (x - 320) * .5f, 282), V(x, 390), PixelArt.Hex("674f44"));
            p.Polygon(Alpha(Warm, .22f * (1 - dread)), V(464, 98), V(583, 167), V(423, 334), V(180, 334));
            p.Polygon(Alpha(Paper, .14f * (1 - dread)), V(550, 113), V(580, 142), V(313, 334), V(265, 334));
            p.Rect(73, 311, 345, 29, Night); p.Rect(78, 313, 335, 23, PixelArt.Hex("5e7e74"));
            for (int i = 0; i < 14; i++) p.Rect(83 + i * 23, 315, 11, 2, Dust);
            Lamp(p, 318, 44, reduced ? 0 : Mathf.Sin(time * .9f) * (time > 14 ? 4 : 1));
            Shelf(p); Window(p, time, reduced);
            // Bed, mattress and the comically ordinary mess around it.
            p.Rect(90, 222, 12, 95, Night); p.Rect(92, 224, 7, 87, PixelArt.Hex("ae805b"));
            p.Rect(95, 259, 244, 46, Night); p.Rect(102, 266, 230, 32, PixelArt.Hex("ae805b"));
            p.Rect(106, 273, 211, 3, Warm); p.Rect(107, 300, 12, 22, Night); p.Rect(315, 300, 12, 22, Night);
            p.Rect(98, 229, 241, 38, Night); p.Rect(101, 231, 235, 31, Paper); p.Rect(104, 251, 229, 9, PixelArt.Hex("c4b994"));
            p.Rect(137, 222, 62, 28, Night); p.Rect(140, 224, 56, 24, Paper);
            p.Line(V(143, 244), V(193, 245), PixelArt.Hex("c4b994"));
            Nightstand(p);
            if (time < 7.42f)
            {
                Sleeping(p, time);
                Blanket(p, time);
                p.Line(V(211, 241), V(202, 246), Night, 8); p.Line(V(211, 241), V(202, 246), PixelArt.Teal, 5);
                p.Rect(195, 243, 12, 5, Paper);
            }
            else
            {
                Blanket(p, time);
                float sit = EaseOut(Mathf.InverseLerp(7.42f, 7.96f, time));
                var hip = Vector2.Lerp(V(226, 235), V(276, 249), sit);
                float step = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(8.1f, 8.7f, time));
                hip = Vector2.Lerp(hip, V(315, 264), step); hip.y -= Mathf.Sin(step * Mathf.PI) * 6;
                float angle = Mathf.Lerp(-90, 0, sit);
                if (time >= 9.3f && time < 10.15f) angle = Mathf.Lerp(0, -19, EaseOut(Mathf.InverseLerp(9.3f, 10.05f, time)));
                if (time >= 10.15f && time < 10.56f) angle = Mathf.Lerp(-19, 24, EaseOut(Mathf.InverseLerp(10.15f, 10.42f, time)));
                if (time >= 10.56f) angle = Mathf.Lerp(24, 0, EaseOut(Mathf.InverseLerp(10.56f, 11.2f, time)));
                float weight = time < 10.56f ? EaseIn(Mathf.InverseLerp(10.15f, 10.42f, time)) : 1 - EaseOut(Mathf.InverseLerp(10.56f, 11.3f, time));
                hip += V(30, 28) * weight;
                Puppet(p, hip, angle, Mathf.InverseLerp(8.1f, 9, time), time, time >= OpeningSequence.ShockAt);
            }
            if (time < 8.9f)
            {
                var pos = V(373 + (reduced ? 0 : Mathf.Sin(time * 46) * 1.3f), 210);
                p.Image(clock, pos, V(31, 31), reduced ? 0 : Mathf.Sin(time * 41) * 6);
                if (!reduced && Mathf.FloorToInt(time * 7) % 2 == 0) { p.Line(V(349, 194), V(345, 187), Warm, 2); p.Line(V(395, 195), V(401, 187), Warm, 2); }
            }
            else if (time < 10.42f)
            {
                var pos = ClockPosition(time);
                if (time > 10.15f && !reduced) for (int i = 1; i < 4; i++) p.Image(clock, ClockPosition(time - i * .025f), V(31, 31), (time - 9) * 110, .13f);
                p.Image(clock, pos, V(31, 31), (time - 9) * 110);
            }
            else BrokenClock(p, time - 10.42f);
            screen.Clip = new RectInt(0, 0, 640, 360);
        }
        static void Sleeping(PixelCamera p, float time)
        {
            float breath = Mathf.Sin(time * 1.5f) * .6f;
            p.Polygon(Night, V(188, 231), V(215, 225 + breath), V(257, 231), V(277, 248), V(192, 253));
            p.Polygon(PixelArt.Teal, V(192, 233), V(215, 228 + breath), V(256, 234), V(269, 247), V(193, 249));
            p.Rect(184, 236, 20, 10, Paper);
            // A supported side profile: cheek on the pillow, neck tucked, body hidden by the duvet.
            p.Polygon(Night, V(155, 218), V(180, 213), V(191, 225), V(193, 240), V(184, 249), V(159, 250), V(149, 242), V(148, 230));
            p.Polygon(Paper, V(157, 220), V(179, 216), V(188, 226), V(189, 239), V(181, 246), V(160, 247), V(152, 239), V(151, 230));
            p.Polygon(PixelArt.Teal, V(148, 236), V(146, 221), V(157, 210), V(179, 207), V(184, 218), V(160, 223), V(157, 236));
            p.Polygon(PixelArt.Teal, V(148, 221), V(131, 217), V(137, 225), V(155, 227)); p.Disc(131, 222, 4, Paper);
            p.Line(V(154, 217), V(174, 213), PixelArt.Mint, 2); p.Disc(153, 237, 4, Paper);
            p.Rect(188, 232, 6, 5, Paper); p.Line(V(175, 243), V(184, 242), Night, 1);
            if (time < 5.5f) p.Line(V(174, 231), V(184, 230), Night, 2);
            else
            { p.Rect(174, 228, 10, 5, Color.white); p.Rect(181, 229, 3, 4, Night); p.Line(V(173, 224), V(185, 228), Night, 2); }
        }
        static void Shelf(PixelCamera p)
        {
            p.Rect(31, 123, 105, 6, Night); p.Rect(36, 130, 5, 12, Night); p.Rect(124, 130, 5, 12, Night);
            p.Rect(43, 97, 12, 26, Rust); p.Rect(57, 102, 9, 21, Paper); p.Rect(69, 95, 14, 28, PixelArt.Teal);
            p.Rect(94, 107, 24, 16, Night); p.Rect(97, 110, 18, 10, Warm);
            p.Rect(34, 177, 43, 55, Night); p.Rect(37, 180, 37, 49, Paper); p.Rect(43, 187, 25, 9, Rust);
            for (int x = 44; x < 68; x += 7) for (int y = 202; y < 221; y += 7) p.Rect(x, y, 3, 3, Dust);
            // Slippers, a mug, and a book sell a lived-in room without labels.
            p.Rect(123, 319, 23, 8, Night); p.Rect(125, 317, 18, 7, Rust); p.Rect(152, 323, 22, 7, Night); p.Rect(155, 320, 17, 7, Rust);
        }
        void Window(PixelCamera p, float time, bool reduced)
        {
            p.Rect(452, 60, 143, 166, Night); p.Rect(458, 66, 131, 154, Warm); p.Rect(464, 72, 119, 140, PixelArt.Hex("86b5db"));
            p.Rect(464, 170, 119, 42, PixelArt.Mint); p.Disc(552, 106, 14, Paper);
            p.Rect(470, 134, 47, 8, Paper); p.Rect(480, 128, 19, 8, Paper);
            if (time >= 15.4f && time < OpeningSequence.ShockAt)
            {
                float enter = EaseOut(Mathf.InverseLerp(15.4f, 17, time));
                float exit = EaseIn(Mathf.InverseLerp(OpeningSequence.ThreatEnds, OpeningSequence.ShockAt, time));
                var oldClip = p.screen.Clip;
                var top = p.Point(V(464, 72)); var bottom = p.Point(V(583, 212));
                p.screen.Clip = Intersect(oldClip, new RectInt(Mathf.RoundToInt(top.x), Mathf.RoundToInt(top.y), Mathf.RoundToInt(bottom.x - top.x), Mathf.RoundToInt(bottom.y - top.y)));
                var pos = V(523, Mathf.Lerp(282, 139, enter) - exit * 240 + (reduced ? 0 : Mathf.Sin(time * 3) * 1.5f));
                p.Disc(pos.x, pos.y - 12, 76, Alpha(Paper, .2f)); p.Image(god, pos, V(126, 137));
                p.screen.Clip = oldClip;
            }
            p.Rect(520, 69, 5, 147, Night); p.Rect(523, 69, 2, 147, Warm);
            p.Rect(460, 174, 126, 4, Night); p.Rect(447, 218, 153, 7, Night); p.Rect(450, 218, 147, 3, Paper);
            float gust = reduced ? 0 : .35f + 4 * Mathf.Exp(-(time - 16) * (time - 16) / 5);
            // Fixed rail and tieback; the free hem follows one passing gust, then settles.
            for (int y = 0; y < 164; y += 4)
            {
                float u = y / 164f, shift = Mathf.Sin(time * 1.8f - u * 1.6f) * gust * u * u;
                float gather = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.2f, .7f, u));
                float leftInner = 480 - gather * 20 + shift, rightInner = 570 + gather * 21 + shift;
                p.Rect(445, 55 + y, leftInner - 445, 4, Deep); p.Rect(rightInner, 55 + y, 604 - rightInner, 4, Deep);
                p.Rect(451 + shift * .3f, 55 + y, 2, 4, PixelArt.Hex("405461"));
                p.Rect(460 + shift * .5f - gather * 4, 55 + y, 2, 4, PixelArt.Hex("344b58"));
                p.Rect(596 + shift * .3f, 55 + y, 2, 4, PixelArt.Hex("405461"));
                p.Rect(586 + shift * .5f + gather * 4, 55 + y, 2, 4, PixelArt.Hex("344b58"));
            }
            p.Rect(445, 160, 17, 3, Warm); p.Rect(591, 160, 13, 3, Warm);
            p.Rect(438, 52, 174, 5, Night); p.Rect(444, 52, 163, 2, Warm);
        }
        static RectInt Intersect(RectInt a, RectInt b)
        { int x = Mathf.Max(a.xMin, b.xMin), y = Mathf.Max(a.yMin, b.yMin); return new RectInt(x, y, Mathf.Max(0, Mathf.Min(a.xMax, b.xMax) - x), Mathf.Max(0, Mathf.Min(a.yMax, b.yMax) - y)); }
        static void Blanket(PixelCamera p, float time)
        {
            float breath = time < 7.42f ? Mathf.Sin(time * 1.5f) * .7f : 0;
            p.Polygon(Night, V(194, 231), V(212, 225 + breath), V(247, 227), V(279, 233), V(317, 235), V(332, 245), V(338, 272), V(194, 266));
            p.Polygon(PixelArt.Teal, V(197, 233), V(212, 228 + breath), V(246, 230), V(278, 236), V(315, 238), V(329, 247), V(334, 268), V(197, 263));
            p.Line(V(205, 232), V(243, 234), PixelArt.Mint, 3); p.Line(V(243, 234), V(326, 245), PixelArt.Mint, 3);
            for (int x = 215; x < 330; x += 21) p.Line(V(x, 240), V(x + 2, 264), Alpha(Paper, .15f), 1);
            if (time > 7.25f && time < 8.1f)
            {
                float t = Mathf.InverseLerp(7.25f, 8.1f, time), lift = Mathf.Sin(t * Mathf.PI) * 28;
                p.Polygon(PixelArt.Mint, V(240, 233), V(287, 225 - lift), V(320, 242), V(268, 244));
            }
        }
        static void Nightstand(PixelCamera p)
        {
            p.Rect(346, 226, 58, 65, Night); p.Rect(350, 231, 50, 55, PixelArt.Hex("ae805b")); p.Rect(342, 222, 66, 9, Night); p.Rect(344, 222, 62, 4, Warm);
            p.Rect(355, 241, 40, 19, Night); p.Rect(357, 243, 36, 14, PixelArt.Hex("99694d")); p.Rect(370, 248, 9, 3, Warm);
            p.Rect(352, 284, 7, 28, Night); p.Rect(389, 284, 7, 28, Night);
            p.Rect(397, 211, 10, 11, Paper); p.Rect(407, 213, 4, 6, Paper); p.Rect(408, 214, 2, 3, Night);
        }
        public static Vector2 ClockPosition(float time)
        {
            if (time < 9.3f) return Vector2.Lerp(V(373, 210), V(352, 187), EaseOut(Mathf.InverseLerp(8.9f, 9.3f, time)));
            if (time < 10.15f) return Vector2.Lerp(V(352, 187), V(339, 183), Mathf.SmoothStep(0, 1, Mathf.InverseLerp(9.3f, 10.15f, time)));
            float t = EaseIn(Mathf.InverseLerp(10.15f, 10.42f, time));
            return (1 - t) * (1 - t) * V(339, 183) + 2 * (1 - t) * t * V(400, 195) + t * t * V(389, 313);
        }
        static Vector2 Rotate(Vector2 p, float degrees)
        { float a = degrees * Mathf.Deg2Rad; return V(p.x * Mathf.Cos(a) - p.y * Mathf.Sin(a), p.x * Mathf.Sin(a) + p.y * Mathf.Cos(a)); }
        static void Limb(PixelCamera p, Vector2 from, Vector2 hand, float bend = 1)
        {
            const float upper = 26, lower = 25;
            Vector2 delta = hand - from; float distance = Mathf.Clamp(delta.magnitude, 5, upper + lower - 1);
            Vector2 direction = delta.sqrMagnitude > .01f ? delta.normalized : Vector2.down;
            hand = from + direction * distance;
            float along = (upper * upper - lower * lower + distance * distance) / (2 * distance);
            float height = Mathf.Sqrt(Mathf.Max(0, upper * upper - along * along));
            Vector2 elbow = from + direction * along + V(-direction.y, direction.x) * (height * bend);
            p.Line(from, elbow, Night, 11); p.Line(elbow, hand, Night, 9); p.Disc(elbow.x, elbow.y, 5, Night);
            p.Line(from, elbow, PixelArt.Teal, 7); p.Line(elbow, hand, PixelArt.Teal, 5); p.Disc(elbow.x, elbow.y, 3, PixelArt.Teal); p.Disc(hand.x, hand.y, 4, Paper);
        }
        static void Puppet(PixelCamera p, Vector2 hip, float angle, float reach, float time, bool shocked)
        {
            var chest = hip + Rotate(V(0, -24), angle); var head = hip + Rotate(V(0, -49), angle);
            var shoulder = chest + V(12, -5);
            Vector2 hand = hip + V(20, 13);
            if (reach > 0) hand = Vector2.Lerp(hand, time < 8.9f ? V(373, 210) : ClockPosition(Mathf.Min(time, 10.42f)), reach);
            if (time >= 8.9f && time < 10.42f) hand -= (hand - shoulder).normalized * 10;
            if (time >= 10.56f) hand = Vector2.Lerp(V(389, 300), hip + V(21, 11), EaseOut(Mathf.InverseLerp(10.56f, 11.6f, time)));
            // Limbs are drawn separately, so the grab, anticipation and follow-through have real poses.
            var leftFoot = hip + Rotate(V(-12, 43), angle); var rightFoot = hip + Rotate(V(13, 43), angle);
            float drop = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(7.8f, 8.5f, time));
            float stride = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(8.1f, 8.7f, time));
            leftFoot = Vector2.Lerp(leftFoot, Vector2.Lerp(V(274, 304), V(301, 307), stride), drop);
            rightFoot = Vector2.Lerp(rightFoot, Vector2.Lerp(V(296, 304), V(328, 307), stride) - V(0, Mathf.Sin(stride * Mathf.PI) * 12), drop);
            float brace = time < 10.56f ? EaseIn(Mathf.InverseLerp(10.15f, 10.42f, time)) : 1-EaseOut(Mathf.InverseLerp(10.56f,11.3f,time));
            rightFoot.x += brace * 14;
            var leftKnee = Vector2.Lerp(hip, leftFoot, .55f) + V(-7, -2); var rightKnee = Vector2.Lerp(hip, rightFoot, .55f) + V(7, -2);
            p.Line(hip, leftKnee, Night, 11); p.Line(leftKnee, leftFoot, Night, 10); p.Line(hip, rightKnee, Night, 11); p.Line(rightKnee, rightFoot, Night, 10);
            p.Line(hip, leftKnee, Deep, 7); p.Line(leftKnee, leftFoot, Deep, 6); p.Line(hip, rightKnee, Dust, 7); p.Line(rightKnee, rightFoot, Dust, 6);
            p.Rect(leftFoot.x - 8, leftFoot.y, 17, 5, Paper); p.Rect(rightFoot.x - 6, rightFoot.y, 17, 5, Paper);
            p.Line(hip, chest, Night, 34); p.Line(hip - V(0, 1), chest, PixelArt.Teal, 28);
            p.Line(chest + V(-8, 0), hip + V(-8, -2), PixelArt.Mint, 2);
            var backShoulder = chest + V(-14, -3); var backHand = time < 8.1f ? V(241, 250) : hip + V(-19, 13);
            Limb(p, backShoulder, backHand);
            Head(p, head, time, shocked);
            Limb(p, shoulder, hand);
        }
        static void Head(PixelCamera p, Vector2 head, float time, bool shocked)
        {
            float x = head.x - 17, y = head.y - 17;
            p.Rect(x + 3, y, 28, 33, Night); p.Rect(x, y + 6, 35, 22, Night);
            p.Rect(x + 3, y + 7, 29, 22, Paper); p.Rect(x + 3, y + 25, 29, 4, PixelArt.Hex("d1b48a"));
            p.Rect(x + 1, y + 1, 33, 9, PixelArt.Teal); p.Rect(x + 5, y - 4, 23, 7, PixelArt.Teal); p.Rect(x - 3, y + 8, 8, 16, PixelArt.Teal);
            p.Rect(x + 8, y + 1, 15, 2, PixelArt.Mint); p.Rect(x - 4, y + 22, 7, 5, Paper); p.Rect(x + 32, y + 18, 5, 5, Paper);
            if (shocked)
            {
                p.Rect(x + 10, y + 12, 8, 9, Color.white); p.Rect(x + 23, y + 12, 8, 9, Color.white);
                p.Rect(x + 14, y + 14, 3, 5, Night); p.Rect(x + 24, y + 14, 3, 5, Night);
                p.Rect(x + 18, y + 24, 8, 8, Night); p.Rect(x + 20, y + 25, 4, 5, Rust);
            }
            else
            {
                float look = Mathf.InverseLerp(5.7f, 6.8f, time) * 2;
                if (time < 5) { p.Line(V(x + 11, y + 17), V(x + 17, y + 17), Night, 2); p.Line(V(x + 24, y + 17), V(x + 29, y + 17), Night, 2); }
                else { p.Rect(x + 12 + look, y + 16, 3, 4, Night); p.Rect(x + 25 + look, y + 16, 3, 4, Night); }
                p.Line(V(x + 9, y + 11), V(x + 17, y + 14), Night, 2); p.Line(V(x + 23, y + 14), V(x + 30, y + 10), Night, 2);
                p.Rect(x + 17, y + 26, 12, 2, Night); p.Rect(x + 28, y + 25, 2, 2, Night);
            }
        }
        void BrokenClock(PixelCamera p, float elapsed)
        {
            float slow = Mathf.Min(elapsed, 2.9f) * .28f, settle = Mathf.InverseLerp(2.9f, 3.4f, elapsed);
            p.Rect(365, 317, 53, 3, Alpha(Night, .28f));
            float separation = Mathf.Min(slow, .8f) * 17;
            p.Image(clockLeft, V(380 - separation, 309 - Mathf.Sin(Mathf.Min(slow * 3, Mathf.PI)) * 4), V(16, 34), -15 - separation * 1.6f);
            p.Image(clockRight, V(398 + separation, 309), V(16, 34), 12 + separation * 2);
            for (int i = 0; i < 18; i++)
            {
                float speed = 21 + i % 5 * 13, a = i * 2.39996f;
                float dx = Mathf.Cos(a) * speed * slow, dy = -Mathf.Abs(Mathf.Sin(a)) * (42 + i % 4 * 11) * slow + 49 * slow * slow;
                float y = Mathf.Min(316 - i % 3, 309 + dy); y = Mathf.Lerp(y, 316 - i % 3, settle);
                var color = i % 3 == 0 ? Paper : i % 3 == 1 ? Warm : Rust;
                if (i % 4 == 0) p.Polygon(color, V(389 + dx, y), V(392 + dx, y - 5), V(396 + dx, y + 1));
                else p.Rect(389 + dx, y, i % 2 == 0 ? 3 : 2, 2, color);
            }
            // A ridiculous long spring escapes the much smaller clock.
            for (int i = 0; i < 15; i++)
            { float x = 392 + i * 1.6f * Mathf.Min(slow * 3, 1), y = 300 - Mathf.Sin(i * 1.8f) * 3 - Mathf.Min(slow * 30, 12); p.Rect(x, y, 2, 2, Warm); }
        }
        public static float EaseOut(float t) => 1 - Mathf.Pow(1 - Mathf.Clamp01(t), 3);
        public static float EaseIn(float t) => Mathf.Pow(Mathf.Clamp01(t), 3);
    }
}
