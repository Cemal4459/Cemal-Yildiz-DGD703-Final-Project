using System.Collections.Generic;
using UnityEngine;

// Small synthesized sound set. Every effect is generated in code, so the project needs no audio files.
public static class Sfx
{
    private const int Rate = 22050;
    private static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    private static AudioSource[] pool;
    private static int next;

    private static void Ensure()
    {
        if (pool != null && pool[0]) return;
        var go = new GameObject("Sfx");
        Object.DontDestroyOnLoad(go);
        pool = new AudioSource[8];
        for (int i = 0; i < pool.Length; i++)
        {
            pool[i] = go.AddComponent<AudioSource>();
            pool[i].playOnAwake = false;
        }
        clips.Clear();
        clips["click"] = Tone("click", 760, 520, .07f, .26f);
        clips["hover"] = Tone("hover", 980, 1120, .035f, .12f);
        clips["hop"] = Tone("hop", 310, 560, .16f, .24f);
        clips["land"] = Tone("land", 190, 80, .13f, .32f, .22f);
        clips["flip"] = Tone("flip", 520, 830, .27f, .24f);
        clips["error"] = Tone("error", 210, 120, .2f, .2f, .1f, true);
        clips["undo"] = Tone("undo", 620, 300, .15f, .2f);
        clips["hint"] = Tone("hint", 700, 1000, .22f, .2f);
        clips["star"] = Tone("star", 880, 1320, .3f, .22f);
        clips["pop"] = Tone("pop", 500, 900, .09f, .22f);
        clips["whoosh"] = Tone("whoosh", 200, 900, .25f, .08f, .8f);
        clips["lose"] = Tone("lose", 420, 140, .55f, .24f);
        clips["finish"] = Arpeggio("finish", new[] { 523f, 659f, 784f, 1047f }, .12f);
    }

    public static void Play(string name, float pitch = 1f, float volume = 1f)
    {
        Ensure();
        if (!clips.TryGetValue(name, out var clip)) return;
        var source = pool[next++ % pool.Length];
        source.pitch = pitch;
        source.PlayOneShot(clip, volume);
    }

    private static AudioClip Tone(string name, float start, float end, float seconds, float volume, float noise = 0f, bool square = false)
    {
        float[] samples = new float[Mathf.CeilToInt(seconds * Rate)];
        double phase = 0;
        var rng = new System.Random(name.GetHashCode());
        for (int i = 0; i < samples.Length; i++)
        {
            float t = i / (float)samples.Length;
            phase += 2 * System.Math.PI * Mathf.Lerp(start, end, t) / Rate;
            float wave = (float)System.Math.Sin(phase);
            if (square) wave = Mathf.Sign(wave) * 0.6f;
            wave += noise * (float)(rng.NextDouble() * 2 - 1);
            float envelope = Mathf.Min(1f, t * 25f) * (1f - t) * (1f - t);
            samples[i] = wave * envelope * volume;
        }
        return Make(name, samples);
    }

    private static AudioClip Arpeggio(string name, float[] notes, float noteSeconds)
    {
        int per = Mathf.CeilToInt(noteSeconds * Rate);
        float[] samples = new float[per * notes.Length + Rate / 4];
        for (int n = 0; n < notes.Length; n++)
        {
            double phase = 0;
            for (int i = 0; i < per + Rate / 4 && n * per + i < samples.Length; i++)
            {
                float t = i / (float)(per + Rate / 4);
                phase += 2 * System.Math.PI * notes[n] / Rate;
                float envelope = Mathf.Min(1f, i / 200f) * (1f - t) * (1f - t);
                samples[n * per + i] += (float)System.Math.Sin(phase) * envelope * .2f;
            }
        }
        return Make(name, samples);
    }

    private static AudioClip Make(string name, float[] samples)
    {
        var clip = AudioClip.Create(name, samples.Length, 1, Rate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
