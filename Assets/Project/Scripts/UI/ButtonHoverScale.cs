using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Project.Scripts.UI
{
    public class ButtonHoverScale : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("Paramètres de grossissement")]
        [SerializeField] private float hoverScaleMultiplier = 1.08f;
        [SerializeField] private float animationSpeed = 12f;

        private Vector3 baseScale;
        private Vector3 targetScale;
        private Button button;

        private void Awake()
        {
            baseScale = transform.localScale;
            targetScale = baseScale;
            button = GetComponent<Button>();
        }

        private void OnEnable()
        {
            // Remet l'échelle normale si le panel est réactivé
            transform.localScale = baseScale;
            targetScale = baseScale;
        }

        private void Update()
        {
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * animationSpeed);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            // Ne grossit pas si le bouton est désactivé (interactable == false)
            if (button != null && !button.interactable)
            {
                return;
            }

            targetScale = baseScale * hoverScaleMultiplier;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            targetScale = baseScale;
        }
    }
}