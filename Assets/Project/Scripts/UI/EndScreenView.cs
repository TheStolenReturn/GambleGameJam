using Project.Scripts.Core;
using Project.Scripts.Economie;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Scripts.UI
{
    /*
     * Écran de fin de partie affichant les gains, pertes/dettes et bénéfice net
     */
    public class EndScreenView : MonoBehaviour
    {
        [Header("Dépendances (Optionnel si appelé via UIManager)")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private EconomyManager economyManager;

        [Header("Conteneur visuel (Optionnel)")]
        [SerializeField] private GameObject panelRoot;

        [Header("Textes UI (TMP)")]
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text reasonText;
        [SerializeField] private TMP_Text moneyText;
        [SerializeField] private TMP_Text debtText;
        [SerializeField] private TMP_Text scoreText;

        [Header("Couleurs Bilan")]
        [SerializeField] private Color profitColor = new Color(0.25f, 0.9f, 0.35f, 1f);
        [SerializeField] private Color lossColor = new Color(0.95f, 0.25f, 0.25f, 1f);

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

            bool hasLives = gameManager == null || gameManager.Lives > 0;
            bool isWin = hasLives && score >= 0;

            if (titleText != null)
            {
                titleText.text = isWin ? "JOURNÉE TERMINÉE !" : "BANQUEROUTE !";
                titleText.color = isWin ? profitColor : lossColor;
            }

            if (reasonText != null)
            {
                reasonText.text = hasLives
                    ? "Minuit a sonné — Bilan de la journée"
                    : "Plus aucune vie restante";
            }

            // Gains totaux
            if (moneyText != null)
            {
                moneyText.text = $"+{totalGains} $";
            }

            // Pertes totales (achats + dette banque avec intérêts)
            if (debtText != null)
            {
                debtText.text = $"-{totalLosses} $";
            }

            // Bénéfice net final
            if (scoreText != null)
            {
                string sign = score > 0 ? "+" : "";
                scoreText.text = $"{sign}{score} $";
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