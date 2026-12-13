using UnityEngine;

namespace OopsieClocksie
{
    [RequireComponent(typeof(ClocksieGame))]
    public sealed class PixelHud : MonoBehaviour
    {
        public Texture2D Frame => screen?.Texture;
        ClocksieGame game;
        PixelSurface screen;
        Vector2 lastMouse;
        bool hasMouse;
        int draggingSlider = -1;
        void Awake() { game = GetComponent<ClocksieGame>(); screen = new PixelSurface(); }
        void LateUpdate()
        {
            if (game.Opening == null) return;
            screen.Clear(new Color32(0, 0, 0, 0));
            if (game.State == RunState.Outro) game.Ending.Draw(screen);
            else if (game.State == RunState.Title || game.State == RunState.Intro) game.Opening.Draw(screen);
            else
            {
                // The curse is lore. Score rewards coins and completed chapters, never speed.
                if (game.State != RunState.Dead)
                {
                    var ink = game.LevelNumber >= 4 || game.ChamberAt(game.player.Body.position) != null ? OpeningArt.Paper : OpeningArt.Night;
                    screen.Rect(250, 12, 140, 3, OpeningArt.Alpha(OpeningArt.Night, .65f));
                    screen.Rect(250, 12, 140 * game.Progress, 3, OpeningArt.Paper);
                    screen.Text(game.Deaths.ToString("00"), 608, 12, 1, ink);
                    screen.Text("SCORE " + game.Score.ToString("000000"), 14, 12, 1, game.CoinFeedbackAge >= 0 ? PixelArt.Gold : ink);
                    if (game.State == RunState.Running && game.CoinFeedbackAge >= 0)
                    {
                        var p = game.worldCamera.WorldToViewportPoint(game.CoinFeedbackPosition);
                        float x = p.x * 640, y = (1 - p.y) * 360 - 10 - game.CoinFeedbackAge * 18;
                        screen.Text("+100", x + 1, y + 1, 1, OpeningArt.Alpha(OpeningArt.Night, 1 - game.CoinFeedbackAge / .8f), true);
                        screen.Text("+100", x, y, 1, OpeningArt.Alpha(PixelArt.Gold, 1 - game.CoinFeedbackAge / .8f), true);
                    }
                }
                else
                {
                    screen.Rect(0, 0, 640, 10, OpeningArt.Night); screen.Rect(0, 350, 640, 10, OpeningArt.Night);
                    float caption = 1 - Mathf.InverseLerp(.2f, .48f, game.StateTime);
                    if (caption > 0) screen.Text("YOU DIED.", 320, 154, 3, OpeningArt.Alpha(OpeningArt.Rust, caption), true);
                }
                if (game.State == RunState.Running)
                {
                    DrawSigns();
                    if (game.RetryCharge > .08f)
                    {
                        var p = game.worldCamera.WorldToViewportPoint(game.player.Body.position);
                        float x = p.x * 640, y = (1 - p.y) * 360 - 27;
                        screen.Text("HOLD R", x, y - 10, 1, PixelArt.Red, true);
                        screen.Rect(x - 18, y, 36, 3, OpeningArt.Night);
                        screen.Rect(x - 18, y, 36 * Mathf.Clamp01(game.RetryCharge), 3, PixelArt.Red);
                    }
                    if (game.FakeDeathAge >= 0)
                    {
                        float a=game.FakeDeathAge;
                        screen.Rect(0,0,640,360,OpeningArt.Alpha(OpeningArt.Night,a<.6f?.55f:.15f));
                        screen.Text("YOU DIED.",320,148,3,PixelArt.Red,true);
                        if(a>.65f){screen.Line(new Vector2(232,159),new Vector2(412,159),OpeningArt.Paper,3);screen.Text("WAIT. NO YOU DIDN'T.",320,184,1,OpeningArt.Paper,true);}
                    }
                }
                if (game.RebirthAge >= 0) DrawHalo();
                if (game.RewindAge >= 0) DrawRewind();
                if (game.State == RunState.Paused) DrawPause();
                if (game.State == RunState.Won) DrawWin();
                if (game.State == RunState.Teleporting) DrawTeleport();
                if (game.Opening.GameplayFade > 0) screen.Rect(0, 0, 640, 360, OpeningArt.Alpha(Color.black, game.Opening.GameplayFade));
            }
            if (game.State != RunState.Outro && game.Flash > 0 && !game.ReducedMotion) screen.Rect(0, 0, 640, 360, OpeningArt.Alpha(game.FlashColor, game.Flash));
            if (game.State != RunState.Outro && game.ImpactElapsed >= 0 && !game.ReducedMotion) DrawImpact();
            if (game.State == RunState.Running && game.FalseExitFade > 0) screen.Rect(0, 0, 640, 360, OpeningArt.Alpha(Color.black, game.FalseExitFade));
            if (game.State == RunState.EndingTransition) screen.Rect(0, 0, 640, 360, OpeningArt.Alpha(Color.black, Mathf.SmoothStep(0, 1, game.StateTime / .65f)));
            screen.Upload();
        }
        void DrawSigns()
        {
            if (game.Signs == null) return;
            foreach (var sign in game.Signs)
            {
                if (!sign.visible || !sign.gameObject.activeInHierarchy) continue;
                var p=game.worldCamera.WorldToViewportPoint(sign.transform.position);
                if(p.x<-.15f||p.x>1.15f||p.y<0||p.y>1)continue;
                var rows=sign.message.Split('\n');float x=p.x*640,y=(1-p.y)*360,width=sign.width,height=rows.Length*11+16+(sign.smug?42:0);
                y -= height;
                screen.Rect(x-width/2-2,y-2,width+4,height+4,PixelArt.Gold);screen.Rect(x-width/2,y,width,height,OpeningArt.Night);
                if(sign.smug)
                {
                    screen.Disc(x,y+21,18,OpeningArt.Paper);
                    screen.Line(new Vector2(x-12,y+14),new Vector2(x-3,y+17),OpeningArt.Night,2);screen.Line(new Vector2(x+3,y+17),new Vector2(x+12,y+12),OpeningArt.Night,2);
                    screen.Line(new Vector2(x-12,y+23),new Vector2(x,y+32),OpeningArt.Night,3);screen.Line(new Vector2(x,y+32),new Vector2(x+13,y+20),OpeningArt.Night,3);
                    screen.Rect(x-7,y+25,14,3,Color.white);
                }
                for(int i=0;i<rows.Length;i++)screen.Text(rows[i],x,y+8+(sign.smug?42:0)+i*11,1,OpeningArt.Paper,true);
            }
        }
        void DrawHalo()
        {
            var viewport = game.worldCamera.WorldToViewportPoint((Vector3)game.RespawnPoint + Vector3.down * .65f);
            var center = new Vector2(viewport.x * 640, (1 - viewport.y) * 360);
            float t = game.RebirthAge / .7f, radius = 6 + t * 25;
            screen.Disc(center.x, center.y - 5, radius * .8f, OpeningArt.Alpha(PixelArt.Mint, (1 - t) * .14f));
            for (int ring = 0; ring < 2; ring++)
            {
                Vector2 previous = center + Vector2.right * radius * (1 - ring * .3f);
                for (int i = 1; i <= 28; i++)
                {
                    float a = i * Mathf.PI * 2 / 28; var point = center + new Vector2(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius * .32f) * (1 - ring * .3f);
                    screen.Line(previous, point, OpeningArt.Alpha(ring == 0 ? PixelArt.Mint : OpeningArt.Paper, 1 - t), 2); previous = point;
                }
            }
            for (int i = 0; i < 5; i++)
            { var star = center + new Vector2(Mathf.Sin(i * 2.4f) * radius, -8 - t * 23 - i % 2 * 8); screen.Line(star - Vector2.right * 2, star + Vector2.right * 2, OpeningArt.Alpha(OpeningArt.Paper, 1 - t)); screen.Line(star - Vector2.up * 2, star + Vector2.up * 2, OpeningArt.Alpha(OpeningArt.Paper, 1 - t)); }
        }
        void DrawRewind()
        {
            var a=game.worldCamera.WorldToViewportPoint(game.RewindOrigin);var b=game.worldCamera.WorldToViewportPoint(game.RewindTarget);
            var start=new Vector2(a.x*640,(1-a.y)*360);var end=new Vector2(b.x*640,(1-b.y)*360);
            var tint=OpeningArt.Alpha(PixelArt.Hex("c09ad9"),1-game.RewindAge/.45f);
            for(int i=0;i<3;i++){var p=Vector2.Lerp(start,end,(i+1)/4f);screen.Line(p+new Vector2(4,-5),p-new Vector2(3,0),tint,2);screen.Line(p-new Vector2(3,0),p+new Vector2(4,5),tint,2);}
        }
        void DrawImpact()
        {
            float t = game.ImpactElapsed; bool light = t < .045f;
            screen.Rect(0, 0, 640, 360, OpeningArt.Alpha(light ? OpeningArt.Paper : OpeningArt.Night, t < .09f ? .87f : .3f));
            var view = game.worldCamera.WorldToViewportPoint(game.ImpactPosition); var center = new Vector2(view.x * 640, (1 - view.y) * 360);
            var ink = light ? OpeningArt.Night : OpeningArt.Rust;
            for (int i = 0; i < 12; i++)
            { float a = i * Mathf.PI / 6; var d = new Vector2(Mathf.Cos(a), Mathf.Sin(a)); screen.Line(center + d * 13, center + d * (29 + i % 3 * 7), ink, 2); }
        }
        void DrawTeleport()
        {
            float t = game.StateTime;
            var view = game.worldCamera.WorldToViewportPoint(game.player.transform.position);
            var c = new Vector2(view.x * 640, (1-view.y)*360);
            for(int i=0;i<24;i++)
            {
                float a=i*Mathf.PI/12+t*7, r=15+t*100;
                screen.Line(c+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(r*.4f),c+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*r,OpeningArt.Alpha(i%2==0?PixelArt.Gold:PixelArt.Mint,1-t/1.35f),2);
            }
            screen.Rect(0,0,640,360,OpeningArt.Alpha(OpeningArt.Night,Mathf.InverseLerp(.65f,1.3f,t)));
            screen.Text("CHAPTER CLEAR  +" + game.ClearBonus, 320, 255, 1, OpeningArt.Paper, true);
            screen.Text("SCORE " + game.Score.ToString("000000") + "  BEST " + game.BestScore.ToString("000000"), 320, 273, 1, PixelArt.Gold, true);
        }
        void DrawPause()
        {
            screen.Rect(0, 0, 640, 360, OpeningArt.Alpha(OpeningArt.Night, .8f));
            screen.Rect(199, 88, 242, 223, OpeningArt.Night);
            if (game.Opening.Page == MenuPage.Main)
            {
                screen.Text("PAUSED", 320, 120, 3, OpeningArt.Paper, true);
                screen.Text("SCORE " + game.Score.ToString("000000") + " / BEST " + game.BestScore.ToString("000000"), 320, 146, 1, OpeningArt.Warm, true);
                screen.Text("STUCK? HOLD R TO SELF-DESTRUCT", 320, 281, 1, OpeningArt.Dust, true);
            }
            game.Opening.DrawChoices(screen, true);
        }
        void DrawWin()
        {
            screen.Rect(0, 0, 640, 360, OpeningArt.Alpha(OpeningArt.Night, .88f));
            screen.Text("CURSE LIFTED.", 320, 112, 3, OpeningArt.Paper, true);
            screen.Text("TRY THE SNOOZE BUTTON NEXT TIME.", 320, 151, 1, OpeningArt.Warm, true);
            screen.Text("COINS " + game.Chronons + " X 100 / CLEAR +" + game.ClearBonus, 320, 177, 1, OpeningArt.Paper, true);
            screen.Text("SCORE " + game.Score.ToString("000000") + " / BEST " + game.BestScore.ToString("000000"), 320, 196, 1, PixelArt.Gold, true);
            screen.Text("SAVED TOTAL " + ClocksieGame.SavedScore.ToString("000000"), 320, 215, 1, OpeningArt.Warm, true);
            screen.Text("> MAIN MENU", 320, 251, 2, OpeningArt.Paper, true);
        }
        void OnGUI()
        {
            if (screen == null || game.View == null || game.Opening == null) return;
            GUI.depth = -100; var old = GUI.matrix;
            GUI.color = OpeningArt.Night; GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture); GUI.color = Color.white;
            float fit = Mathf.Min(Screen.width / 640f, Screen.height / 360f), scale = fit >= 1 ? Mathf.Floor(fit) : fit;
            if (scale <= 0) return;
            GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - 640 * scale) / 2, (Screen.height - 360 * scale) / 2), Quaternion.identity, new Vector3(scale, scale, 1));
            if (game.State != RunState.Title && game.State != RunState.Intro) GUI.DrawTexture(new Rect(0, 0, 640, 360), game.View, ScaleMode.StretchToFill, false);
            GUI.DrawTexture(new Rect(0, 0, 640, 360), screen.Texture);
            if (game.State == RunState.Title || game.State == RunState.Paused)
            {
                bool mouseMoved = Event.current.type == EventType.MouseMove && (!hasMouse || (Event.current.mousePosition - lastMouse).sqrMagnitude > 4);
                if (Event.current.type == EventType.MouseMove) { lastMouse = Event.current.mousePosition; hasMouse = true; }
                for (int i = 0; i < game.Opening.ChoiceCount; i++)
                {
                    var area = game.Opening.ChoiceRect(i);
                    if (area.Contains(Event.current.mousePosition) && (mouseMoved || Event.current.type == EventType.MouseDown)) game.Opening.Hover(i);
                    if (game.Opening.Page == MenuPage.Options && i < 2)
                    {
                        var e = Event.current;
                        if (e.type == EventType.MouseDown && e.button == 0 && area.Contains(e.mousePosition)) { draggingSlider = i; e.Use(); }
                        if (draggingSlider == i && (e.type == EventType.MouseDrag || e.type == EventType.Used || e.type == EventType.MouseUp))
                        {
                            game.Opening.SetSlider(i, (e.mousePosition.x - area.x - 23) / 143);
                            if (e.type == EventType.MouseUp) { draggingSlider = -1; game.Opening.ClickSound(); }
                            if (e.type != EventType.Used) e.Use();
                        }
                        continue;
                    }
                    bool enabled = GUI.enabled; GUI.enabled = game.Opening.ChoiceEnabled(i);
                    if (GUI.Button(area, GUIContent.none, GUIStyle.none)) { GUI.enabled = enabled; game.Opening.ActivateChoice(i); break; }
                    GUI.enabled = enabled;
                }
            }
            if (game.State == RunState.Won && GUI.Button(new Rect(210, 241, 220, 30), GUIContent.none, GUIStyle.none)) game.Opening.ReturnToMenu();
            if (game.State == RunState.Outro && game.Ending.Finished)
            {
                if (GUI.Button(new Rect(110,322,200,28),GUIContent.none,GUIStyle.none)) game.Ending.Replay();
                if (GUI.Button(new Rect(330,322,200,28),GUIContent.none,GUIStyle.none)) game.Opening.ReturnToMenu();
            }
            GUI.matrix = old; GUI.color = Color.white;
        }
        void OnDestroy() { screen?.Dispose(); }
    }
}
