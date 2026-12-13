using Project.Scripts.Core;
using Project.Scripts.Economie;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Scripts.UI
{
    /*
     * Écran de fin de partie (style ticket) affichant uniquement les gains, pertes/dettes et bénéfice net
     */
    public class EndScreenView : MonoBehaviour
    {
        [Header("Dépendances (Optionnel si appelé via UIManager)")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private EconomyManager economyManager;

        [Header("Conteneur visuel (Optionnel)")]
        [SerializeField] private GameObject panelRoot;

        [Header("Textes des valeurs (TMP)")]
        [SerializeField] private TMP_Text moneyText;
        [SerializeField] private TMP_Text debtText;
        [SerializeField] private TMP_Text scoreText;

        [Header("Couleurs Bénéfice Net")]
        [SerializeField] private Color profitColor;
        [SerializeField] private Color lossColor;

        [Header("Boutons")]
        [SerializeField] private Button restartButton;

        private void Awake()
        {
            if (gameManager == null)
            {
                gameManager = GameManager.Instance;
            }

            if (economyManager == null)
            {
                economyManager = FindFirstObjectByType<EconomyManager>();
            }
        }

        private void OnEnable()
        {
            if (restartButton != null)
            {
                restartButton.onClick.AddListener(OnRestartClicked);
            }
        }

        private void OnDisable()
        {
            if (restartButton != null)
            {
                restartButton.onClick.RemoveListener(OnRestartClicked);
            }
        }

        /*
         * Appelée directement par UIManager.ShowEndScreen(score)
         */
        public void Show(int money, float debt, int score)
        {
            gameObject.SetActive(true);

            if (panelRoot != null)
            {
                panelRoot.SetActive(true);
            }

            int totalGains = economyManager != null ? economyManager.TotalGains : money;
            int totalSpent = economyManager != null ? economyManager.TotalSpent : 0;
            int totalDebt = Mathf.RoundToInt(debt);
            int totalLosses = totalSpent + totalDebt;

            // Gains
            if (moneyText != null)
            {
                moneyText.text = $"+${totalGains}";
            }

            // Pertes / Dettes
            if (debtText != null)
            {
                debtText.text = $"-${totalLosses}";
            }

            // Résultat net
            if (scoreText != null)
            {
                string sign = score > 0 ? "+" : (score < 0 ? "-" : "");
                scoreText.text = $"{sign}${Mathf.Abs(score)}";
                scoreText.color = score >= 0 ? profitColor : lossColor;
            }
        }

        private void OnRestartClicked()
        {
            if (gameManager != null)
            {
                gameManager.RestartGame();
            }
        }
    }
}