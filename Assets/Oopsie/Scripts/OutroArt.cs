using UnityEngine;

namespace OopsieClocksie
{
    // Original pixel staging. Camera cuts, separate poses and holds serve the story, not a looping idle.
    public sealed class OutroArt
    {
        readonly PixelImage god, face;
        static readonly Color Ink = PixelArt.Ink, Paper = PixelArt.Cream, Gold = PixelArt.Gold, Red = PixelArt.Red;
        static Vector2 V(float x, float y) => new Vector2(x, y);
        public OutroArt()
        {
            var source = PixelArt.Make("god"); god = new PixelImage(source);
            var crop = new Texture2D(80, 76, TextureFormat.RGBA32, false); crop.SetPixels(source.GetPixels(8, 28, 80, 76)); crop.Apply();
            face = new PixelImage(crop); Object.Destroy(crop); Object.Destroy(source);
        }
        public void Draw(PixelSurface s, float t)
        {
            s.Clear(Ink);
            if (t >= OutroSequence.FallStart && t < OutroSequence.FallEnd) { Shaft(s, t - OutroSequence.FallStart); return; }
            if (t >= OutroSequence.FallEnd && t < 51.2f)
            {
                s.Clear(t < 50.18f ? Paper : Ink); return;
            }
            if (t >= 51.2f)
            {
                if (t < 56) Hell(s, t);
                else if (t < 59) PlayerClose(s, t, 2);
                else { Hell(s, t); Banner(s, t - 59); }
                if (t < 53.2f)
                {
                    float open = OpeningArt.EaseOut(Mathf.InverseLerp(51.2f, 53.2f, t));
                    for (int x = 0; x < 640; x += 4)
                    {
                        float edge = Mathf.Pow((x - 320) / 320f, 2) * 25;
                        float h = (1 - open) * 185 + edge * (1 - open * .8f);
                        s.Rect(x, 0, 4, h, Ink); s.Rect(x, 360 - h, 4, h, Ink);
                    }
                }
                return;
            }
            if (t >= 8.4f && t < 11.5f) { PlayerClose(s, t, 0); return; }
            if (t >= 24.5f && t < 31.5f) { PlayerClose(s, t, 1); return; }
            if ((t >= 11.5f && t < 15) || (t >= 18 && t < 21) || (t >= 31.5f && t < 39.5f))
            { GodClose(s, t, t >= 31.5f); return; }
            Wide(s, t);
        }
        void Wide(PixelSurface s, float t)
        {
            var p = new PixelCamera(s, V(320, 150), 1, new Rect(0, 0, 640, 300));
            p.Rect(0, 0, 640, 300, PixelArt.Hex("302b4b"));
            for (int i = 0; i < 34; i++) p.Rect(i * 113 % 640, 12 + i * 37 % 187, i % 5 == 0 ? 2 : 1, 1, i % 2 == 0 ? Gold : OpeningArt.Dust);
            for (int x = 10; x < 640; x += 96)
            {
                p.Rect(x, 60, 12, 222, Ink); p.Rect(x + 3, 62, 6, 218, OpeningArt.Deep); p.Rect(x - 8, 57, 28, 8, Gold);
                p.Line(V(x + 5, 77), V(x + 5, 260), OpeningArt.Dust, 1);
            }
            p.Disc(470, 133, 85, PixelArt.Hex("48405f"));
            Throne(p);
            var arrival = OpeningArt.EaseOut(Mathf.InverseLerp(.2f, 2.2f, t));
            var godPoint = Vector2.Lerp(V(730, -85), V(470, 161), arrival);
            if (t > 2.2f && t < 2.65f) godPoint.y += Mathf.Sin((t - 2.2f) / .45f * Mathf.PI) * 8;
            p.Image(god, godPoint, V(132, 154), Mathf.Lerp(-20, 0, arrival));
            p.Rect(407, 229, 126, 7, Ink); p.Rect(411, 230, 118, 3, Gold);
            float split = OpeningArt.EaseIn(Mathf.InverseLerp(42.4f, 43.1f, t));
            p.Rect(0, 282, 640, 18, PixelArt.Hex("766077"));
            for (int x = 0; x < 640; x += 32) { p.Rect(x, 282, 30, 2, Gold); p.Rect(x + 30, 283, 2, 17, Ink); }
            if (split > 0) { p.Polygon(Ink, V(274 - split * 75, 282), V(326 + split * 100, 282), V(373 + split * 150, 300), V(220 - split * 100, 300)); }
            Vector2 hip = V(139, 238); int pose = 0;
            if (t >= 39.5f)
            {
                if (t < 40) { hip += V(-OpeningArt.EaseIn((t - 39.5f) / .5f) * 13, 6); pose = 1; }
                else if (t < 40.72f) { float u = OpeningArt.EaseOut((t - 40) / .72f); hip = Vector2.Lerp(V(126, 244), V(359, 176), u); pose = 2; }
                else if (t < 41.48f) { hip = V(359, 176); pose = 2; }
                else if (t < 41.86f) { hip = Vector2.Lerp(V(359, 176), V(302, 265), OpeningArt.EaseIn((t - 41.48f) / .38f)); pose = 3; }
                else { hip = V(302, 265 + OpeningArt.EaseIn(Mathf.InverseLerp(42.4f, 43.1f, t)) * 155); pose = 3; }
            }
            Actor(p, hip, pose, t);
            if (t >= 40.72f && t < 41.48f)
            {
                p.Line(V(446, 185), hip + V(0, -25), PixelArt.Mint, 2);
                for (int i = 0; i < 8; i++) { float a = i * Mathf.PI / 4; var d = V(Mathf.Cos(a), Mathf.Sin(a)); p.Line(hip + V(0, -24) + d * 48, hip + V(0, -24) + d * 57, PixelArt.Mint, 2); }
                p.Rect(hip.x - 28, hip.y - 76, 56, 100, OpeningArt.Alpha(PixelArt.Mint, .16f));
            }
            if (t >= 40.72f && t < 40.79f || t >= 41.83f && t < 41.91f)
            { p.Rect(0, 0, 640, 300, Paper); p.Polygon(Ink, V(250, 30), V(380, 140), V(586, 84), V(407, 182), V(463, 291), V(325, 216), V(113, 274), V(246, 169)); }
            s.Clip = new RectInt(0, 0, 640, 360);
        }
        static void Throne(PixelCamera p)
        {
            p.Rect(413, 66, 120, 174, Ink); p.Rect(418, 70, 110, 164, Gold); p.Rect(425, 77, 96, 150, PixelArt.Hex("78506e"));
            p.Polygon(Gold, V(420, 74), V(413, 37), V(443, 57), V(470, 28), V(498, 57), V(537, 37), V(525, 74));
            p.Disc(470, 59, 11, Paper); p.Line(V(470, 59), V(470, 51), Ink, 2); p.Line(V(470, 59), V(477, 63), Ink, 2);
            for (int i = 0; i < 4; i++) { p.Rect(377 - i * 12, 244 + i * 10, 182 + i * 24, 10, Ink); p.Rect(379 - i * 12, 245 + i * 10, 178 + i * 24, 3, Gold); }
            p.Rect(405, 207, 18, 28, Ink); p.Rect(523, 207, 18, 28, Ink); p.Rect(408, 209, 12, 7, Gold); p.Rect(526, 209, 12, 7, Gold);
        }
        static void Actor(PixelCamera p, Vector2 hip, int pose, float t)
        {
            var chest = hip + V(pose == 2 ? 13 : pose == 1 ? -8 : 0, -24);
            var head = chest + V(pose == 2 ? 10 : 0, -27);
            var leftFoot = hip + (pose == 2 ? V(-30, 11) : pose == 3 ? V(-24, 17) : V(-12, 42));
            var rightFoot = hip + (pose == 2 ? V(-4, 30) : pose == 3 ? V(24, 17) : V(12, 42));
            Limb(p, hip, (hip + leftFoot) / 2 + V(-8, -3), leftFoot, OpeningArt.Deep, 9);
            Limb(p, hip, (hip + rightFoot) / 2 + V(7, -2), rightFoot, OpeningArt.Dust, 9);
            p.Rect(leftFoot.x - 7, leftFoot.y, 17, 5, Paper); p.Rect(rightFoot.x - 7, rightFoot.y, 17, 5, Paper);
            p.Line(hip, chest, Ink, 32); p.Line(hip, chest, PixelArt.Teal, 25);
            var backHand = hip + (pose == 2 ? V(-30, -12) : V(-20, 10));
            Limb(p, chest + V(-12, -3), (chest + backHand) / 2 + V(-8, 0), backHand, PixelArt.Teal, 7);
            var hand = pose == 2 ? head + V(54, 4) : pose == 1 ? hip + V(-29, -14) : hip + V(23, 12);
            Limb(p, chest + V(12, -3), (chest + hand) / 2 + V(3, -7), hand, PixelArt.Teal, 7);
            p.Disc(hand.x, hand.y, 4, Paper); p.Disc(backHand.x, backHand.y, 4, Paper);
            Head(p, head, pose == 2 ? 1 : 0, t);
            if (pose == 2 && t < 40.72f) for (int i = 0; i < 4; i++) p.Line(hip + V(-80 - i * 13, -15 + i * 14), hip + V(-28 - i * 4, -15 + i * 14), Paper, 2);
        }
        static void Limb(PixelCamera p, Vector2 a, Vector2 elbow, Vector2 b, Color color, int width)
        { p.Line(a, elbow, Ink, width + 4); p.Line(elbow, b, Ink, width + 4); p.Line(a, elbow, color, width); p.Line(elbow, b, color, width); }
        static void Head(PixelCamera p, Vector2 c, int mood, float t)
        {
            p.Rect(c.x - 17, c.y - 16, 35, 34, Ink); p.Rect(c.x - 14, c.y - 12, 29, 27, Paper);
            p.Rect(c.x - 13, c.y + 9, 27, 5, PixelArt.Hex("bb967e"));
            p.Rect(c.x - 18, c.y - 16, 36, 9, PixelArt.Teal); p.Rect(c.x - 13, c.y - 21, 26, 7, PixelArt.Teal);
            p.Rect(c.x - 17, c.y - 8, 5, 16, PixelArt.Teal); p.Rect(c.x - 12, c.y - 18, 17, 2, PixelArt.Mint);
            p.Rect(c.x - 19, c.y + 4, 7, 7, Paper); p.Rect(c.x + 14, c.y + 4, 6, 6, Paper);
            p.Rect(c.x - 10, c.y - 4, 10, 9, Color.white); p.Rect(c.x + 5, c.y - 4, 10, 9, Color.white);
            p.Rect(c.x - 6, c.y - 2, 2, 6, Ink); p.Rect(c.x + 9, c.y - 2, 2, 6, Ink);
            if (mood == 0 || mood == 2)
            {
                p.Rect(c.x - 11, c.y + 5, 12, 3, OpeningArt.Deep); p.Rect(c.x + 4, c.y + 5, 12, 3, OpeningArt.Deep);
                p.Line(c + V(-12, -7), c + V(0, -6), Ink, 2); p.Line(c + V(4, -6), c + V(16, -7), Ink, 2);
                p.Line(c + V(-2, 12), c + V(9, 12), Ink, 1); p.Rect(c.x + 1, c.y + 10, 5, 1, OpeningArt.Deep);
                if (mood == 2)
                {
                    p.Rect(c.x - 8, c.y - 15, 6, 2, PixelArt.Hex("726c68")); p.Rect(c.x + 7, c.y - 15, 5, 3, Ink);
                    for (int i = 0; i < 3; i++) { float x = c.x - 12 + i * 13, y = c.y - 4 + i * 2 + Mathf.Clamp01((t - 56) / 3) * (4 + i); p.Polygon(PixelArt.Mint, V(x, y - 3), V(x - 2, y + 2), V(x + 1, y + 3), V(x + 2, y + 1)); }
                }
            }
            else
            {
                p.Line(c + V(-12, -8), c + V(0, -10), Ink, 2); p.Line(c + V(4, -10), c + V(16, -6), Ink, 2);
                float talk = Mathf.FloorToInt(t * 7) % 3;
                p.Rect(c.x, c.y + 9, 11, talk == 0 ? 3 : 7, Ink); p.Rect(c.x + 2, c.y + 10, 7, 2, Color.white);
            }
        }
        static void PlayerClose(PixelSurface s, float t, int mood)
        {
            s.Clear(mood == 2 ? PixelArt.Hex("4b253d") : PixelArt.Hex("3b4058"));
            for (int i = 0; i < 16; i++)
            {
                float x = i * 97 % 640, y = 30 + i * 31 % 250;
                s.Line(V(x, y), V(x + 18, y + 34), mood == 2 ? PixelArt.Hex("833e49") : OpeningArt.Deep, 2);
            }
            var p = new PixelCamera(s, V(0, 0), 7.2f + (mood == 0 ? Mathf.InverseLerp(8.4f, 11.5f, t) * .4f : 0), new Rect(0, 0, 640, 286));
            p.Rect(-23, 18, 46, 28, Ink); p.Rect(-20, 19, 40, 26, PixelArt.Teal);
            Head(p, V(0, 0), mood, t);
            s.Clip = new RectInt(0, 0, 640, 360); s.Rect(0, 286, 640, 74, Ink);
            if (mood == 0) s.Text("...", 320, 319, 2, OpeningArt.Dust, true);
            if (mood == 2) s.Text("...", 320, 319, 2, Paper, true);
        }
        void GodClose(PixelSurface s, float t, bool smug)
        {
            s.Clear(PixelArt.Hex("48405f"));
            for (int r = 210; r > 125; r -= 14) s.Disc(320, 144, r, r % 28 == 0 ? PixelArt.Hex("5f566e") : PixelArt.Hex("48405f"));
            float zoom = smug ? 1 + OpeningArt.EaseOut(Mathf.InverseLerp(31.5f, 39.5f, t)) * .08f : 1;
            s.Image(face, V(320, 143), V(298, 283) * zoom, smug ? -4 : 0);
            var p = new PixelCamera(s, V(0, 0), zoom, new Rect(0, 0, 640, 286));
            // Expressions sit on the clock face, matching the opening's hand-drawn eyebrows.
            p.Rect(-66, -22, 48, 22, Paper); p.Rect(19, -22, 48, 22, Paper);
            p.Rect(smug ? -31 : -48, -17, 8, smug ? 8 : 15, Ink); p.Rect(smug ? 54 : 38, -17, 8, smug ? 8 : 15, Ink);
            p.Line(V(-69, smug ? -34 : -29), V(-18, smug ? -23 : -39), Ink, 6);
            p.Line(V(20, smug ? -35 : -39), V(70, smug ? -44 : -29), Ink, 6);
            p.Rect(-34, 52, 74, 20, Paper);
            if (smug)
            { p.Line(V(-33, 51), V(0, 67), Ink, 5); p.Line(V(0, 67), V(42, 48), Ink, 5); p.Line(V(-23, 55), V(29, 55), Color.white, 3); }
            else { int mouth = Mathf.FloorToInt(t * 7) % 3; p.Rect(-19, 53, 44, mouth == 0 ? 4 : 12, Ink); }
            s.Clip = new RectInt(0, 0, 640, 360); s.Rect(0, 286, 640, 74, Ink);
        }
        static void Shaft(PixelSurface s, float elapsed)
        {
            float u = Mathf.Clamp01(elapsed / 7), acceleration = .2f + u * .55f;
            s.Clear(PixelArt.Hex("241b2c")); var center = V(320, 180);
            var radii = new float[18]; for (int i = 0; i < radii.Length; i++) radii[i] = 11 * Mathf.Pow(90, (i / 18f + elapsed * acceleration * .35f) % 1);
            System.Array.Sort(radii);
            for (int i = radii.Length - 1; i >= 0; i--)
            {
                float r = radii[i], inner = r * .76f;
                Color earth = u < .3f ? PixelArt.Hex(i % 2 == 0 ? "94664c" : "79513d") : u < .65f ? PixelArt.Hex(i % 2 == 0 ? "746475" : "514457") : PixelArt.Hex(i % 2 == 0 ? "68313c" : "3f2637");
                s.Polygon(earth, center + V(-r,-r), center + V(r,-r), center + V(inner,-inner), center + V(-inner,-inner));
                s.Polygon(Color.Lerp(earth,Ink,.25f),center+V(-r,-r),center+V(-inner,-inner),center+V(-inner,inner),center+V(-r,r));
                s.Polygon(Color.Lerp(earth,Red,.16f),center+V(r,-r),center+V(r,r),center+V(inner,inner),center+V(inner,-inner));
                s.Polygon(Color.Lerp(earth,Ink,.4f),center+V(-r,r),center+V(-inner,inner),center+V(inner,inner),center+V(r,r));
                for(int j=-2;j<=2;j++)
                {
                    float k=j/3f; s.Line(center+V(k*r,-r),center+V(k*inner,-inner),Ink,2); s.Line(center+V(r,k*r),center+V(inner,k*inner),Ink,2);
                }
            }
            float glow = 4 + Mathf.Pow(u,3.7f)*440;
            s.Rect(320-glow,180-glow,glow*2,glow*2,PixelArt.Hex("6b2437"));
            s.Rect(320-glow*.72f,180-glow*.72f,glow*1.44f,glow*1.44f,Red);
            s.Rect(320-glow*.35f,180-glow*.35f,glow*.7f,glow*.7f,PixelArt.Hex("efb15e"));
            for(int i=0;i<15;i++) {float angle=i*Mathf.PI*2/15;var d=V(Mathf.Cos(angle),Mathf.Sin(angle));s.Line(center+d*195,center+d*(240+u*120),OpeningArt.Alpha(Paper,.15f+u*.3f),1);}
            // Hands at the edges anchor the down-shaft POV; they slip away as the red destination fills view.
            if(u<.86f){float slip=u*u*70;s.Polygon(PixelArt.Teal,V(0,280+slip),V(74,250+slip),V(112,270+slip),V(78,360),V(0,360));s.Polygon(Paper,V(70,250+slip),V(83,224+slip),V(95,229+slip),V(96,246+slip),V(112,235+slip),V(121,248+slip),V(109,274+slip));
                s.Polygon(PixelArt.Teal,V(640,280+slip),V(566,250+slip),V(528,270+slip),V(562,360),V(640,360));s.Polygon(Paper,V(570,250+slip),V(558,222+slip),V(546,228+slip),V(547,246+slip),V(531,235+slip),V(520,248+slip),V(532,274+slip));}
        }
        static void Hell(PixelSurface s, float t)
        {
            s.Clear(PixelArt.Hex("472638"));
            for(int x=-30;x<670;x+=80){s.Polygon(PixelArt.Hex("6a3441"),V(x,0),V(x+70,0),V(x+55,55),V(x+36,32),V(x+14,92));s.Rect(x+20,70,7,200,PixelArt.Hex("8c3f45"));}
            s.Rect(0,260,640,100,PixelArt.Hex("a44f48"));for(int i=0;i<22;i++){int x=i*47%640,y=270+i*31%80;s.Rect(x,y,18,2,Gold);}
            var p=new PixelCamera(s,V(0,0),2.5f,new Rect(0,0,640,286));
            p.Polygon(Ink,V(-56,70),V(-42,17),V(43,17),V(57,70));p.Polygon(PixelArt.Hex("68334c"),V(-50,70),V(-37,22),V(37,22),V(50,70));
            p.Polygon(Ink,V(-37,-25),V(-54,-65),V(-40,-52),V(-22,-34));p.Polygon(Paper,V(-35,-28),V(-49,-59),V(-40,-48),V(-25,-33));
            p.Polygon(Ink,V(37,-25),V(54,-65),V(40,-52),V(22,-34));p.Polygon(Paper,V(35,-28),V(49,-59),V(40,-48),V(25,-33));
            p.Polygon(Ink,V(-34,-37),V(33,-37),V(45,-12),V(35,25),V(0,37),V(-35,25),V(-45,-12));
            p.Polygon(Red,V(-31,-33),V(30,-33),V(40,-10),V(31,21),V(0,32),V(-31,21),V(-40,-10));
            p.Polygon(PixelArt.Hex("b45c50"),V(-31,-33),V(30,-33),V(23,-10),V(-28,-7));
            p.Line(V(-31,-14),V(-7,-9),Ink,4);p.Line(V(8,-12),V(30,-20),Ink,4);
            p.Rect(-27,-8,19,7,Gold);p.Rect(10,-9,18,7,Gold);p.Rect(-17,-8,3,7,Ink);p.Rect(19,-9,3,7,Ink);
            p.Line(V(-14,15),V(17,15),Ink,3);p.Polygon(Paper,V(-10,15),V(-4,15),V(-7,22));p.Polygon(Paper,V(9,15),V(15,15),V(12,22));
            p.Rect(27,39,22,21,Ink);p.Rect(29,41,18,16,Paper);p.Rect(46,43,8,10,Paper);p.Rect(48,45,4,6,Ink);p.Line(V(32,38),V(38,34),OpeningArt.Dust,1);
            p.Rect(-65,60,130,15,Ink);p.Rect(-62,62,124,4,Gold);
            s.Clip=new RectInt(0,0,640,360);s.Rect(0,286,640,74,Ink);
        }
        static void Banner(PixelSurface s,float t)
        {
            float u=OpeningArt.EaseOut(Mathf.Clamp01(t/.28f));
            if(t<.07f){s.Clear(Paper);return;}
            for(int i=0;i<18;i++){float a=i*Mathf.PI/9;var d=V(Mathf.Cos(a),Mathf.Sin(a));s.Line(V(320,174)+d*115,V(320,174)+d*420,Gold,3);}
            float x=Mathf.Lerp(-650,0,u);
            s.Polygon(Ink,V(x+24,116),V(x+610,89),V(x+626,239),V(x+41,266));
            s.Polygon(Gold,V(x+34,120),V(x+601,100),V(x+615,228),V(x+47,254));
            s.Polygon(Paper,V(x+43,127),V(x+594,109),V(x+603,220),V(x+54,244));
            s.Text("TO BE CONTINUED...",320+x,157,3,Ink,true);s.Text("HELL OF AN ERRAND.",320+x,208,1,Red,true);
        }
    }
}

