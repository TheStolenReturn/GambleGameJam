using Project.Scripts.Core;
using Project.Scripts.Economie;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Scripts.UI
{
    /*
     * Écran de fin de partie (style ticket) : affiche gains, pertes/dettes, bénéfice net
     * et permet d'envoyer son score vers LootLocker (affichage du Top 10 sur le site web)
     */
    public class EndScreenView : MonoBehaviour
    {
        [Header("Dépendances")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private LeaderboardManager leaderboardManager;

        [Header("Conteneur visuel (Optionnel)")]
        [SerializeField] private GameObject panelRoot;

        [Header("Textes des valeurs (TMP)")]
        [SerializeField] private TMP_Text moneyText;
        [SerializeField] private TMP_Text debtText;
        [SerializeField] private TMP_Text scoreText;

        [Header("Couleurs Bénéfice Net")]
        [SerializeField] private Color profitColor = Color.green;
        [SerializeField] private Color lossColor = Color.red;

        [Header("Envoi du score (Leaderboard)")]
        [SerializeField] private TMP_InputField playerNameInput;
        [SerializeField] private Button submitScoreButton;
        [SerializeField] private TMP_Text leaderboardStatusText;

        [Header("Boutons")]
        [SerializeField] private Button restartButton;

        private int currentNetScore;

        private void Awake()
        {
            if (gameManager == null) gameManager = GameManager.Instance;
            if (economyManager == null) economyManager = FindFirstObjectByType<EconomyManager>();
            if (leaderboardManager == null) leaderboardManager = FindFirstObjectByType<LeaderboardManager>();
        }

        private void OnEnable()
        {
            if (restartButton != null) restartButton.onClick.AddListener(OnRestartClicked);
            if (submitScoreButton != null) submitScoreButton.onClick.AddListener(OnSubmitScoreClicked);
        }

        private void OnDisable()
        {
            if (restartButton != null) restartButton.onClick.RemoveListener(OnRestartClicked);
            if (submitScoreButton != null) submitScoreButton.onClick.RemoveListener(OnSubmitScoreClicked);
        }

        public void Show(int money, float debt, int score)
        {
            gameObject.SetActive(true);
            if (panelRoot != null) panelRoot.SetActive(true);

            currentNetScore = score;

            int totalGains = economyManager != null ? economyManager.TotalGains : money;
            int totalSpent = economyManager != null ? economyManager.TotalSpent : 0;
            int totalDebt = Mathf.RoundToInt(debt);
            int totalLosses = totalSpent + totalDebt;

            if (moneyText != null) moneyText.text = $"+${totalGains}";
            if (debtText != null) debtText.text = $"-${totalLosses}";

            if (scoreText != null)
            {
                string sign = score > 0 ? "+" : (score < 0 ? "-" : "");
                scoreText.text = $"{sign}${Mathf.Abs(score)}";
                scoreText.color = score >= 0 ? profitColor : lossColor;
            }

            if (leaderboardManager != null)
            {
                if (playerNameInput != null && string.IsNullOrEmpty(playerNameInput.text))
                {
                    playerNameInput.text = leaderboardManager.SavedPlayerName;
                }

                if (submitScoreButton != null)
                {
                    submitScoreButton.interactable = !leaderboardManager.HasSubmittedThisRun;
                }

                if (leaderboardStatusText != null)
                {
                    leaderboardStatusText.text = string.Empty;
                }
            }
        }

        private void OnSubmitScoreClicked()
        {
            if (leaderboardManager == null) return;

            if (submitScoreButton != null) submitScoreButton.interactable = false;
            if (leaderboardStatusText != null) leaderboardStatusText.text = "Sending...";

            string playerName = playerNameInput != null ? playerNameInput.text : "Gambler";

            leaderboardManager.SubmitScore(playerName, currentNetScore, (success, message) =>
            {
                if (leaderboardStatusText != null) leaderboardStatusText.text = message;
                if (!success && submitScoreButton != null) submitScoreButton.interactable = true;
            });
        }

        private void OnRestartClicked()
        {
            if (gameManager != null) gameManager.RestartGame();
        }
    }
}