using System.Collections.Generic;
using UnityEngine;

namespace IronDome.Data
{
    [CreateAssetMenu(fileName = "NewDifficultyConfig", menuName = "IronDome/Difficulty Config")]
    public class DifficultyConfig : ScriptableObject
    {
        [Tooltip("Ordered list of wave configurations. After the last wave, the final wave repeats with scaling.")]
        public List<WaveConfig> waves = new();

        [Header("Endless Scaling (applied after all defined waves)")]
        [Tooltip("Speed multiplier added each wave beyond the defined list")]
        public float endlessSpeedIncrement = 0.1f;

        [Tooltip("Extra missiles added each wave beyond the defined list")]
        public int endlessMissileIncrement = 1;

        [Tooltip("Maximum missiles per wave (cap for endless scaling)")]
        public int maxMissilesPerWave = 8;

        public WaveConfig GetWave(int waveIndex)
        {
            if (waveIndex < waves.Count)
                return waves[waveIndex];

            return null;
        }

        public int DefinedWaveCount => waves.Count;
    }
}
