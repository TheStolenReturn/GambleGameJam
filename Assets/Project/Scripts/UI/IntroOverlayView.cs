using System.Collections;
using Project.Scripts.Core;
using Project.Scripts.Temps;
using UnityEngine;

namespace Project.Scripts.UI
{
    /*
     * Écran noir d'introduction affichant l'objectif avant de démarrer la journée en fondu
     */
    [RequireComponent(typeof(CanvasGroup))]
    public class IntroOverlayView : MonoBehaviour
    {
        [Header("Dépendances")]
        [SerializeField] private TimeManager timeManager;
        [SerializeField] private CanvasGroup canvasGroup;

        [Header("Paramètres de durée")]
        [SerializeField] private float displayDuration = 5f;
        [SerializeField] private float fadeOutDuration = 1.2f;
        [SerializeField] private bool allowClickToSkip = true;

        private bool isFading;
        private bool isCompleted;

        public bool IsPlayingIntro => !isCompleted;

        private void Awake()
        {
            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
            }

            if (timeManager == null)
            {
                timeManager = FindFirstObjectByType<TimeManager>();
            }

            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = true;
        }

        private void Start()
        {
            if (timeManager != null)
            {
                timeManager.StopClock();
            }

            StartCoroutine(IntroSequenceCoroutine());
        }

        private void Update()
        {
            // Permet de passer l'attente d'un clic si le joueur a déjà lu l'objectif
            if (allowClickToSkip && !isFading && !isCompleted && Input.GetMouseButtonDown(0))
            {
                StopAllCoroutines();
                StartCoroutine(FadeOutCoroutine());
            }
        }

        private IEnumerator IntroSequenceCoroutine()
        {
            if (displayDuration > 0f)
            {
                yield return new WaitForSeconds(displayDuration);
            }

            yield return FadeOutCoroutine();
        }

        private IEnumerator FadeOutCoroutine()
        {
            if (isFading)
            {
                yield break;
            }

            isFading = true;
            // Dès que le fondu commence, on laisse passer les clics et on relance l'horloge
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;

            if (timeManager != null)
            {
                timeManager.StartClock();
            }

            float elapsed = 0f;
            float startAlpha = canvasGroup.alpha;

            while (elapsed < fadeOutDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / fadeOutDuration);
                canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, t);
                yield return null;
            }

            canvasGroup.alpha = 0f;
            isCompleted = true;
            gameObject.SetActive(false);
        }
    }
}