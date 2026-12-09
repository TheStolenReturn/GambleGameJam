using Project.Scripts.Core;
using Project.Scripts.Economie;
using Project.Scripts.Temps;
using Project.Scripts.Tickets;
using TMPro;
using UnityEngine;

namespace Project.Scripts.UI
{
    /*
     * Affiche le HUD principal
     */
    public class HudView : MonoBehaviour
    {
        [Header("Dépendances")]
        [SerializeField] private TimeManager timeManager;
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private BankSystem bankSystem;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private ScratchController scratchController;

        [Header("Textes UI (TMP)")]
        [SerializeField] private TMP_Text clockText;
        [SerializeField] private TMP_Text livesText;
        [SerializeField] private TMP_Text moneyText;
        [SerializeField] private TMP_Text debtText;
        [SerializeField] private TMP_Text ticketGainText;

        private void OnEnable()
        {
            if (timeManager != null)
            {
                timeManager.OnTimeChanged += UpdateClock;
                UpdateClock(timeManager.GetClockString());
            }

            if (gameManager != null)
            {
                gameManager.OnLivesChanged += UpdateLives;
                UpdateLives(gameManager.Lives);
            }

            if (economyManager != null)
            {
                economyManager.OnMoneyChanged += UpdateMoney;
                UpdateMoney(economyManager.Money);
            }

            if (bankSystem != null)
            {
                bankSystem.OnDebtChanged += UpdateDebt;
                UpdateDebt(bankSystem.TotalDebt);
            }

            if (scratchController != null)
            {
                scratchController.OnCellRevealed += HandleCellRevealed;
                scratchController.OnTicketDestroyed += HandleTicketReset;
                scratchController.OnTicketCashedOut += HandleTicketCashedOut;
            }

            UpdateTicketGain(0);
        }

        private void OnDisable()
        {
            if (timeManager != null)
            {
                timeManager.OnTimeChanged -= UpdateClock;
            }

            if (gameManager != null)
            {
                gameManager.OnLivesChanged -= UpdateLives;
            }

            if (economyManager != null)
            {
                economyManager.OnMoneyChanged -= UpdateMoney;
            }

            if (bankSystem != null)
            {
                bankSystem.OnDebtChanged -= UpdateDebt;
            }

            if (scratchController != null)
            {
                scratchController.OnCellRevealed -= HandleCellRevealed;
                scratchController.OnTicketDestroyed -= HandleTicketReset;
                scratchController.OnTicketCashedOut -= HandleTicketCashedOut;
            }
        }

        public void UpdateClock(string s)
        {
            if (clockText != null)
            {
                clockText.text = s;
            }
        }

        public void UpdateLives(int n)
        {
            if (livesText != null && gameManager != null)
            {
                livesText.text = $"Vies : {n}/{gameManager.MaxLives}";
            }
        }

        public void UpdateMoney(int n)
        {
            if (moneyText != null)
            {
                moneyText.text = $"{n} €";
            }
        }

        public void UpdateDebt(float d)
        {
            if (debtText != null)
            {
                debtText.text = $"Dette : {Mathf.RoundToInt(d)} €";
            }
        }

        public void UpdateTicketGain(int g)
        {
            if (ticketGainText != null)
            {
                ticketGainText.text = $"Gain ticket : +{g} €";
            }
        }

        private void HandleCellRevealed(int index, int currentGain)
        {
            UpdateTicketGain(currentGain);
        }

        // Le ticket vient de disparaitre car malus / bonus
        private void HandleTicketReset()
        {
            UpdateTicketGain(0);
        }

        // Remet affichage ticket à 0 car plus de gain en attente
        private void HandleTicketCashedOut(int cashedGain)
        {
            UpdateTicketGain(0);
        }
    }
}