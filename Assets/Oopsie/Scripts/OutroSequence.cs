using UnityEngine;
using UnityEngine.InputSystem;

namespace OopsieClocksie
{
    public sealed class OutroSequence : MonoBehaviour
    {
        public const float FallStart = 43.1f, FallEnd = 50.1f, Duration = 62;
        public float FilmTime { get; private set; }
        public int DeathCount { get; private set; }
        public bool Finished => FilmTime >= Duration;
        ClocksieGame game;
        OutroArt art;
        OpeningAudio audio;
        bool revealLine;
        readonly struct Line
        {
            public readonly float start, end;
            public readonly string who, text;
            public Line(float start, float end, string who, string text) { this.start = start; this.end = end; this.who = who; this.text = text; }
        }
        Line[] lines;
        void Awake() { game = GetComponent<ClocksieGame>(); art = new OutroArt(); audio = new OpeningAudio(gameObject); }
        public void Begin(int deaths)
        {
            FilmTime = 0; DeathCount = deaths; revealLine = false; audio.Stop();
            lines = new[]
            {
                new Line(2.6f,5.5f,"TIME", "There he is. My most punctual corpse."),
                new Line(5.5f,8.4f,"TIME", "Nice little walk? You're welcome."),
                new Line(11.5f,15,"TIME", "About my boy. The alarm you flattened."),
                new Line(15,18,"TIME", "He's in Hell. Death runs the place."),
                new Line(18,21,"TIME", "I can't go in. Family rules. Very boring."),
                new Line(21,24.5f,"TIME", "Bring him back. I lift the curse.\nWe call it even."),
                new Line(24.5f,27.3f,"YOU", "Wait. That was the job?"),
                new Line(27.3f,31.5f,"YOU", "You could've told me BEFORE all this\njumping and dodging death traps!"),
                new Line(33.2f,36,"TIME", "Could have. Didn't want to."),
                new Line(36,39.5f,"TIME", "You died " + deaths + " times getting here.\nI was having a great afternoon."),
                new Line(53.2f,56,"DEATH", "Clock sent you, didn't he?"),
            };
        }
        void Update()
        {
            if (game.State != RunState.Outro) return;
            audio.Update(false, game.Muted, game.SfxVolume);
            var k = Keyboard.current; var pad = Gamepad.current;
            if ((k != null && k.escapeKey.wasPressedThisFrame) || (pad != null && pad.buttonEast.wasPressedThisFrame)) { game.Opening.ReturnToMenu(); return; }
            if (Finished)
            {
                if (k != null && k.rKey.wasPressedThisFrame) Begin(DeathCount);
                if ((k != null && k.enterKey.wasPressedThisFrame) || (pad != null && pad.buttonSouth.wasPressedThisFrame)) game.Opening.ReturnToMenu();
                return;
            }
            float previous = FilmTime;
            FilmTime = Mathf.Min(Duration, FilmTime + Time.unscaledDeltaTime);
            var line = CurrentLine();
            if (line.HasValue)
            {
                int count = Mathf.FloorToInt((FilmTime - line.Value.start) * 28);
                audio.Speech(line.Value.text, revealLine ? line.Value.text.Length : count, line.Value.who == "DEATH" ? "demon" : "voice");
                bool next = (k != null && (k.enterKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame)) || (pad != null && pad.buttonSouth.wasPressedThisFrame);
                if (next)
                {
                    if (!revealLine && count < line.Value.text.Length) revealLine = true;
                    else { FilmTime = line.Value.end; revealLine = false; }
                }
            }
            if (!line.HasValue) audio.Speech(null, 0);
            foreach (var l in lines) if (previous < l.start && FilmTime >= l.start) revealLine = false;
            Cue(previous, 2.25f, "sit"); Cue(previous, 8.4f, "shock"); Cue(previous, 31.5f, "laugh");
            Cue(previous, 39.85f, "swing"); Cue(previous, 40.72f, "freeze"); Cue(previous, 41.48f, "impact");
            Cue(previous, 42.55f, "glass"); Cue(previous, FallStart, "wind"); Cue(previous, FallEnd, "thud");
            Cue(previous, 56, "shock"); Cue(previous, 59, "impact");
        }
        void Cue(float previous, float at, string name) { if (previous < at && FilmTime >= at) audio.Cue(name); }
        Line? CurrentLine() { if (lines != null) foreach (var line in lines) if (FilmTime >= line.start && FilmTime < line.end) return line; return null; }
        public void Draw(PixelSurface s)
        {
            art.Draw(s, FilmTime);
            var line = CurrentLine();
            if (line.HasValue)
            {
                var value = line.Value;
                int letters = revealLine ? value.text.Length : Mathf.Clamp(Mathf.FloorToInt((FilmTime - value.start) * 28), 0, value.text.Length);
                FilmCaption.Draw(s, value.who, value.text, letters);
            }
            if (FilmTime < .45f) s.Rect(0, 0, 640, 360, OpeningArt.Alpha(Color.black, 1 - FilmTime / .45f));
            if (Finished)
            {
                s.Text("R: REPLAY  /  ENTER: MENU", 320, 334, 1, OpeningArt.Paper, true);
            }
        }
        public void Replay() => Begin(DeathCount);
        public void Stop() { audio?.Stop(); }
        void OnDestroy() { audio?.Dispose(); }
    }
}
