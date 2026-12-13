using UnityEngine;

namespace OopsieClocksie
{
    public sealed class GameMusic
    {
        readonly AudioSource source;
        readonly AudioClip loop;
        public GameMusic(GameObject owner)
        {
            const int rate = 22050; const float step = .25f;
            int[] melody = { 72, 0, 76, 79, 76, 0, 74, 71, 69, 0, 72, 76, 74, 72, 71, 0, 65, 0, 69, 72, 71, 69, 67, 0, 67, 71, 74, 79, 74, 71, 69, 71 };
            int[] bass = { 48, 45, 41, 43 }; int[] arpeggio = { 0, 7, 12, 7 };
            var samples = new float[rate * 8]; uint noise = 9281;
            for (int i = 0; i < samples.Length; i++)
            {
                float t = (float)i / rate; int note = (int)(t / step); float age = t % step;
                float envelope = Mathf.Min(1, age / .008f) * Mathf.Exp(-age * 9);
                float lead = melody[note] == 0 ? 0 : Triangle(age * Frequency(melody[note])) * envelope * .16f;
                float low = Triangle(t * Frequency(bass[note / 8])) * .11f;
                float arp = Mathf.Sin(age * Frequency(bass[note / 8] + 24 + arpeggio[note % 4]) * Mathf.PI * 2) * envelope * .035f;
                noise = noise * 1664525 + 1013904223;
                float hat = ((noise >> 8) / 8388607f - 1) * Mathf.Exp(-age * 95) * .018f;
                samples[i] = (lead + low + arp + hat) * Mathf.Min(1, t * 50) * Mathf.Min(1, (8 - t) * 50);
            }
            loop = AudioClip.Create("Original clockwork chiptune", samples.Length, 1, rate, false); loop.SetData(samples, 0);
            source = owner.AddComponent<AudioSource>(); source.loop = true; source.clip = loop; source.volume = 0; source.Play();
        }
        static float Frequency(int midi) => 440 * Mathf.Pow(2, (midi - 69) / 12f);
        static float Triangle(float phase) => 2 * Mathf.Abs(2 * (phase - Mathf.Floor(phase)) - 1) - 1;
        public void Tick(ClocksieGame game)
        {
            float duck = game.State == RunState.Outro ? .05f : game.State == RunState.Dead ? .13f : game.State == RunState.Intro ? .28f : game.State == RunState.Title ? .65f : 1;
            source.volume = Mathf.Lerp(source.volume, game.Muted ? 0 : game.BgmVolume * .18f * duck, 1 - Mathf.Exp(-10 * Time.unscaledDeltaTime));
        }
        public void Dispose() { if (source != null) Object.Destroy(source); if (loop != null) Object.Destroy(loop); }
    }
}
