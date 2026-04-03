using UnityEngine;

namespace IronDome.Audio
{
    public static class SyntheticSoundGenerator
    {
        private const int SampleRate = 22050;

        /// <summary>
        /// Generates a distinctive two-tone alert chord.
        /// Pattern: HIGH-LOW-HIGH (three punchy beeps, each a two-note chord).
        /// Designed to feel urgent without resembling any real-world emergency signal.
        /// </summary>
        public static AudioClip GenerateAlertTone()
        {
            // Two alternating pitch pairs to create urgency and variety
            float[] freqA = { 780f, 520f, 780f }; // high / low / high per beep
            float[] freqB = { 975f, 650f, 975f }; // harmony a perfect fifth above

            float beepDuration = 0.22f;
            float gapDuration  = 0.12f;
            int   beepCount    = 3;
            float totalDuration = beepCount * beepDuration + (beepCount - 1) * gapDuration;
            int   sampleCount   = Mathf.CeilToInt(totalDuration * SampleRate);
            var   samples       = new float[sampleCount];

            for (int beep = 0; beep < beepCount; beep++)
            {
                float beepStart = beep * (beepDuration + gapDuration);
                int   startSmp  = Mathf.FloorToInt(beepStart * SampleRate);
                int   endSmp    = Mathf.Min(startSmp + Mathf.FloorToInt(beepDuration * SampleRate), sampleCount);
                int   beepLen   = endSmp - startSmp;

                float fA = freqA[beep];
                float fB = freqB[beep];

                for (int i = startSmp; i < endSmp; i++)
                {
                    float t      = (float)(i - startSmp) / SampleRate;
                    float localT = (float)(i - startSmp) / beepLen;

                    // Asymmetric envelope: fast attack (5 ms), slow exponential release
                    float attack  = Mathf.Min(1f, localT / 0.05f);
                    float release = Mathf.Exp(-localT * 4.5f);
                    float env     = attack * release;

                    // Two-note chord; blend 60 / 40
                    float tone = Mathf.Sin(2f * Mathf.PI * fA * t) * 0.6f
                               + Mathf.Sin(2f * Mathf.PI * fB * t) * 0.4f;

                    // Slight soft-clip to add punch without hard distortion
                    float raw = tone * env * 0.75f;
                    samples[i] = raw / (1f + Mathf.Abs(raw) * 0.35f);
                }
            }

            var clip = AudioClip.Create("SynthAlertTone", sampleCount, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        public static AudioClip GenerateExplosionBurst()
        {
            float duration = 0.4f;
            int sampleCount = Mathf.CeilToInt(duration * SampleRate);
            var samples = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleCount;
                float noise = Random.Range(-1f, 1f);
                float lowNoise = Mathf.Sin(2f * Mathf.PI * 80f * t / duration) * 0.5f;
                float envelope = Mathf.Exp(-t * 8f);
                samples[i] = (noise * 0.6f + lowNoise) * envelope * 0.7f;
            }

            var clip = AudioClip.Create("SynthExplosion", sampleCount, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        public static AudioClip GenerateLargeExplosion()
        {
            float duration = 0.8f;
            int sampleCount = Mathf.CeilToInt(duration * SampleRate);
            var samples = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleCount;
                float noise = Random.Range(-1f, 1f);
                float bass = Mathf.Sin(2f * Mathf.PI * 45f * t / duration) * 0.7f;
                float midRumble = Mathf.Sin(2f * Mathf.PI * 120f * t / duration) * 0.3f;
                float envelope = Mathf.Exp(-t * 5f);
                samples[i] = (noise * 0.4f + bass + midRumble) * envelope * 0.8f;
            }

            var clip = AudioClip.Create("SynthLargeExplosion", sampleCount, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        public static AudioClip GenerateLaunchWhoosh()
        {
            float duration = 0.5f;
            int sampleCount = Mathf.CeilToInt(duration * SampleRate);
            var samples = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleCount;
                float freq = Mathf.Lerp(200f, 800f, t);
                float sweep = Mathf.Sin(2f * Mathf.PI * freq * t / duration) * 0.4f;
                float noise = Random.Range(-1f, 1f) * 0.3f;
                float envelope = Mathf.Sin(t * Mathf.PI);
                samples[i] = (sweep + noise) * envelope * 0.5f;
            }

            var clip = AudioClip.Create("SynthLaunchWhoosh", sampleCount, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        public static AudioClip GenerateScoreTick()
        {
            float duration = 0.06f;
            int sampleCount = Mathf.CeilToInt(duration * SampleRate);
            var samples = new float[sampleCount];

            float freq = 880f;
            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleCount;
                float envelope = 1f - t;
                samples[i] = Mathf.Sin(2f * Mathf.PI * freq * t / duration) * envelope * 0.4f;
            }

            var clip = AudioClip.Create("SynthScoreTick", sampleCount, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        public static AudioClip GenerateNewHighScore()
        {
            float duration = 0.6f;
            int sampleCount = Mathf.CeilToInt(duration * SampleRate);
            var samples = new float[sampleCount];

            float[] notes = { 523f, 659f, 784f, 1047f };
            float noteLength = duration / notes.Length;

            for (int n = 0; n < notes.Length; n++)
            {
                int startSample = Mathf.FloorToInt(n * noteLength * SampleRate);
                int endSample = Mathf.Min(startSample + Mathf.FloorToInt(noteLength * SampleRate), sampleCount);

                for (int i = startSample; i < endSample; i++)
                {
                    float t = (float)(i - startSample) / SampleRate;
                    float localT = (float)(i - startSample) / (endSample - startSample);
                    float envelope = Mathf.Sin(localT * Mathf.PI);
                    samples[i] = Mathf.Sin(2f * Mathf.PI * notes[n] * t) * envelope * 0.4f;
                }
            }

            var clip = AudioClip.Create("SynthNewHighScore", sampleCount, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        public static AudioClip GenerateGameOverTone()
        {
            float duration = 0.8f;
            int sampleCount = Mathf.CeilToInt(duration * SampleRate);
            var samples = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleCount;
                float freq = Mathf.Lerp(300f, 100f, t);
                float envelope = Mathf.Exp(-t * 3f);
                samples[i] = Mathf.Sin(2f * Mathf.PI * freq * t / duration) * envelope * 0.5f;
            }

            var clip = AudioClip.Create("SynthGameOver", sampleCount, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        public static AudioClip GenerateWindLoop()
        {
            float duration = 2f;
            int sampleCount = Mathf.CeilToInt(duration * SampleRate);
            var samples = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleCount;
                float noise = Random.Range(-1f, 1f);
                float slowWave = Mathf.Sin(2f * Mathf.PI * 0.5f * t) * 0.5f + 0.5f;
                float crossfade = Mathf.Sin(t * Mathf.PI);
                samples[i] = noise * slowWave * crossfade * 0.12f;
            }

            var clip = AudioClip.Create("SynthWind", sampleCount, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        public static AudioClip GenerateFlightLoop()
        {
            float duration = 1f;
            int sampleCount = Mathf.CeilToInt(duration * SampleRate);
            var samples = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleCount;
                float jet = Mathf.Sin(2f * Mathf.PI * 150f * t) * 0.2f;
                float noise = Random.Range(-1f, 1f) * 0.15f;
                float rumble = Mathf.Sin(2f * Mathf.PI * 60f * t) * 0.15f;
                float crossfade = Mathf.Sin(t * Mathf.PI);
                samples[i] = (jet + noise + rumble) * (0.7f + crossfade * 0.3f) * 0.35f;
            }

            var clip = AudioClip.Create("SynthFlightLoop", sampleCount, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        public static AudioClip GenerateMissileIncoming()
        {
            float duration = 2f;
            int sampleCount = Mathf.CeilToInt(duration * SampleRate);
            var samples = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleCount;
                float freq = Mathf.Lerp(80f, 250f, t * t);
                float rumble = Mathf.Sin(2f * Mathf.PI * freq * t / duration) * 0.4f;
                float noise = Random.Range(-1f, 1f) * 0.1f;
                float volume = Mathf.Lerp(0.1f, 0.6f, t);
                samples[i] = (rumble + noise) * volume;
            }

            var clip = AudioClip.Create("SynthMissileIncoming", sampleCount, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
