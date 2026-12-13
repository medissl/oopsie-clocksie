using UnityEngine;
using UnityEngine.InputSystem;

namespace OopsieClocksie
{
    public enum MenuPage { Main, Options, Levels }
    public enum IntroShot { Blink, Bedroom, Glance, Wake, Grab, Windup, Slam, Impact, Shatter, Window, Arrival, Threat, Departure, Shock, Fade }

    [DisallowMultipleComponent]
    public sealed class OpeningSequence : MonoBehaviour
    {
        public const float ThreatEnds = 28.8f, ShockAt = 30, FadeAt = 32.3f, Duration = 33.8f;
        public bool HasSeenIntro => PlayerPrefs.GetInt("Clocksie.IntroSeen", 0) == 1;
        public MenuPage Page { get; private set; }
        public int Selected { get; private set; }
        public float IntroTime { get; private set; }
        public float GameplayFade { get; private set; }
        public IntroShot Shot => ShotAt(IntroTime);
        public OpeningArt Art { get; private set; }
        public int ChoiceCount => Page == MenuPage.Options ? 3 : Page == MenuPage.Levels ? ClockChapter.Count+1 : game.State == RunState.Paused ? 3 : CanQuit ? 4 : 3;
        ClocksieGame game;
        OpeningAudio audioCues;
        float ambientTime, skipHold, lastStick, inputGuard;
        static bool CanQuit => Application.platform != RuntimePlatform.WebGLPlayer;
        bool IsMenu => game.State == RunState.Title || game.State == RunState.Paused;
        readonly float[] hover = new float[ClockChapter.Count+1];
        static Vector2 V(float x, float y) => new Vector2(x, y);

        void Awake() { game = GetComponent<ClocksieGame>(); Art = new OpeningArt(); audioCues = new OpeningAudio(gameObject); }
        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            inputGuard = Mathf.Max(0, inputGuard - dt);
            for (int i = 0; i < hover.Length; i++) hover[i] = Mathf.Lerp(hover[i], i == Selected ? 1 : 0, 1 - Mathf.Exp(-18 * dt));
            ambientTime += dt; GameplayFade = Mathf.Max(0, GameplayFade - dt * 1.6f);
            var keyboard = Keyboard.current; var pad = Gamepad.current;
            bool accept = (keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame)) || (pad != null && pad.buttonSouth.wasPressedThisFrame);
            bool back = (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) || (pad != null && pad.buttonEast.wasPressedThisFrame);
            if (IsMenu && inputGuard <= 0)
            {
                bool down = keyboard != null && (keyboard.downArrowKey.wasPressedThisFrame || keyboard.sKey.wasPressedThisFrame);
                bool up = keyboard != null && (keyboard.upArrowKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame);
                float stick = pad == null ? 0 : pad.leftStick.y.ReadValue();
                if (pad != null) { down |= pad.dpad.down.wasPressedThisFrame || (stick < -.6f && lastStick >= -.6f); up |= pad.dpad.up.wasPressedThisFrame || (stick > .6f && lastStick <= .6f); }
                lastStick = stick;
                if (down || up) MoveSelection(down ? 1 : -1);
                if (Page == MenuPage.Options && Selected < 2)
                {
                    bool left = (keyboard != null && keyboard.leftArrowKey.wasPressedThisFrame) || (pad != null && pad.dpad.left.wasPressedThisFrame);
                    bool right = (keyboard != null && keyboard.rightArrowKey.wasPressedThisFrame) || (pad != null && pad.dpad.right.wasPressedThisFrame);
                    if (left || right) { SetSlider(Selected, SliderValue(Selected) + (right ? .05f : -.05f)); audioCues.Cue("select"); }
                }
                if (accept) ActivateChoice(Selected);
                if (back && Page != MenuPage.Main) Back();
            }
            else if (game.State == RunState.Intro)
            {
                float previous = IntroTime; IntroTime = Mathf.Min(Duration, IntroTime + dt);
                CrossCue(previous, 2.15f, "blink"); CrossCue(previous, 7.25f, "sit"); CrossCue(previous, 8.9f, "grab");
                CrossCue(previous, 10.15f, "swing"); CrossCue(previous, 10.42f, "impact"); CrossCue(previous, 10.56f, "glass");
                CrossCue(previous, 15.4f, "god"); CrossCue(previous, ShockAt, "shock");
                if (Shot == IntroShot.Threat)
                { IntroLine(IntroTime - 17, out string words, out int count); audioCues.Speech(words, count); }
                else audioCues.Speech(null, 0);
                bool hold = (keyboard != null && keyboard.spaceKey.isPressed) || (pad != null && pad.buttonSouth.isPressed);
                skipHold = hold ? skipHold + dt : 0;
                if (skipHold >= 1.15f || IntroTime >= Duration) CompleteIntro();
                else if (back) ReturnToMenu();
            }
            bool ring = (game.State == RunState.Title && !HasSeenIntro) || (game.State == RunState.Intro && IntroTime < 8.9f);
            audioCues.Update(ring, game.Muted, game.SfxVolume);
        }
        void CrossCue(float previous, float when, string cue) { if (previous < when && IntroTime >= when) audioCues.Cue(cue); }
        public static IntroShot ShotAt(float time)
        {
            if (time < 2.2f) return IntroShot.Blink; if (time < 5) return IntroShot.Bedroom; if (time < 7.25f) return IntroShot.Glance;
            if (time < 8.1f) return IntroShot.Wake; if (time < 9.3f) return IntroShot.Grab; if (time < 10.15f) return IntroShot.Windup;
            if (time < 10.42f) return IntroShot.Slam; if (time < 10.7f) return IntroShot.Impact; if (time < 13.3f) return IntroShot.Shatter;
            if (time < 15.4f) return IntroShot.Window; if (time < 17) return IntroShot.Arrival; if (time < ThreatEnds) return IntroShot.Threat;
            if (time < ShockAt) return IntroShot.Departure; if (time < FadeAt) return IntroShot.Shock; return IntroShot.Fade;
        }
        public void BeginIntro()
        {
            if (game.LevelNumber != 1) { game.LoadChapter(1, false); return; }
            Page = MenuPage.Main; Selected = 0; IntroTime = 0; skipHold = 0; GameplayFade = 0;
            game.ResetCampaignDeaths();
            game.PrepareNewRun(); game.EnterIntro(); audioCues.Stop(); audioCues.Cue("blink");
        }
        public void CompleteIntro()
        {
            if (game.State != RunState.Intro) return;
            PlayerPrefs.SetInt("Clocksie.IntroSeen", 1); PlayerPrefs.SetInt("Clocksie.UnlockedLevel", Mathf.Max(1, PlayerPrefs.GetInt("Clocksie.UnlockedLevel", 0))); PlayerPrefs.Save();
            audioCues.Stop(); GameplayFade = 1; game.StartGameplay();
        }
        public void ContinueLevel(int number = 1)
        {
            if (!HasSeenIntro) return;
            if (game.LevelNumber != number) { game.LoadChapter(number, true); return; }
            ArriveInLevel();
        }
        public void ArriveInLevel()
        {
            Page = MenuPage.Main; Selected = 0; game.PrepareNewRun(); GameplayFade = 1; audioCues.Stop(); game.StartGameplay();
        }
        public void ReturnToMenu()
        { Page = MenuPage.Main; Selected = 0; skipHold = 0; GameplayFade = 0; inputGuard = .2f; audioCues.Stop(); game.ReturnToMenu(); }
        public void OpenOptions() { Page = MenuPage.Options; Selected = 0; }
        public void OpenLevels() { if (HasSeenIntro) { Page = MenuPage.Levels; Selected = 0; } }
        public void Back() { Page = MenuPage.Main; Selected = 0; PlayerPrefs.Save(); audioCues.Cue("select"); }
        public bool ChoiceEnabled(int index)
        {
            if (Page == MenuPage.Levels) return index == ClockChapter.Count || index < PlayerPrefs.GetInt("Clocksie.UnlockedLevel", HasSeenIntro ? 1 : 0);
            return !(Page == MenuPage.Main && game.State == RunState.Title && index == 1 && !HasSeenIntro);
        }
        public void Hover(int index) { if (index >= 0 && index < ChoiceCount && ChoiceEnabled(index) && index != Selected) { Selected = index; audioCues.Cue("select"); } }
        public float SliderValue(int index) => index == 0 ? game.BgmVolume : game.SfxVolume;
        public void SetSlider(int index, float value) { if (index == 0) game.SetBgmVolume(value); else if (index == 1) game.SetSfxVolume(value); }
        public void ClickSound() => audioCues.Cue("click");
        public void MoveSelection(int direction)
        {
            do { Selected = (Selected + direction + ChoiceCount) % ChoiceCount; } while (!ChoiceEnabled(Selected));
            audioCues.Cue("select");
        }
        public Rect ChoiceRect(int index)
        {
            bool pause = game.State == RunState.Paused;
            if(Page==MenuPage.Levels)return new Rect(pause?220:34,(pause?147:188)+index*23,pause?220:189,21);
            if (!pause && Page == MenuPage.Main) return new Rect(34,198+index*25,189,22);
            return new Rect(pause ? 220 : 34, (pause ? 163 : 211) + index * 31, pause ? 220 : 189, 25);
        }
        public void ActivateChoice(int index)
        {
            if (!IsMenu || index < 0 || index >= ChoiceCount || !ChoiceEnabled(index)) return;
            audioCues.Cue("click");
            if (Page == MenuPage.Options)
            { if (index == 2) Back(); return; }
            if (Page == MenuPage.Levels) { if (index < ClockChapter.Count) ContinueLevel(index + 1); else Back(); return; }
            if (game.State == RunState.Paused)
            { if (index == 0) game.TogglePause(); else if (index == 1) OpenOptions(); else ReturnToMenu(); return; }
            if (index == 0) BeginIntro(); else if (index == 1) OpenLevels(); else if (index == 2) OpenOptions(); else Quit();
        }
        static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
        public void Draw(PixelSurface screen)
        {
            if (game.State == RunState.Title) DrawMenu(screen);
            else if (game.State == RunState.Intro) DrawIntro(screen);
        }
        void DrawMenu(PixelSurface s)
        {
            s.Clear(PixelArt.Hex("302b51"));
            for(int y=0;y<360;y+=24)for(int x=0;x<236;x+=24)if((x/24+y/24)%2==0)s.Rect(x,y,24,24,PixelArt.Hex("342e57"));
            s.Rect(0,333,236,27,OpeningArt.Deep);s.Rect(0,331,236,2,OpeningArt.Warm);
            if (HasSeenIntro) Art.AngryGod(s, new Rect(240, 0, 400, 360), ambientTime, game.ReducedMotion);
            else
            { Art.Ceiling(s, new Rect(240, 0, 400, 360), ambientTime, game.ReducedMotion); Eyelids(s, new Rect(240, 0, 400, 360), game.ReducedMotion ? .05f : MenuBlink(ambientTime)); }
            s.Rect(236, 0, 4, 360, OpeningArt.Deep); s.Rect(240, 0, 1, 360, OpeningArt.Warm);
            Logo(s);
            DrawChoices(s, false);
            if (Page == MenuPage.Levels && Selected < ClockChapter.Count)
                s.Text("BEST " + ClocksieGame.ChapterBestScore(Selected + 1).ToString("000000") + " / COINS " + ClocksieGame.ChapterBestCoins(Selected + 1), 16, 343, 1, OpeningArt.Warm);
            else if (Page == MenuPage.Main)
                s.Text("TOTAL " + ClocksieGame.SavedScore.ToString("000000") + " / COINS " + ClocksieGame.SavedCoins, 16, 343, 1, OpeningArt.Warm);
        }
        void Logo(PixelSurface s)
        {
            // A capital O first, an alarm second: its counter carries the hands, not a separate icon.
            s.Disc(49, 107, 20, OpeningArt.Rust); s.Disc(47, 104, 20, OpeningArt.Paper); s.Disc(47, 104, 13, OpeningArt.Night);
            s.Rect(29, 82, 11, 4, OpeningArt.Rust); s.Rect(55, 81, 10, 4, OpeningArt.Rust);
            float a = ambientTime * .7f;
            s.Line(V(47, 104), V(47 + Mathf.Sin(a) * 8, 104 - Mathf.Cos(a) * 8), OpeningArt.Paper, 2);
            s.Line(V(47, 104), V(54, 109), OpeningArt.Warm, 2); s.Disc(47, 104, 1, OpeningArt.Rust);
            LogoLetter(s, "o", 74, 91, 5); LogoLetter(s, "p", 104, 90, 5); LogoLetter(s, "s", 134, 88, 5);
            LogoLetter(s, "i", 164, 90, 5); LogoLetter(s, "e", 185, 92, 5);
            LogoLetter(s, "C", 28, 143, 5); LogoLetter(s, "l", 59, 149, 4); LogoLetter(s, "o", 75, 147, 4);
            LogoLetter(s, "c", 99, 149, 4); LogoLetter(s, "k", 123, 146, 4); LogoLetter(s, "s", 147, 148, 4);
            LogoLetter(s, "i", 171, 148, 4); LogoLetter(s, "e", 187, 146, 4);
        }
        static void LogoLetter(PixelSurface s, string letter, float x, float y, int size)
        { s.Text(letter, x + 2, y + 3, size, OpeningArt.Rust); s.Text(letter, x, y, size, OpeningArt.Paper); }
        public void DrawChoices(PixelSurface s, bool pause)
        {
            string[] names = Page == MenuPage.Options ? new[] { "BGM", "SFX", "BACK" }
                : Page == MenuPage.Levels ? new[] { "01 FIRST", "02 CRUEL", "03 STOLEN", "04 MALICE", "05 THRONE", "BACK" } : pause ? new[] { "RESUME", "OPTIONS", "MAIN MENU" } : CanQuit ? new[] { "START", "CONTINUE", "OPTIONS", "EXIT" } : new[] { "START", "CONTINUE", "OPTIONS" };
            for (int i = 0; i < names.Length; i++)
            {
                var area = ChoiceRect(i); bool selected = Selected == i, enabled = ChoiceEnabled(i);
                float h = hover[i]; var color = !enabled ? PixelArt.Hex("48505b") : Color.Lerp(OpeningArt.Dust, OpeningArt.Paper, h);
                if (selected && enabled) s.Text(">", area.x + 3 + Mathf.Round(Mathf.Sin(ambientTime * 5)), area.y + 3, 2, OpeningArt.Rust);
                s.Text(names[i], area.x + 23 + Mathf.Round(h * 3), area.y + 3, 2, color);
                if (Page == MenuPage.Options && i < 2)
                {
                    float value = SliderValue(i), x = area.x + 23, y = area.y + 22;
                    s.Rect(x, y, 143, 3, OpeningArt.Deep); s.Rect(x, y, 143 * value, 3, OpeningArt.Warm);
                    s.Rect(x + 141 * value - 2, y - 2, 4, 7, color);
                    s.Text(Mathf.RoundToInt(value * 100).ToString(), x + 143 - PixelSurface.TextWidth(Mathf.RoundToInt(value * 100).ToString()), area.y + 5, 1, OpeningArt.Dust);
                }
                else if (h > .03f && enabled) s.Rect(area.x + 24, area.y + (Page==MenuPage.Levels?19:23), PixelSurface.TextWidth(names[i], 2) * h, 1, OpeningArt.Rust);
                if (!enabled) { s.Rect(area.x + 158, area.y + 8, 8, 7, color); s.Line(V(area.x + 160, area.y + 8), V(area.x + 160, area.y + 4), color); s.Line(V(area.x + 160, area.y + 4), V(area.x + 164, area.y + 4), color); s.Line(V(area.x + 164, area.y + 4), V(area.x + 164, area.y + 8), color); }
            }
        }
        static float MenuBlink(float time)
        {
            if (time < 1.1f) return 1 - OpeningArt.EaseOut(time / 1.1f);
            float t = (time - 1.1f) % 6.2f;
            if (t < 4.9f) return .04f + Mathf.Sin(t * 1.5f) * .025f;
            if (t < 5.15f) return Mathf.InverseLerp(4.9f, 5.15f, t);
            if (t < 5.5f) return 1 - Mathf.InverseLerp(5.15f, 5.5f, t);
            if (t < 5.7f) return Mathf.InverseLerp(5.5f, 5.7f, t) * .85f;
            return (1 - Mathf.InverseLerp(5.7f, 6.2f, t)) * .85f;
        }
        static void Eyelids(PixelSurface s, Rect view, float closed)
        {
            var previous = s.Clip; s.Clip = new RectInt((int)view.x, (int)view.y, (int)view.width, (int)view.height);
            for (float x = 0; x < view.width; x += 4)
            {
                float edge = Mathf.Pow((x - view.width / 2) / (view.width / 2), 2);
                float h = Mathf.Clamp01(closed) * view.height * .52f + edge * 12;
                s.Rect(view.x + x, view.y, 4, h, Color.black); s.Rect(view.x + x, view.yMax - h, 4, h, Color.black);
            }
            s.Clip = previous;
        }
        void DrawIntro(PixelSurface s)
        {
            s.Clear(OpeningArt.Night); float t = IntroTime;
            if (t < 2.2f)
            {
                Art.Ceiling(s, new Rect(0, 0, 640, 360), t, game.ReducedMotion);
                float close = t < .4f ? 1 - t / .4f : t < .9f ? 0 : t < 1.15f ? (t - .9f) / .25f : t < 1.6f ? 1 - (t - 1.15f) / .45f : 0;
                if (!game.ReducedMotion) Eyelids(s, new Rect(0, 0, 640, 360), close);
            }
            else
            {
                CameraPose(t, out var center, out float zoom);
                if (!game.ReducedMotion && t >= 10.42f && t < 10.9f) center += V(Mathf.Sin(t * 121), Mathf.Cos(t * 97)) * (10.9f - t) * 3;
                Art.Room(s, center, zoom, t, game.ReducedMotion);
                if (Shot == IntroShot.Impact) Impact(s, t - 10.42f);
                if (Shot == IntroShot.Threat) Dialogue(s, t - 17);
                if (Shot == IntroShot.Shock && !game.ReducedMotion)
                {
                    float punch = Mathf.Clamp01(1 - (t - ShockAt) / .35f);
                    for (int i = 0; i < 16; i++) { float a = i * Mathf.PI / 8; var direction = V(Mathf.Cos(a), Mathf.Sin(a)); s.Line(V(320, 180) + direction * (200 - punch * 42), V(320, 180) + direction * 420, OpeningArt.Alpha(OpeningArt.Night, punch), 3); }
                }
            }
            s.Rect(0, 0, 640, 18, Color.black); s.Rect(0, 342, 640, 18, Color.black);
            if (t >= FadeAt) s.Rect(0, 0, 640, 360, OpeningArt.Alpha(Color.black, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(FadeAt, FadeAt + .8f, t))));
            if (skipHold > .15f) { s.Text("SKIP", 592, 26, 1, OpeningArt.Paper); s.Rect(587, 38, 35 * Mathf.Clamp01(skipHold / 1.15f), 2, OpeningArt.Warm); }
        }
        static void CameraPose(float t, out Vector2 center, out float zoom)
        {
            center = V(320, 180); zoom = 1;
            if (t < 5) { float a = OpeningArt.EaseOut(Mathf.InverseLerp(2.2f, 5, t)); center = Vector2.Lerp(V(310, 80), V(320, 180), a); zoom = Mathf.Lerp(2.7f, 1, a); }
            else if (t < 7.25f) { float a = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(5, 6.8f, t)); center = Vector2.Lerp(V(185, 232), V(238, 228), a); zoom = 2.35f; }
            else if (t < 10.42f) { center = V(297, 227); zoom = 1.5f; }
            else if (t < 13.3f) { center = V(390, 303); zoom = Mathf.Lerp(3, 3.8f, Mathf.InverseLerp(10.56f, 13.3f, t)); }
            else if (t < 15.4f) { float a = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(13.3f, 15.4f, t)); center = Vector2.Lerp(V(390, 303), V(523, 147), a); zoom = Mathf.Lerp(3.8f, 1.7f, OpeningArt.EaseOut(a)); }
            else if (t < ShockAt) { center = V(523, 147); zoom = 1.7f; }
            else { float a = OpeningArt.EaseOut(Mathf.InverseLerp(ShockAt, ShockAt + .3f, t)); center = Vector2.Lerp(V(523, 147), V(315, 213), a); zoom = Mathf.Lerp(1.7f, 4.2f, a); }
        }
        void Impact(PixelSurface s, float time)
        {
            if (game.ReducedMotion) { s.Rect(0, 0, 640, 360, OpeningArt.Alpha(OpeningArt.Rust, .18f)); return; }
            if (time >= .16f) { s.Rect(0, 0, 640, 360, OpeningArt.Alpha(OpeningArt.Rust, (1 - Mathf.InverseLerp(.16f, .28f, time)) * .35f)); return; }
            bool light = time < .065f;
            s.Clear(light ? OpeningArt.Paper : OpeningArt.Night);
            Color ink = light ? OpeningArt.Night : OpeningArt.Rust;
            s.Disc(320, 175, 34, ink); s.Disc(320, 175, 23, light ? OpeningArt.Paper : OpeningArt.Night);
            for (int i = 0; i < 14; i++)
            { float a = i * 2.39996f; var d = V(Mathf.Cos(a), Mathf.Sin(a)); s.Line(V(320, 175) + d * 53, V(320, 175) + d * (95 + i % 3 * 20), ink, i % 3 + 1); }
            s.Text("KRK!", 320, 252, 5, ink, true);
        }
        static readonly string[] introLines = { "I am the God of Time.", "You killed my child.", "Find me at my throne.", "Or stay frozen in time. Forever." };
        static void IntroLine(float time, out string text, out int count)
        {
            int phrase = Mathf.Clamp(Mathf.FloorToInt(time / 2.7f), 0, 3);
            text = introLines[phrase]; count = FilmCaption.Count(text, time - phrase * 2.7f);
        }
        static void Dialogue(PixelSurface s, float time)
        {
            IntroLine(time, out string text, out int count);
            FilmCaption.Draw(s, "TIME", text, count);
        }
        void OnDestroy() { audioCues?.Dispose(); }
    }
}

