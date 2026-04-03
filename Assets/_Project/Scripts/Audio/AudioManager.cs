using UnityEngine;
using UnityEngine.Audio;
using IronDome.Core;
using IronDome.Data;

namespace IronDome.Audio
{
    public class AudioManager : MonoBehaviour
    {
        private const string MuteKey = "IronDome_Muted";

        [Header("Sound Library")]
        [SerializeField] private SoundLibrary soundLibrary;

        [Header("Audio Mixer")]
        [SerializeField] private AudioMixer audioMixer;

        [Header("Audio Sources")]
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource uiSource;
        [SerializeField] private AudioSource ambientSource;
        [SerializeField] private AudioSource musicSource;

        [Header("Pooled SFX Sources")]
        [SerializeField] private int sfxPoolSize = 8;

        private AudioSource[] _sfxPool;
        private int _sfxPoolIndex;
        private bool _isMuted;

        public static AudioManager Instance { get; private set; }
        public bool IsMuted => _isMuted;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            _isMuted = PlayerPrefs.GetInt(MuteKey, 0) == 1;
            ApplyMuteState();

            SetupSFXPool();
            FillMissingSoundsWithSynthetics();
        }

        private void FillMissingSoundsWithSynthetics()
        {
            if (soundLibrary == null)
            {
                soundLibrary = ScriptableObject.CreateInstance<SoundLibrary>();
                Debug.Log("[AudioManager] No SoundLibrary assigned, created runtime instance with synthetic sounds.");
            }

            if (soundLibrary.alertTone == null)
                soundLibrary.alertTone = SyntheticSoundGenerator.GenerateAlertTone();
            if (soundLibrary.interceptionExplosion == null)
                soundLibrary.interceptionExplosion = SyntheticSoundGenerator.GenerateExplosionBurst();
            if (soundLibrary.cityHitExplosion == null)
                soundLibrary.cityHitExplosion = SyntheticSoundGenerator.GenerateLargeExplosion();
            if (soundLibrary.interceptorLaunch == null)
                soundLibrary.interceptorLaunch = SyntheticSoundGenerator.GenerateLaunchWhoosh();
            if (soundLibrary.interceptorFlightLoop == null)
                soundLibrary.interceptorFlightLoop = SyntheticSoundGenerator.GenerateFlightLoop();
            if (soundLibrary.missileIncomingLoop == null)
                soundLibrary.missileIncomingLoop = SyntheticSoundGenerator.GenerateMissileIncoming();
            if (soundLibrary.windAmbient == null)
                soundLibrary.windAmbient = SyntheticSoundGenerator.GenerateWindLoop();
            if (soundLibrary.scoreTick == null)
                soundLibrary.scoreTick = SyntheticSoundGenerator.GenerateScoreTick();
            if (soundLibrary.newHighScore == null)
                soundLibrary.newHighScore = SyntheticSoundGenerator.GenerateNewHighScore();
            if (soundLibrary.gameOverTone == null)
                soundLibrary.gameOverTone = SyntheticSoundGenerator.GenerateGameOverTone();
        }

        private void OnEnable()
        {
            GameEvents.OnGameStateChanged += HandleGameStateChanged;
            GameEvents.OnMissileIntercepted += HandleInterception;
            GameEvents.OnCityHit += HandleCityHit;
            GameEvents.OnAlertStarted += HandleAlertStarted;
            GameEvents.OnInterceptorDetonated += HandleInterceptorDetonated;
            GameEvents.OnScoreChanged += HandleScoreChanged;
            GameEvents.OnNewHighScore += HandleNewHighScore;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
            GameEvents.OnMissileIntercepted -= HandleInterception;
            GameEvents.OnCityHit -= HandleCityHit;
            GameEvents.OnAlertStarted -= HandleAlertStarted;
            GameEvents.OnInterceptorDetonated -= HandleInterceptorDetonated;
            GameEvents.OnScoreChanged -= HandleScoreChanged;
            GameEvents.OnNewHighScore -= HandleNewHighScore;
        }

        public void ToggleMute()
        {
            _isMuted = !_isMuted;
            PlayerPrefs.SetInt(MuteKey, _isMuted ? 1 : 0);
            PlayerPrefs.Save();
            ApplyMuteState();
        }

        public void PlaySFX(AudioClip clip, Vector3 position)
        {
            if (clip == null || _isMuted) return;

            AudioSource source = GetPooledSFXSource();
            source.transform.position = position;
            source.spatialBlend = 1f;
            source.clip = clip;
            source.Play();
        }

        public void PlayUI(AudioClip clip)
        {
            if (clip == null || _isMuted) return;

            if (uiSource != null)
                uiSource.PlayOneShot(clip);
        }

        private void HandleGameStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.MainMenu:
                    PlayAmbient(soundLibrary?.cityAliveAmbient);
                    break;
                case GameState.AlertSequence:
                    // Alert handler will play the alert sound
                    break;
                case GameState.Playing:
                    PlayAmbient(soundLibrary?.cityQuietAmbient);
                    break;
                case GameState.InterceptorFlight:
                    PlayAmbient(soundLibrary?.windAmbient);
                    break;
                case GameState.GameOver:
                    StopAmbient();
                    PlayUI(soundLibrary?.gameOverTone);
                    break;
            }
        }

        private void HandleAlertStarted()
        {
            PlayUI(soundLibrary?.alertTone);
        }

        private void HandleInterception(int score)
        {
            PlaySFXAtListener(soundLibrary?.interceptionExplosion);
        }

        private void HandleCityHit()
        {
            PlaySFXAtListener(soundLibrary?.cityHitExplosion);
        }

        private void HandleInterceptorDetonated()
        {
            PlaySFXAtListener(soundLibrary?.interceptionExplosion);
        }

        private void HandleScoreChanged(int score, int streak)
        {
            PlayUI(soundLibrary?.scoreTick);
        }

        private void HandleNewHighScore(int score)
        {
            PlayUI(soundLibrary?.newHighScore);
        }

        private void PlayAmbient(AudioClip clip)
        {
            if (ambientSource == null) return;

            if (clip == null)
            {
                ambientSource.Stop();
                return;
            }

            ambientSource.clip = clip;
            ambientSource.loop = true;
            ambientSource.spatialBlend = 0f;
            ambientSource.Play();
        }

        private void StopAmbient()
        {
            if (ambientSource != null)
                ambientSource.Stop();
        }

        private void PlaySFXAtListener(AudioClip clip)
        {
            if (clip == null || _isMuted) return;

            AudioSource source = GetPooledSFXSource();
            source.spatialBlend = 0f;
            source.clip = clip;
            source.Play();
        }

        private void SetupSFXPool()
        {
            _sfxPool = new AudioSource[sfxPoolSize];
            for (int i = 0; i < sfxPoolSize; i++)
            {
                var obj = new GameObject($"SFX_Source_{i}");
                obj.transform.parent = transform;
                _sfxPool[i] = obj.AddComponent<AudioSource>();
                _sfxPool[i].playOnAwake = false;
            }
        }

        private AudioSource GetPooledSFXSource()
        {
            AudioSource source = _sfxPool[_sfxPoolIndex];
            _sfxPoolIndex = (_sfxPoolIndex + 1) % _sfxPool.Length;
            return source;
        }

        private void ApplyMuteState()
        {
            AudioListener.volume = _isMuted ? 0f : 1f;
        }
    }
}
