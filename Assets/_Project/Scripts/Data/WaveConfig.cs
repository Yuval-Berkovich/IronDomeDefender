using UnityEngine;

namespace IronDome.Data
{
    [CreateAssetMenu(fileName = "NewWaveConfig", menuName = "IronDome/Wave Config")]
    public class WaveConfig : ScriptableObject
    {
        [Header("Spawning")]
        [Tooltip("Number of missiles in this wave")]
        public int missileCount = 1;

        [Tooltip("Delay between each missile spawn in seconds")]
        public float spawnInterval = 3f;

        [Tooltip("Delay before this wave starts (after previous wave ends)")]
        public float waveStartDelay = 2f;

        [Header("Missile Properties")]
        [Tooltip("Speed multiplier applied to the base missile config speed")]
        public float speedMultiplier = 1f;

        [Tooltip("Range of approach angles in degrees (0 = straight at city, higher = wider spread)")]
        [Range(0f, 60f)]
        public float approachAngleRange = 10f;
    }
}
