using UnityEngine;
using System.Collections;
using UnityEngine.Rendering;

namespace Project.Scripts.Effects
{
    /*
     * ATTENTION : SI LA CAMERA BOUGE DEJA, NE PAS PLACER LE SCRIPT
     * SUR LA MAIN CAMERA MAIS SUR UN OBJET PARENT COMME CAMERA HOLDER
     */
    public class CameraFx : MonoBehaviour
    {
        [Header("Post-Processing (Spirale)")] 
        [SerializeField] private Volume blurVolume;

        [Header("UI Flash (Malus Flash)")] 
        [SerializeField] private CanvasGroup flashCanvasGroup;
        
        private Vector3 initialLocalPos;
        
        private Coroutine shakeRoutine;
        private Coroutine blurCoroutine;
        private Coroutine flashRoutine;


        private void Awake()
        {
            initialLocalPos = transform.localPosition;
        }

        /*
         * Arrete un secouement si déjà un présent et sinon en démarre un nouveau
         */
        public void Shake(float intensity, float duration)
        {
            if (shakeRoutine != null)
            {
                StopCoroutine(shakeRoutine);
                transform.localPosition = initialLocalPos;
            }

            shakeRoutine = StartCoroutine(ShakeCoroutine(intensity, duration));
        }

        /*
         * Démarrage / re-demarrage si déjà en cour de l'effet de blur
         */
        public void Blur(float duration)
        {
            if (blurVolume == null)
            {
                Debug.LogWarning("Pas de blurVolume dans la cameraFx");
                return;
            }

            if (blurCoroutine != null)
            {
                StopCoroutine(blurCoroutine);
            }

            blurCoroutine = StartCoroutine(BlurCoroutine(duration));
        }

        /*
         * Démarrage / re-demarrage si déjà en cour de l'effet de flash
         */
        public void Flash(float duration)
        {

            if (flashCanvasGroup == null)
            {
                Debug.LogWarning("Pas de canvas groupe de flash dans CameraFx");
                return;
            }

            if (flashRoutine != null)
            {
                StopCoroutine(flashRoutine);
            }

            flashRoutine = StartCoroutine(FlashCoroutine(duration));
        }
        
        /*
         * Secoue la camera avec progressivement une baisse du secouement
         */
        public IEnumerator ShakeCoroutine(float intensity, float duration)
        {
            float elapsed = 0f;

            while (elapsed < duration)
            {
                // Force du secouement qui diminue au cour du temps
                float strength = intensity * (1f - (elapsed / duration));
                Vector2 offset = Random.insideUnitCircle * strength;

                transform.localPosition = initialLocalPos + new Vector3(offset.x, offset.y, 0f);

                elapsed += Time.deltaTime;
                yield return null;
            }

            transform.localPosition = initialLocalPos;
            shakeRoutine = null;
        }

        /*
         * Met du flou sur la caméra, réduit en fonction du temps
         */
        public IEnumerator BlurCoroutine(float duration)
        {
            float elapsed = 0f;
            blurVolume.weight = 1f;

            while (elapsed < duration)
            {
                // Propriété weight de blurVolume est comprise entre 0 et 1 donc simple équation
                blurVolume.weight = 1f - (elapsed / duration);
                elapsed += Time.deltaTime;
                yield return null;
            }

            blurVolume.weight = 0f;
            blurCoroutine = null;
        }

        /*
         * Flashe le joueur via la caméra et surtout via la modification de l'alpha
         * de l'image UI 
         */
        public IEnumerator FlashCoroutine(float duration)
        {
            float elapsed = 0f;
            flashCanvasGroup.alpha = 1f;

            while (elapsed < duration)
            {
                // Propriété alpha du canva compris entre 0 et 1 donc simple équation
                float t = elapsed / duration;
                flashCanvasGroup.alpha = 1f - (t * t);

                elapsed += Time.deltaTime;
                yield return null;
            }

            flashCanvasGroup.alpha = 0f;
            flashRoutine = null;
        }
    }
}