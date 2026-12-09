using UnityEngine;

namespace Project.Scripts.Effects
{
    /*
     * Gère sfx et musique de façon centralisé
     */
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Sources Audio")]
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource musicSource;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void PlaySfx(AudioClip c)
        {
            if (sfxSource != null && c != null)
            {
                sfxSource.PlayOneShot(c);
            }
        }

        public void PlayMusic(AudioClip c)
        {
            if (musicSource != null && c != null)
            {
                if (musicSource.clip == c && musicSource.isPlaying)
                {
                    return;
                }

                musicSource.clip = c;
                musicSource.loop = true;
                musicSource.Play();
            }
        }
    }
}