using Project.Scripts.Core;
using Project.Scripts.Economie;
using UnityEngine;

namespace Project.Scripts.UI
{
    /*
     * Gère l'interface de l'utilisateur ( canvas notamment )
     */
    public class UIManager : MonoBehaviour
    {
        [Header("Dépendances")] 
        [SerializeField] private GameManager gameManager;
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private BankSystem bankSystem;
        
        [Header("Vues UI")]
        [SerializeField] private HudView hudView;
        [SerializeField] private CashoutButton cashoutButton;
        [SerializeField] private ShopBankPanel shopBankPanel;
        [SerializeField] private EndScreenView endScreenView;

        private void OnEnable()
        {
            if (gameManager != null)
            {
                gameManager.OnStateChanged += ShowScreen;
                gameManager.OnGameEnded += HandleGameEnded;
            }
        }

        private void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.OnStateChanged -= ShowScreen;
                gameManager.OnGameEnded -= HandleGameEnded;
            }
        }

        private void Start()
        {
            if (gameManager != null)
            {
                ShowScreen(gameManager.State);
            }
        }
        
        /*
         * Activation des écran en fonction du game state
         */
        public void ShowScreen(GameState s)
        {
            bool isPlaying = s == GameState.Playing;

            if (hudView != null)
            {
                hudView.gameObject.SetActive(isPlaying);
            }

            if (shopBankPanel != null)
            {
                shopBankPanel.gameObject.SetActive(isPlaying);
            }
            
            if (cashoutButton != null)
            {
                cashoutButton.gameObject.SetActive(isPlaying);
            }

            if (endScreenView != null && s != GameState.GameOver)
            {
                endScreenView.gameObject.SetActive(false);
            }
        }

        /*
         * Screen de fin
         */
        public void ShowEndScreen(int score)
        {
            int money = economyManager != null ? economyManager.Money : 0;
            float debt = bankSystem != null ? bankSystem.TotalDebt : 0f;

            if (endScreenView != null)
            {
                endScreenView.Show(money, debt, score);
            }
        }

        /*
         * Fin du jeux
         */
        private void HandleGameEnded(EndReason reason, int finalScore)
        {
            ShowScreen(GameState.GameOver);
            ShowEndScreen(finalScore);
        }
    }
}