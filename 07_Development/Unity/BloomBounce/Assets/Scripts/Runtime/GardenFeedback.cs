using System;
using System.Collections.Generic;
using System.Linq;
using BloomBounce.Core;
using UnityEngine;

namespace BloomBounce
{
    public enum GardenCue { Bloom, Jump, Land, Water, Drift, Stone, Lily, Home, Complete, Ui, Undo, Unavailable, HoneyOpen }
    // Bundled CC0 music/effects with independent character voices. No network at runtime.
    public sealed class GardenFeedback : IDisposable
    {
        const int Rate = 22050;
        readonly GameObject holder;
        readonly AudioSource music, voice;
        readonly AudioSource[] effects;
        readonly Dictionary<GardenCue, AudioClip> clips = new Dictionary<GardenCue, AudioClip>();
        readonly Dictionary<GardenCue, float> nextCue = new Dictionary<GardenCue, float>();
        readonly AudioClip tune, pipHappy, noriHappy, mallowHappy, concerned;
        public const float MusicGain = .045f;
        SaveData settings;
        bool paused;
        float duckUntil;
        int nextEffect;
        public bool MusicPlaying => music != null && music.isPlaying;
        public bool VoicePlaying => voice != null && voice.isPlaying;
        public bool EffectsPlaying => effects.Any(s => s != null && s.isPlaying);
        public float CurrentMusicVolume => music.volume;
        public event Action<GardenCue> CuePlayed;

        public GardenFeedback(Transform parent, AudioSource primaryEffects)
        {
            holder = new GameObject("Garden feedback"); holder.transform.SetParent(parent, false);
            music = holder.AddComponent<AudioSource>(); music.playOnAwake = false; music.loop = true;
            music.volume = 0; music.priority = 180;
            voice = holder.AddComponent<AudioSource>(); voice.playOnAwake = false; voice.volume = .65f;
            effects = new[] { primaryEffects, holder.AddComponent<AudioSource>() };
            foreach (var effect in effects) { effect.playOnAwake = false; effect.spatialBlend = 0; effect.loop = false; }
            tune = Load("garden-music"); music.clip = tune;
            foreach (GardenCue cue in Enum.GetValues(typeof(GardenCue)))
                clips[cue] = Load(cue == GardenCue.HoneyOpen ? "ui" : cue == GardenCue.Drift || cue == GardenCue.Lily ? "water" : cue.ToString().ToLowerInvariant());
            pipHappy = Chatter("Pip · wee oo!", 330, true);
            noriHappy = Chatter("Nori · woo hoo!", 265, true);
            mallowHappy = Chatter("Mallow · peep oo!", 390, true);
            concerned = Chatter("A little oops", 260, false);
        }
        public void Apply(SaveData data)
        {
            settings = data;
            if (data.music && !paused) { if (!music.isPlaying) { if (music.timeSamples > 0) music.UnPause(); else music.Play(); } }
            else { music.Pause(); music.volume = 0; }
            if (!data.voice) voice.Stop();
            if (!data.sound) StopEffects();
        }
        static AudioClip Load(string name)
        {
            var clip = Resources.Load<AudioClip>("Audio/" + name);
            if (clip == null) throw new InvalidOperationException("Missing garden audio: " + name);
            return clip;
        }
        public void Tick(float delta)
        {
            float target = !paused && settings != null && settings.music ? MusicGain * (Time.unscaledTime < duckUntil ? .55f : 1) : 0;
            music.volume = Mathf.MoveTowards(music.volume, target, delta * (target < music.volume ? .18f : .04f));
        }
        public bool Play(GardenCue cue)
        {
            if (paused || settings == null || !settings.sound) return false;
            float now = Time.unscaledTime;
            if (nextCue.TryGetValue(cue, out var next) && now < next) return false;
            nextCue[cue] = now + (cue == GardenCue.Unavailable ? .45f : .075f);
            var channel = effects.FirstOrDefault(s => !s.isPlaying);
            if (channel == null && cue == GardenCue.Land) return false;
            // Let the full one-second blossom sparkle finish beneath movement cues.
            channel = channel ?? effects.FirstOrDefault(s => s.clip != clips[GardenCue.Bloom]) ?? effects[nextEffect++ % effects.Length];
            channel.Stop(); channel.clip = clips[cue];
            channel.pitch = cue == GardenCue.HoneyOpen ? .8f : cue == GardenCue.Drift ? .82f : cue == GardenCue.Lily ? .9f : 1;
            channel.volume = Gain(cue); channel.Play();
            duckUntil = Mathf.Max(duckUntil, now + .55f);
            CuePlayed?.Invoke(cue); return true;
        }
        public static float Gain(GardenCue cue)
        {
            switch (cue)
            {
                case GardenCue.Bloom: return .24f;
                case GardenCue.Jump: return .30f;
                case GardenCue.Land: return .12f;
                case GardenCue.Water: return .23f;
                case GardenCue.Drift: case GardenCue.Lily: case GardenCue.Stone: return .14f;
                case GardenCue.Home: return .25f;
                case GardenCue.Complete: return .30f;
                case GardenCue.Ui: case GardenCue.Undo: return .16f;
                default: return .12f;
            }
        }
        public void StopEffects() { foreach (var channel in effects) channel.Stop(); }
        public void CancelTurnSounds() { StopEffects(); voice.Stop(); }
        public void SetPaused(bool value)
        {
            paused = value;
            if (value) { music.Pause(); music.volume = 0; voice.Stop(); StopEffects(); }
            else if (settings != null) Apply(settings);
        }
        public bool React(bool happy, string friend = "Pip")
        {
            if (paused || settings == null || !settings.voice) return false;
            voice.Stop(); voice.PlayOneShot(happy ? (friend == "Mallow" ? mallowHappy : friend == "Nori" ? noriHappy : pipHappy) : concerned);
            duckUntil = Time.unscaledTime + .8f;
            return true;
        }
        public void Vibrate()
        {
            if (paused || settings == null || !settings.vibration) return;
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator"))
                {
                    if (vibrator == null || !vibrator.Call<bool>("hasVibrator")) return;
                    using (var effectClass = new AndroidJavaClass("android.os.VibrationEffect"))
                    using (var effect = effectClass.CallStatic<AndroidJavaObject>("createOneShot", 18L, 70))
                        vibrator.Call("vibrate", effect);
                }
            }
            catch (AndroidJavaException) { /* A phone without haptic support stays silent. */ }
#elif UNITY_IOS && !UNITY_EDITOR
            Handheld.Vibrate();
#endif
        }
        static AudioClip Clip(string name, float[] samples)
        {
            var clip = AudioClip.Create(name, samples.Length, 1, Rate, false); clip.SetData(samples, 0); return clip;
        }
        static AudioClip Chatter(string name, float pitch, bool happy)
        {
            var samples = new float[(int)(Rate * .62f)]; double phase = 0;
            for (int i = 0; i < samples.Length; i++)
            {
                float t = i / (float)Rate, local = t < .27f ? t : t - .31f;
                if (local < 0 || local > .25f) continue;
                float u = local / .25f;
                float hz = pitch * (happy ? 1 + .27f * Mathf.Sin(u * Mathf.PI) + (t > .3f ? .16f : 0) : 1.15f - u * .28f);
                phase += hz / Rate;
                float sample = 0, vowel = t < .27f ? 900 : 600;
                for (int harmonic = 1; harmonic <= 9; harmonic++)
                {
                    float frequency = hz * harmonic;
                    float formant = Mathf.Exp(-Mathf.Pow((frequency - vowel) / 450f, 2)) + .25f * Mathf.Exp(-Mathf.Pow((frequency - 1800) / 700f, 2));
                    sample += Mathf.Sin((float)(2 * Math.PI * harmonic * phase)) * (formant + .1f) / harmonic;
                }
                samples[i] = sample * .12f * Mathf.Sin(Mathf.PI * u) * Mathf.Sin(Mathf.PI * u);
            }
            return Clip(name, samples);
        }
        public void Dispose()
        {
            if (holder != null) { holder.SetActive(false); UnityEngine.Object.Destroy(holder); }
            StopEffects();
            foreach (var clip in new[] { pipHappy, noriHappy, mallowHappy, concerned }) if (clip != null) UnityEngine.Object.Destroy(clip);
        }
    }
}
