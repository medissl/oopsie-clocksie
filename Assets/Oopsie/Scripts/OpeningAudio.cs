using System;
using System.Collections.Generic;
using UnityEngine;

namespace OopsieClocksie
{
    // Short original synthesized cues, synchronized to action rather than background music.
    public sealed class OpeningAudio : IDisposable
    {
        readonly AudioSource alarm, effects, speech;
        string spokenText;
        int spokenCount;
        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        public OpeningAudio(GameObject owner)
        {
            alarm = owner.AddComponent<AudioSource>(); alarm.loop = true; alarm.volume = .12f;
            effects = owner.AddComponent<AudioSource>(); effects.volume = .28f;
            speech = owner.AddComponent<AudioSource>(); speech.volume = .28f;
            clips["alarm"] = Generate("Alarm bells", 1.12f, (t, n) =>
            {
                float beat = t % .28f; if (beat > .13f) return 0;
                float envelope = Mathf.Exp(-beat * 18) * Mathf.Min(beat * 400, 1);
                return (Mathf.Sin(t * 880 * Mathf.PI * 2) + .55f * Mathf.Sin(t * 1423 * Mathf.PI * 2)) * envelope * .5f;
            });
            clips["blink"] = Generate("Heavy eyelids", .2f, (t, n) => n * Mathf.Sin(t / .2f * Mathf.PI) * .09f);
            clips["sit"] = Generate("Bedspring protest", .24f, (t, n) => Mathf.Sin(t * (310 - t * 650) * Mathf.PI * 2) * Mathf.Exp(-t * 13) * .4f + n * Mathf.Exp(-t * 30) * .2f);
            clips["grab"] = Generate("Clock picked up", .08f, (t, n) => Mathf.Sin(t * 3300) * Mathf.Exp(-t * 60) * .3f);
            clips["swing"] = Generate("Angry swing", .28f, (t, n) => n * Mathf.Pow(t / .28f, 2) * .48f);
            clips["impact"] = Generate("Alarm clock tragedy", .62f, (t, n) =>
                Mathf.Sin(t * (78 - t * 40) * Mathf.PI * 2) * Mathf.Exp(-t * 11) * .85f + n * Mathf.Exp(-t * 28) * .6f);
            clips["glass"] = Generate("Slow glass and spring", 1.3f, (t, n) =>
                (Mathf.Sin(t * 7100) + Mathf.Sin(t * 11050) * .4f) * Mathf.Exp(-t * 4) * .18f + n * Mathf.Exp(-t * 16) * .12f);
            clips["god"] = Generate("Extremely disproportionate entrance", 2.8f, (t, n) =>
                (Mathf.Sin(t * 110 * Mathf.PI * 2) + Mathf.Sin(t * 146.83f * Mathf.PI * 2) * .55f + Mathf.Sin(t * 220 * Mathf.PI * 2) * .25f) * Mathf.Sin(Mathf.Min(1, t / .4f) * Mathf.PI / 2) * Mathf.Exp(-t * 1.5f) * .35f);
            clips["voice"] = Generate("Divine indignation", .075f, (t, n) => Mathf.Sign(Mathf.Sin(t * 127 * Mathf.PI * 2)) * Mathf.Sin(t / .075f * Mathf.PI) * .065f);
            clips["shock"] = Generate("The realization", .6f, (t, n) =>
                (Mathf.Sin(t * 1047 * Mathf.PI * 2) + .5f * Mathf.Sin(t * 1109 * Mathf.PI * 2)) * Mathf.Exp(-t * 8) * .24f);
            clips["select"] = Generate("Menu tick", .035f, (t, n) => Mathf.Sin(t * 2500) * Mathf.Exp(-t * 75) * .2f);
            clips["click"] = Generate("Menu confirm", .075f, (t, n) => (Mathf.Sin(t * 4400) + .4f * Mathf.Sin(t * 6600)) * Mathf.Exp(-t * 45) * .24f);
            clips["laugh"] = Generate("A very smug little laugh", .6f, (t,n) => Mathf.Sign(Mathf.Sin(t*(t<.2f?240:t<.4f?195:160)*Mathf.PI*2))*Mathf.Sin((t%.2f)/.2f*Mathf.PI)*.12f);
            clips["freeze"] = Generate("A stolen second", .5f, (t,n) => (Mathf.Sin(t*6200)+Mathf.Sin(t*10200)*.5f)*Mathf.Exp(-t*8)*.18f);
            clips["thud"] = Generate("Hell arrival", .8f, (t,n) => (Mathf.Sin(t*(72-t*40)*Mathf.PI*2)*.85f+n*.4f)*Mathf.Exp(-t*12)*Mathf.Min(1,t*350));
            clips["wind"] = Generate("Seven seconds down", 7, (t,n) => (n*.32f+Mathf.Sin(t*95)*.08f)*Mathf.Min(1,t*2)*(.2f+t/10)*Mathf.Min(1,(7-t)*8));
            clips["demon"] = Generate("Death has a desk job", .085f, (t,n) => Mathf.Sign(Mathf.Sin(t*78*Mathf.PI*2))*Mathf.Sin(t/.085f*Mathf.PI)*.09f);
            alarm.clip = clips["alarm"];
        }
        public void Update(bool ringing, bool muted, float volume)
        {
            speech.mute = muted; speech.volume = .28f * volume;
            alarm.mute = muted; effects.mute = muted; alarm.volume = .12f * volume; effects.volume = .28f * volume;
            if (ringing && !alarm.isPlaying) alarm.Play();
            if (!ringing && alarm.isPlaying) alarm.Stop();
        }
        public void Cue(string name) { if (clips.TryGetValue(name, out var clip)) effects.PlayOneShot(clip); }
        public void Speech(string text, int count, string cue = "voice")
        {
            if (text != spokenText) { speech.Stop(); spokenText = text; spokenCount = 0; }
            if (string.IsNullOrEmpty(text) || count >= text.Length) { speech.Stop(); spokenCount = count; return; }
            if (count > spokenCount && count / 3 != spokenCount / 3 && !char.IsWhiteSpace(text[count - 1]))
            { speech.clip = clips[cue]; speech.Play(); }
            spokenCount = count;
        }
        public void Stop() { speech?.Stop(); spokenText = null; spokenCount = 0; if (alarm != null) alarm.Stop(); if (effects != null) effects.Stop(); }
        static AudioClip Generate(string name, float length, Func<float, float, float> sample)
        {
            const int rate = 22050; var data = new float[Mathf.RoundToInt(length * rate)]; uint state = 1481;
            for (int i = 0; i < data.Length; i++) { state = state * 1664525 + 1013904223; float noise = (state >> 8) / 8388607f - 1; data[i] = Mathf.Clamp(sample((float)i / rate, noise), -1, 1); }
            var clip = AudioClip.Create(name, data.Length, 1, rate, false); clip.SetData(data, 0); return clip;
        }
        public void Dispose() { Stop(); foreach (var clip in clips.Values) UnityEngine.Object.Destroy(clip); UnityEngine.Object.Destroy(alarm); UnityEngine.Object.Destroy(effects); UnityEngine.Object.Destroy(speech); }
    }
}
