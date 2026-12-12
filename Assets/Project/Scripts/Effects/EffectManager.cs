using Project.Scripts.Core;
using UnityEngine;
using Project.Scripts.UI;

namespace Project.Scripts.Effects
{
    /*
     * Gère touts les effets liés aux jeu
     */
    public class EffectManager : MonoBehaviour
    {
        private GameContext context;

        [Header("Références Scène")] 
        [SerializeField] private CameraFx cameraFx;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private HudView hudView;
        
        [Header("Prefab VFX")]
        [SerializeField] private GameObject explosionPrefab;

        [Header("Paramètres Tremblement Blur")]
        [SerializeField] private float blurShakeIntensity = 0.08f;
        [SerializeField] private float blurShakeDuration = 0.6f;

        [Header("Sons (SFX)")] 
        [SerializeField] private AudioClip explosionClip;
        [SerializeField] private AudioClip blurClip;
        [SerializeField] private AudioClip flashClip;
        [SerializeField] private AudioClip clockAccelerateClip;
        [SerializeField] private AudioClip freezeClip;
        

        public void Init(GameContext ctx)
        {
            context = ctx;
        }
        
        /*
         * Reçoit les effets bonus / malus d'un case grattée, (via le ScratchController)
         * et donne l'ordre d'exécution au GameContext 
         */
        public void Trigger(ITicketEffect e)
        {
            if (e == null)
            {
                Debug.LogWarning("Effet null appellé dans EffectManager");
                return;
            }

            if (context == null)
            {
                Debug.LogWarning("Le context appellé dans EffectManager est null");
                return;
            }
            
            // Si tout est bon on applique simplement le contexte à l'effet
            e.Apply(context);
        }

        /*
         * Fait appel à la méthode shake de CameraFx qui secouera la caméra avec
         * l'intensité et la durée voulue et joue le son de l'explosion
         */
        public void ShakeCamera(float intensity, float duration)
        {
            if (cameraFx == null)
            {
                Debug.LogWarning("Pas de caméra à secouer dans EffectManager");
                return;
            }

            cameraFx.Shake(intensity, duration);
        }

        /*
         * Instancie le préfab d'explosion
         */
        public void SpawnExplosion(Vector3 pos)
        {
            PlaySound(explosionClip);
            
            if (explosionPrefab == null)
            {
                Debug.LogWarning("Pas de préfab d'explosion présente dans EffectManager");
                return;
            }

            Instantiate(explosionPrefab, pos, Quaternion.identity);
        }
        
        /*
         * Gère la durée du blur, déclenche un léger tremblement d'écran et le transmet à la caméra
         */
        public void PlayBlur(float duration)
        {
            PlaySound(blurClip);
            
            if (cameraFx == null)
            {
                Debug.LogWarning("Pas de caméra à blur dans EffectManager");
                return;
            }

            cameraFx.Blur(duration);
            cameraFx.Shake(blurShakeIntensity, blurShakeDuration > 0f ? blurShakeDuration : duration);
        }

        /*
         * Lance l'animation de la flash ( passe la durée )
         */
        public void PlayFlash(float duration)
        {
            PlaySound(flashClip);
            
            if (cameraFx == null)
            {
                Debug.LogWarning("Pas de caméra à flasher dans EffectManager");
                return;
            }

            cameraFx.Flash(duration);
        }

        /*
         * Est déclenché quand sablier (malus) est graté,
         * joue un sfx et augmente le temps de l'horloge
         */
        public void PlayClockAccelerate()
        {
            PlaySound(clockAccelerateClip);

            if (hudView != null)
            {
                // Fait grossir / mettre en rouge le temps sur l'horloge
                hudView.PulseClock();
            }
        }

        /*
         * Est déclenché quand l'horloge gelée (bonus) est grattée,
         * joue le sfx de freeze
         */
        public void PlayClockFreeze()
        {
            PlaySound(freezeClip);
        }
        
        /*
         * Permet de vérifier que audioManager et clip son pas null de manière centralisé
         */
        private void PlaySound(AudioClip clip)
        {
            if (audioManager != null && clip != null)
            {
                audioManager.PlaySfx(clip);
            }
        }
    }
}