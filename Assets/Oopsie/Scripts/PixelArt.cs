using System.Collections.Generic;
using UnityEngine;

namespace OopsieClocksie
{
    // Original, deliberately tiny sprites. The editor bakes these into editable PNG assets.
    public static class PixelArt
    {
        public static readonly Color Ink = Hex("28243f"), Cream = Hex("f8e7bb"), Teal = Hex("42888c"),
            Mint = Hex("a6d3c2"), Red = Hex("ed747c"), Gold = Hex("e2b566"), Sky = Hex("9ca6cc");
        public static Color Hex(string value) { ColorUtility.TryParseHtmlString("#" + value, out var c); return c; }

        sealed class Canvas
        {
            public readonly Texture2D Texture;
            readonly int width, height;
            public Canvas(int w, int h)
            {
                width = w; height = h;
                Texture = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
                Texture.SetPixels(new Color[w * h]);
            }
            public void Dot(int x, int y, Color c) { if (x >= 0 && x < width && y >= 0 && y < height) Texture.SetPixel(x, height - 1 - y, c); }
            public void Rect(int x, int y, int w, int h, Color c) { for (int j = y; j < y + h; j++) for (int i = x; i < x + w; i++) Dot(i, j, c); }
            public void Line(int x, int y, int xx, int yy, Color c)
            {
                int steps = Mathf.Max(Mathf.Abs(xx - x), Mathf.Abs(yy - y));
                for (int i = 0; i <= steps; i++) Dot(Mathf.RoundToInt(Mathf.Lerp(x, xx, steps == 0 ? 0 : (float)i / steps)), Mathf.RoundToInt(Mathf.Lerp(y, yy, steps == 0 ? 0 : (float)i / steps)), c);
            }
            public void Disc(int cx, int cy, int radius, Color c)
            { for (int y = -radius; y <= radius; y++) for (int x = -radius; x <= radius; x++) if (x * x + y * y <= radius * radius) Dot(cx + x, cy + y, c); }
            public Texture2D Finish() { Texture.Apply(); return Texture; }
        }

        public static Texture2D Make(string name)
        {
            if (name == "soul")
            {
                var p = new Canvas(16, 20); p.Disc(8, 7, 6, Cream); p.Rect(2, 7, 13, 8, Cream);
                p.Rect(3, 14, 3, 4, Cream); p.Rect(7, 14, 3, 6, Cream); p.Rect(11, 14, 3, 3, Cream);
                p.Disc(8, 7, 4, Mint); p.Rect(4, 8, 9, 5, Mint); p.Rect(5, 6, 2, 3, Ink); p.Rect(10, 6, 2, 3, Ink);
                p.Rect(5, 2, 7, 2, Teal); p.Rect(7, 11, 3, 1, Teal); return p.Finish();
            }
            if (name.StartsWith("player"))
            {
                return PlayerPose(name);
            }
            if(name=="stone"||name=="usedblock"||name=="breakbrick")
            {
                var p=new Canvas(16,16);p.Rect(0,0,16,16,Ink);p.Rect(1,1,14,14,Hex("75617d"));p.Rect(1,1,14,2,Hex("b5a0aa"));
                p.Rect(2,12,12,2,Hex("4d3f60"));p.Rect(2,3,2,8,Hex("948197"));p.Rect(12,3,2,8,Hex("4d3f60"));
                if(name=="usedblock"){p.Rect(5,6,2,2,Ink);p.Rect(10,6,2,2,Ink);p.Rect(7,10,3,1,Ink);}
                if(name=="breakbrick"){p.Line(9,2,6,6,Ink);p.Line(6,6,10,9,Ink);p.Line(10,9,7,14,Ink);p.Rect(1,7,5,1,Ink);p.Rect(11,8,4,1,Ink);}
                return p.Finish();
            }
            if(name=="coin")
            {var p=new Canvas(12,16);p.Rect(3,1,6,14,Ink);p.Rect(1,4,10,8,Ink);p.Rect(3,2,6,12,Gold);p.Rect(2,5,8,6,Gold);p.Rect(4,3,2,10,Cream);p.Line(6,5,6,9,Ink);p.Line(6,9,8,9,Ink);return p.Finish();}
            if(name=="dial")
            {var p=new Canvas(16,16);p.Disc(8,8,7,Ink);p.Disc(8,8,5,Gold);p.Disc(8,8,4,Cream);p.Rect(7,4,2,2,Teal);p.Rect(4,7,2,2,Teal);p.Rect(11,7,2,2,Teal);return p.Finish();}
            if(name=="clockweight")
            {
                var p=new Canvas(32,32);p.Rect(12,0,8,5,Ink);p.Rect(14,1,4,3,Gold);p.Rect(3,9,26,15,Ink);p.Rect(8,4,16,26,Ink);
                p.Disc(16,16,13,Ink);p.Disc(16,16,11,Gold);p.Disc(16,16,9,Hex("715568"));p.Disc(16,16,8,Cream);
                for(int i=0;i<8;i++){float a=i*Mathf.PI/4;p.Rect(15+Mathf.RoundToInt(Mathf.Sin(a)*6),15-Mathf.RoundToInt(Mathf.Cos(a)*6),2,2,Teal);}
                p.Line(16,16,16,10,Ink);p.Line(16,16,21,19,Ink);p.Rect(15,15,3,3,Red);p.Rect(7,5,5,2,Cream);p.Rect(22,26,4,2,Red);
                p.Rect(8,29,16,3,Ink);p.Rect(10,29,12,2,Gold);return p.Finish();
            }
            if(name.StartsWith("duck"))
            {
                int flap=name=="duck1"?1:name=="duck2"?2:0;var p=new Canvas(24,16);
                p.Rect(4,7,14,7,Ink);p.Rect(3,8,14,4,Cream);p.Rect(7,6,10,6,Cream);p.Rect(15,3,6,8,Ink);p.Rect(16,4,5,7,Cream);
                p.Rect(20,7,4,2,Gold);p.Rect(19,5,1,2,Ink);p.Rect(2,7,4,3,Teal);p.Rect(7,12,7,2,Teal);
                if(flap==1){p.Line(9,8,5,1,Ink);p.Line(10,8,6,2,Teal);p.Rect(5,1,4,3,Teal);}
                else if(flap==2){p.Line(9,8,7,15,Ink);p.Rect(7,9,4,6,Teal);}
                else {p.Rect(7,7,8,3,Teal);p.Rect(8,8,4,1,Mint);}return p.Finish();
            }
            if (name == "grass" || name == "brick")
            {
                var p = new Canvas(16, 16); var soil = Hex("76536b"); var shadow = Hex("3a2d48"); var light = Hex("ad7b85");
                p.Rect(0, 0, 16, 16, shadow); p.Rect(1, 1, 14, 14, soil);
                p.Rect(1, 1, 14, 2, light); p.Rect(1, 8, 14, 1, shadow); p.Rect(8, 1, 1, 7, shadow); p.Rect(4, 9, 1, 6, shadow);
                p.Rect(12, 9, 1, 6, shadow); p.Rect(2, 11, 2, 2, light); p.Rect(10, 4, 3, 2, light);
                if (name == "grass") { p.Rect(0, 0, 16, 3, Hex("34576b")); p.Rect(0, 0, 16, 1, Hex("c1ddd0")); p.Rect(0, 1, 16, 1, Hex("80b3af")); p.Rect(2, 2, 3, 3, Hex("547e8b")); p.Rect(10, 2, 2, 2, Hex("547e8b")); }
                return p.Finish();
            }
            if (name == "block")
            {
                var p = new Canvas(16, 16); p.Rect(0, 0, 16, 16, Ink); p.Rect(1, 1, 14, 14, Gold); p.Rect(2, 2, 12, 2, Cream);
                p.Rect(2, 4, 2, 9, Hex("a36e73")); p.Rect(4, 13, 10, 2, Hex("714c69")); p.Rect(6, 5, 4, 6, Hex("a36e73"));
                p.Rect(7, 6, 2, 2, Cream); p.Rect(7, 10, 2, 1, Ink); return p.Finish();
            }
            if (name == "pipe")
            {
                var p = new Canvas(32, 32); p.Rect(4, 8, 24, 24, Ink); p.Rect(6, 8, 20, 24, Hex("438d44"));
                p.Rect(7, 8, 4, 24, Hex("9acbbc")); p.Rect(11, 8, 3, 24, Hex("6cb64c")); p.Rect(23, 8, 3, 24, Hex("2a5b3e"));
                p.Rect(0, 0, 32, 12, Ink); p.Rect(2, 2, 28, 8, Hex("438d44")); p.Rect(3, 2, 27, 2, Hex("c0e782")); p.Rect(4, 4, 5, 5, Hex("9acbbc"));
                p.Rect(25, 4, 4, 6, Hex("2a5b3e")); return p.Finish();
            }
            if (name == "timecolumn")
            {
                var p=new Canvas(32,32);p.Rect(2,25,28,7,Ink);p.Rect(4,26,24,3,Gold);p.Rect(5,7,22,19,Ink);p.Rect(7,8,18,16,Hex("71627d"));
                p.Rect(2,3,28,6,Ink);p.Rect(4,4,24,3,Gold);p.Rect(12,0,3,4,Gold);p.Rect(18,0,3,4,Gold);
                p.Disc(16,16,8,Ink);p.Disc(16,16,6,Gold);p.Disc(16,16,4,Cream);p.Line(16,16,16,12,Ink);p.Line(16,16,20,17,Ink);
                p.Rect(4,11,2,10,Teal);p.Rect(26,11,2,10,Teal);p.Rect(8,27,3,2,Cream);p.Rect(22,27,3,2,Cream);return p.Finish();
            }
            if (name == "timemachine")
            {
                var p=new Canvas(64,80);p.Rect(2,72,60,8,Ink);p.Rect(6,73,52,4,Gold);
                p.Rect(5,21,11,51,Ink);p.Rect(48,21,11,51,Ink);p.Rect(8,23,5,47,Gold);p.Rect(51,23,5,47,Gold);
                p.Rect(16,19,32,53,Hex("213c5d"));p.Rect(20,23,24,47,Hex("377fb0"));p.Rect(24,27,16,39,Hex("75d5de"));
                p.Rect(28,31,8,31,Cream);p.Rect(23,42,18,6,Hex("a3ece1"));p.Rect(20,57,24,3,Hex("bdece1"));
                p.Rect(8,13,48,10,Ink);p.Rect(11,15,42,5,Gold);p.Disc(32,13,13,Ink);p.Disc(32,13,10,Gold);p.Disc(32,13,7,Cream);
                p.Line(32,13,32,7,Ink);p.Line(32,13,37,16,Ink);p.Rect(1,43,5,21,Ink);p.Rect(2,46,3,4,Red);p.Rect(58,43,5,21,Ink);p.Rect(59,48,3,8,Teal);
                p.Rect(7,65,7,3,Cream);p.Rect(50,65,7,3,Cream);return p.Finish();
            }
            if (name == "bush")
            {
                var p = new Canvas(32, 16); p.Rect(2, 7, 28, 9, Hex("34576b")); p.Rect(5, 3, 8, 12, Hex("34576b")); p.Rect(18, 1, 9, 14, Hex("34576b"));
                p.Rect(4, 7, 24, 6, Hex("5b8d97")); p.Rect(7, 4, 5, 7, Hex("9acbbc")); p.Rect(19, 3, 6, 8, Hex("9acbbc"));
                p.Rect(6, 11, 3, 2, Hex("438d44")); p.Rect(20, 10, 4, 2, Hex("438d44")); return p.Finish();
            }
            if (name == "saw")
            {
                var p = new Canvas(24, 24);
                for(int i=0;i<8;i++) { float a=i*Mathf.PI/4; int x=11+Mathf.RoundToInt(Mathf.Cos(a)*9),y=11+Mathf.RoundToInt(Mathf.Sin(a)*9); p.Rect(x-2,y-2,5,5,Ink);p.Rect(x-1,y-1,3,3,Cream); }
                p.Disc(12,12,9,Ink);p.Disc(12,12,7,Cream);p.Disc(12,12,5,Red);p.Disc(12,12,3,Ink);p.Rect(11,9,2,4,Gold);p.Rect(12,12,3,2,Gold);return p.Finish();
            }
            if (name == "spike")
            {
                var p = new Canvas(16, 16);
                for (int y = 2; y < 15; y++) { int half = (y - 1) / 2; p.Rect(7 - half, y, half * 2 + 1, 1, Ink); if (half > 0) p.Rect(8 - half, y, half, 1, Cream); if (half > 1) p.Rect(8, y, half - 1, 1, Red); }
                p.Rect(0, 14, 16, 2, Ink); return p.Finish();
            }
            if (name == "cloud")
            {
                var p = new Canvas(48,24);var white=Hex("f8e7d3");var shade=Hex("b8bdd1");
                p.Rect(3,12,41,8,shade);p.Rect(7,7,12,13,shade);p.Rect(18,3,14,17,shade);p.Rect(31,8,10,12,shade);
                p.Rect(4,11,39,6,white);p.Rect(8,7,12,10,white);p.Rect(19,3,12,14,white);p.Rect(31,8,9,9,white);return p.Finish();
            }
            if (name == "tree")
            {
                var p = new Canvas(32,48);var dark=Hex("34576b");var green=Hex("5b8d97");var leaf=Hex("9acbbc");
                p.Rect(13,26,7,22,Ink);p.Rect(15,27,3,20,Hex("76536b"));p.Rect(17,32,1,7,Gold);p.Rect(11,46,12,2,Ink);
                p.Rect(11,1,11,5,dark);p.Rect(7,6,19,5,dark);p.Rect(3,11,27,6,dark);p.Rect(0,17,32,9,dark);p.Rect(4,26,24,5,dark);
                p.Rect(12,3,8,5,leaf);p.Rect(8,8,16,5,green);p.Rect(5,13,22,5,green);p.Rect(2,19,27,5,green);p.Rect(6,24,19,4,green);
                p.Rect(10,8,7,3,leaf);p.Rect(6,14,5,3,leaf);p.Rect(3,20,7,3,leaf);p.Rect(18,25,5,2,leaf);
                p.Rect(24,16,4,3,dark);p.Rect(13,21,5,3,dark);return p.Finish();
            }
            if (name == "god")
            {
                var p = new Canvas(96, 104);
                p.Disc(48, 42, 35, Hex("91b6ad")); p.Disc(48, 42, 32, Gold); p.Disc(48, 42, 28, Ink); p.Disc(48, 42, 25, Cream);
                for (int i = 0; i < 12; i++) { float a = i * Mathf.PI / 6; p.Rect(47 + Mathf.RoundToInt(Mathf.Sin(a) * 21), 41 - Mathf.RoundToInt(Mathf.Cos(a) * 21), 2, 3, Teal); }
                p.Rect(25, 31, 16, 3, Ink); p.Rect(55, 31, 16, 3, Ink); p.Line(26, 28, 40, 33, Ink); p.Line(55, 33, 70, 28, Ink);
                p.Rect(33, 35, 4, 5, Red); p.Rect(58, 35, 4, 5, Red); p.Line(48, 42, 48, 24, Teal); p.Line(48, 42, 61, 47, Teal); p.Disc(48, 42, 3, Gold);
                p.Rect(39, 54, 18, 3, Ink); p.Rect(42, 57, 12, 2, Ink);
                p.Rect(25, 1, 46, 9, Ink); p.Rect(28, 2, 40, 6, Gold); p.Rect(25, 0, 5, 5, Gold); p.Rect(44, 0, 8, 5, Gold); p.Rect(66, 0, 5, 5, Gold);
                p.Rect(36, 73, 24, 7, Ink); p.Rect(40, 73, 16, 8, Gold);
                p.Line(27, 63, 10, 80, Teal); p.Line(69, 63, 86, 80, Teal); p.Disc(9, 81, 5, Cream); p.Disc(87, 81, 5, Cream);
                for (int y = 80; y < 103; y++) { int w = 24 + (y - 80); p.Rect(48 - w / 2, y, w, 1, Ink); p.Rect(50 - w / 2, y, w - 4, 1, Teal); }
                p.Rect(45, 81, 6, 20, Gold); p.Rect(38, 94, 20, 2, Gold); return p.Finish();
            }
            if (name == "clock" || name == "broken")
            {
                var p = new Canvas(24, 24); p.Rect(2, 2, 6, 4, Red); p.Rect(16, 2, 6, 4, Red); p.Disc(12, 12, 9, Ink); p.Disc(12, 12, 7, Red); p.Disc(12, 12, 5, Cream);
                p.Line(12, 12, 12, 8, Ink); p.Line(12, 12, 15, 12, Ink); p.Rect(5, 21, 3, 2, Ink); p.Rect(16, 21, 3, 2, Ink);
                if (name == "broken") { p.Rect(11, 0, 3, 24, new Color(0, 0, 0, 0)); p.Line(9, 7, 12, 10, Ink); p.Line(12, 10, 9, 15, Ink); }
                return p.Finish();
            }
            if (name == "enemy")
            {
                var p=new Canvas(24,24);p.Disc(12,10,9,Ink);p.Disc(12,10,7,Gold);p.Disc(12,10,5,Cream);p.Line(12,10,12,6,Ink);p.Line(12,10,16,12,Ink);
                p.Line(7,5,10,7,Red);p.Line(14,7,18,5,Red);p.Rect(4,18,5,4,Ink);p.Rect(15,18,5,4,Ink);p.Rect(2,21,7,3,Teal);p.Rect(15,21,7,3,Teal);return p.Finish();
            }
            if (name == "checkpoint")
            {
                var p = new Canvas(24, 48); p.Rect(3, 3, 3, 43, Ink); p.Rect(6, 4, 17, 12, Gold); p.Rect(8, 6, 13, 8, Cream); p.Rect(11, 8, 6, 4, Teal); p.Rect(1, 45, 10, 3, Ink); return p.Finish();
            }
            if (name == "gate")
            {
                var p = new Canvas(64, 80); p.Rect(4, 6, 56, 74, Ink); p.Rect(8, 9, 48, 71, Hex("91b6ad")); p.Rect(16, 20, 32, 60, Ink);
                p.Rect(20, 24, 24, 56, Teal); p.Rect(6, 0, 52, 10, Gold); p.Rect(0, 73, 64, 7, Cream); p.Rect(11, 15, 4, 52, Cream); p.Rect(49, 15, 4, 52, Cream);
                p.Disc(32, 13, 10, Gold); p.Disc(32, 13, 7, Cream); p.Line(32, 13, 32, 8, Ink); p.Line(32, 13, 36, 15, Ink); return p.Finish();
            }
            if (name == "hill")
            {
                var p = new Canvas(96,48);
                for(int x=0;x<96;x+=4) {int y=8+Mathf.Abs(x-48)/4*3;p.Rect(x,y,4,48-y,Hex("77869f"));p.Rect(x,y,4,2,Hex("a8b4c5"));}
                p.Rect(30,22,4,4,Hex("5b6989"));p.Rect(58,32,4,4,Hex("5b6989"));p.Rect(46,12,4,4,Hex("5b6989"));
                return p.Finish();
            }
            if (name == "flower")
            { var p = new Canvas(16, 16); p.Rect(7, 7, 2, 9, Teal); p.Rect(3, 11, 5, 2, Teal); p.Disc(7, 5, 4, Gold); p.Rect(6, 4, 3, 3, Cream); return p.Finish(); }
            throw new System.ArgumentException("Unknown sprite: " + name);
        }

        static Texture2D PlayerPose(string name)
        {
            var p=new Canvas(20,28);int frame=0;int.TryParse(name.Substring(6),out frame);
            bool rise=name=="playerRise",apex=name=="playerApex",fall=name=="playerFall",land=name=="playerLand",brake=name=="playerBrake";
            int step=frame>0?Mathf.RoundToInt(Mathf.Sin((frame-1)*Mathf.PI*2/5)*3):0;
            int bob=frame>0&&frame%2==0?-1:0;int head=land?3:bob+1;int lean=brake?-1:0;
            p.Rect(5+lean,head,11,3,Ink);p.Rect(3+lean,head+3,14,8,Ink);p.Rect(4+lean,head+4,12,7,Cream);
            p.Rect(5+lean,head+1,10,3,Teal);p.Rect(4+lean,head+3,13,2,Teal);p.Rect(2+lean,head+4,3,5,Teal);
            p.Rect(11+lean,head+6,2,2,Ink);p.Rect(15+lean,head+8,3,2,Cream);p.Rect(10+lean,head+10,5,1,Gold);
            int torso=land?15:13+bob;p.Rect(4+lean,torso,12,land?7:9,Ink);p.Rect(5+lean,torso,10,land?6:8,Teal);p.Rect(5+lean,torso+1,2,5,Mint);
            int handY=rise?14:fall?12:apex?15:17+bob;
            p.Rect(2,handY,3,5,Ink);p.Rect(3,handY+2,3,4,Cream);p.Rect(14,handY-(rise?2:0),4,5,Ink);p.Rect(15,handY+1-(rise?2:0),3,4,Cream);
            p.Rect(6,21,9,3,Hex("625a7a"));int leftY=rise||apex?22:24,rightY=rise?21:apex?23:24;
            p.Rect(5+step,leftY,4,3,Ink);p.Rect(12-step,rightY,4,3,Ink);p.Rect(4+step,leftY+2,5,2,Cream);p.Rect(12-step,rightY+2,5,2,Cream);
            return p.Finish();
        }

        // A compact original 5x7 alphabet, also used by the HUD at exact integer pixels.
        public static readonly Dictionary<char, string> Glyphs = new Dictionary<char, string>
        {
            ['A']="01110/10001/10001/11111/10001/10001/10001", ['B']="11110/10001/10001/11110/10001/10001/11110",
            ['C']="01111/10000/10000/10000/10000/10000/01111", ['D']="11110/10001/10001/10001/10001/10001/11110",
            ['E']="11111/10000/10000/11110/10000/10000/11111", ['F']="11111/10000/10000/11110/10000/10000/10000",
            ['G']="01111/10000/10000/10111/10001/10001/01111", ['H']="10001/10001/10001/11111/10001/10001/10001",
            ['I']="111/010/010/010/010/010/111", ['J']="00111/00010/00010/00010/10010/10010/01100",
            ['K']="10001/10010/10100/11000/10100/10010/10001", ['L']="10000/10000/10000/10000/10000/10000/11111",
            ['M']="10001/11011/10101/10101/10001/10001/10001", ['N']="10001/11001/10101/10011/10001/10001/10001",
            ['O']="01110/10001/10001/10001/10001/10001/01110", ['P']="11110/10001/10001/11110/10000/10000/10000",
            ['Q']="01110/10001/10001/10001/10101/10010/01101", ['R']="11110/10001/10001/11110/10100/10010/10001",
            ['S']="01111/10000/10000/01110/00001/00001/11110", ['T']="11111/00100/00100/00100/00100/00100/00100",
            ['U']="10001/10001/10001/10001/10001/10001/01110", ['V']="10001/10001/10001/10001/10001/01010/00100",
            ['W']="10001/10001/10001/10101/10101/10101/01010", ['X']="10001/10001/01010/00100/01010/10001/10001",
            ['Y']="10001/10001/01010/00100/00100/00100/00100", ['Z']="11111/00001/00010/00100/01000/10000/11111",
            ['0']="01110/10001/10011/10101/11001/10001/01110", ['1']="010/110/010/010/010/010/111",
            ['2']="01110/10001/00001/00010/00100/01000/11111", ['3']="11110/00001/00001/01110/00001/00001/11110",
            ['4']="10010/10010/10010/11111/00010/00010/00010", ['5']="11111/10000/10000/11110/00001/00001/11110",
            ['6']="01110/10000/10000/11110/10001/10001/01110", ['7']="11111/00001/00010/00100/01000/01000/01000",
            ['8']="01110/10001/10001/01110/10001/10001/01110", ['9']="01110/10001/10001/01111/00001/00001/01110",
            ['.']="0/0/0/0/0/1/1", [':']="0/1/1/0/1/1/0", ['!']="1/1/1/1/1/0/1", ['?']="01110/10001/00001/00010/00100/00000/00100",
            ['-']="000/000/000/111/000/000/000", ['/']="00001/00001/00010/00100/01000/10000/10000", ['>']="100/010/001/001/001/010/100",
            ['+']="00000/00100/00100/11111/00100/00100/00000", ['\'']="1/1/0/0/0/0/0"
        };

        public static Texture2D FontAtlas()
        {
            var p = new Canvas(128, 48);
            foreach (var pair in Glyphs)
            {
                int n = pair.Key - 32; var rows = pair.Value.Split('/');
                for (int y = 0; y < 7; y++) for (int x = 0; x < rows[y].Length; x++)
                    if (rows[y][x] == '1') p.Dot(n % 16 * 8 + x, n / 16 * 8 + y, Color.white);
            }
            return p.Finish();
        }
    }
}

