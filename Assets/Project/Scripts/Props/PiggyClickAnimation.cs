using System.Collections;
using UnityEngine;

namespace Project.Scripts.Props
{
    /*
     * Fait grossir le cochon avec un effet élastique lorsqu'on clique dessus
     */
    public class PiggyClickAnimation : MonoBehaviour
    {
        [Header("Paramètres d'animation")]
        [SerializeField] private float scaleMultiplier = 1.35f;
        [SerializeField] private float growDuration = 0.15f;
        [SerializeField] private float holdDuration = 1.5f;
        [SerializeField] private float shrinkDuration = 0.35f;

        [Header("Interaction (optionnel)")]
        [SerializeField] private bool allowMouseDown = true;

        private Vector3 initialScale;
        private Coroutine animRoutine;

        private void Awake()
        {
            initialScale = transform.localScale;
        }

        private void OnMouseDown()
        {
            if (allowMouseDown)
            {
                PlayGrowAnimation();
            }
        }

        /*
         * Peut aussi être appelée depuis un bouton UI, un Raycast ou ton script de banque
         */
        public void PlayGrowAnimation()
        {
            if (animRoutine != null)
            {
                StopCoroutine(animRoutine);
            }

            animRoutine = StartCoroutine(GrowAndShrinkCoroutine());
        }
        
        private IEnumerator GrowAndShrinkCoroutine()
        {
            Vector3 startScale = transform.localScale;
            Vector3 targetScale = initialScale * scaleMultiplier;

            float elapsed = 0f;
            while (elapsed < growDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / growDuration);
                float easeOutBack = 1f + 2.70158f * Mathf.Pow(t - 1f, 3f) + 1.70158f * Mathf.Pow(t - 1f, 2f);
                transform.localScale = Vector3.LerpUnclamped(startScale, targetScale, easeOutBack);
                yield return null;
            }

            transform.localScale = targetScale;

            if (holdDuration > 0f)
            {
                yield return new WaitForSeconds(holdDuration);
            }

            elapsed = 0f;
            while (elapsed < shrinkDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / shrinkDuration);
                float smoothT = Mathf.SmoothStep(0f, 1f, t);
                transform.localScale = Vector3.Lerp(targetScale, initialScale, smoothT);
                yield return null;
            }

            transform.localScale = initialScale;
            animRoutine = null;
        }
    }
}