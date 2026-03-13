using UnityEngine;

namespace IronDome.Data
{
    [CreateAssetMenu(fileName = "SoundLibrary", menuName = "IronDome/Sound Library")]
    public class SoundLibrary : ScriptableObject
    {
        [Header("Alert")]
        [Tooltip("Fictional alert tone — MUST NOT resemble the real Tzeva Adom siren")]
        public AudioClip alertTone;
        public AudioClip phoneVibration;

        [Header("Interceptor")]
        public AudioClip interceptorLaunch;
        public AudioClip interceptorFlightLoop;
        public AudioClip interceptionExplosion;

        [Header("Ballistic Missile")]
        public AudioClip missileIncomingLoop;
        public AudioClip cityHitExplosion;

        [Header("City Ambiance")]
        public AudioClip cityAliveAmbient;
        public AudioClip cityQuietAmbient;
        public AudioClip windAmbient;

        [Header("UI")]
        public AudioClip buttonClick;
        public AudioClip scoreTick;
        public AudioClip newHighScore;
        public AudioClip gameOverTone;
    }
}
