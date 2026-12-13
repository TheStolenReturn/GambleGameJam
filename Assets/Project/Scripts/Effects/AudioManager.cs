using System.Collections;
using Project.Scripts.Core;
using Project.Scripts.Temps;
using UnityEngine;

namespace Project.Scripts.Effects
{
    /*
     * Gère la musique de fond en boucle (avec accélération progressive puis exponentielle),
     * l'effet de ralentissement / squeeze à la défaite, ainsi que les effets sonores (SFX)
     */
    public class AudioManager : MonoBehaviour
    {
        [Header("Dépendances")]
        [SerializeField] private TimeManager timeManager;
        [SerializeField] private GameManager gameManager;

        [Header("Sources Audio")]
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource musicSource;

        [Header("Musique du jeu")]
        [SerializeField] private AudioClip backgroundMusic;
        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.35f;
        [SerializeField] private bool playMusicOnStart = true;

        [Header("Accélération Progressive & Exponentielle")]
        [SerializeField] private float basePitch = 1f;
        [SerializeField] private float maxEndPitch = 1.30f;
        [Tooltip("Part d'accélération douce dès le début (0.25 = 25% linéaire imperceptible + 75% exponentiel à la fin)")]
        [SerializeField, Range(0f, 1f)] private float earlyProgressiveWeight = 0.25f;
        [Tooltip("Puissance de l'accélération sur les dernières heures")]
        [SerializeField, Range(2f, 8f)] private float exponentPower = 5f;
        [SerializeField] private float frozenPitch = 0.92f;
        [SerializeField] private float pitchSmoothSpeed = 4f;

        [Header("Effet Fin de Partie (Défaite / Victoire)")]
        [SerializeField] private float loseSqueezeDuration = 1.1f;
        [SerializeField] private float loseTargetPitch = 0.12f;
        [SerializeField] private AudioClip loseClip;
        [SerializeField] private AudioClip winClip;

        private bool isGameOverAudioActive;
        private Coroutine endGameAudioRoutine;

        private void Awake()
        {
            if (timeManager == null)
            {
                timeManager = FindFirstObjectByType<TimeManager>();
            }

            if (gameManager == null)
            {
                gameManager = GameManager.Instance != null ? GameManager.Instance : FindFirstObjectByType<GameManager>();
            }

            if (musicSource != null)
            {
                musicSource.loop = true;
                musicSource.playOnAwake = false;
                musicSource.volume = musicVolume;
                musicSource.pitch = basePitch;
            }
        }

        private void OnEnable()
        {
            if (gameManager != null)
            {
                gameManager.OnGameEnded += HandleGameEnded;
            }
        }

        private void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.OnGameEnded -= HandleGameEnded;
            }
        }

        private void Start()
        {
            if (playMusicOnStart && backgroundMusic != null)
            {
                PlayMusic(backgroundMusic);
            }
        }

        private void Update()
        {
            if (isGameOverAudioActive)
            {
                return;
            }

            UpdateMusicTempo();
        }

        /*
         * Combinaison progressive (dès le début) + exponentielle (fort sur les 2 dernières heures)
         */
        private void UpdateMusicTempo()
        {
            if (musicSource == null || !musicSource.isPlaying || timeManager == null)
            {
                return;
            }

            float targetPitch;

            if (timeManager.IsFrozen)
            {
                targetPitch = frozenPitch;
            }
            else
            {
                float progress = timeManager.DayProgress;
                float linearPart = progress * earlyProgressiveWeight;
                float exponentialPart = Mathf.Pow(progress, exponentPower) * (1f - earlyProgressiveWeight);
                float curveT = Mathf.Clamp01(linearPart + exponentialPart);

                targetPitch = Mathf.Lerp(basePitch, maxEndPitch, curveT);
            }

            musicSource.pitch = Mathf.Lerp(musicSource.pitch, targetPitch, Time.deltaTime * pitchSmoothSpeed);
        }

        /*
         * Déclenche l'effet audio de fin (squeeze / ralentissement vinyle si défaite)
         */
        private void HandleGameEnded(EndReason reason, int finalScore)
        {
            isGameOverAudioActive = true;

            if (endGameAudioRoutine != null)
            {
                StopCoroutine(endGameAudioRoutine);
            }

            bool isWin = reason == EndReason.MidnightReached && finalScore >= 0;

            if (isWin)
            {
                PlaySfx(winClip);
                endGameAudioRoutine = StartCoroutine(FadeOutMusicCoroutine(1.2f));
            }
            else
            {
                PlaySfx(loseClip);
                endGameAudioRoutine = StartCoroutine(LoseSqueezeCoroutine());
            }
        }

        /*
         * Ralentit et écrase le son de la musique façon vinyle / bande qui s'arrête
         */
        private IEnumerator LoseSqueezeCoroutine()
        {
            if (musicSource == null || !musicSource.isPlaying)
            {
                yield break;
            }

            float startPitch = musicSource.pitch;
            float startVolume = musicSource.volume;
            float elapsed = 0f;

            while (elapsed < loseSqueezeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / loseSqueezeDuration);

                // Ralentissement rapide au début puis écrasement jusqu'au silence
                float pitchT = 1f - Mathf.Pow(1f - t, 2f);
                float volumeT = Mathf.Pow(t, 1.5f);

                musicSource.pitch = Mathf.Lerp(startPitch, loseTargetPitch, pitchT);
                musicSource.volume = Mathf.Lerp(startVolume, 0f, volumeT);

                yield return null;
            }

            musicSource.pitch = loseTargetPitch;
            musicSource.volume = 0f;
            musicSource.Stop();
            endGameAudioRoutine = null;
        }

        private IEnumerator FadeOutMusicCoroutine(float duration)
        {
            if (musicSource == null || !musicSource.isPlaying)
            {
                yield break;
            }

            float startVolume = musicSource.volume;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                musicSource.volume = Mathf.Lerp(startVolume, 0f, t);
                yield return null;
            }

            musicSource.volume = 0f;
            musicSource.Stop();
            endGameAudioRoutine = null;
        }

        /*
         * Lance une musique en boucle (ne redémarre pas si c'est déjà la même qui joue)
         */
        public void PlayMusic(AudioClip clip)
        {
            if (musicSource == null || clip == null)
            {
                return;
            }

            if (musicSource.clip == clip && musicSource.isPlaying)
            {
                return;
            }

            isGameOverAudioActive = false;
            musicSource.clip = clip;
            musicSource.volume = musicVolume;
            musicSource.pitch = basePitch;
            musicSource.loop = true;
            musicSource.Play();
        }

        public void StopMusic()
        {
            if (musicSource != null && musicSource.isPlaying)
            {
                musicSource.Stop();
            }
        }

        public void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            if (musicSource != null && !isGameOverAudioActive)
            {
                musicSource.volume = musicVolume;
            }
        }

        /*
         * Joue un effet sonore ponctuel sans couper la musique
         */
        public void PlaySfx(AudioClip clip)
        {
            if (sfxSource == null || clip == null)
            {
                return;
            }

            sfxSource.PlayOneShot(clip);
        }
    }
}