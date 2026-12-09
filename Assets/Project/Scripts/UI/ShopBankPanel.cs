using System;
using Project.Scripts.Economie;
using Project.Scripts.Temps;
using Project.Scripts.Tickets;
using UnityEngine;
using UnityEngine.UI;
namespace Project.Scripts.UI
{
    /*
     * Interface d'achat des items / pret
     */
    public class ShopBankPanel : MonoBehaviour
    {
        [Header("Dépendances")] 
        [SerializeField] private ShopSystem shopSystem;
        [SerializeField] private BankSystem bankSystem;
        [SerializeField] private TimeManager timeManager;
        
        [Header("Boutons Banque et vie (Optionnel)")]
        [SerializeField] private Button takeLoanButton;
        [SerializeField] private Button buyLifeButton;
        
        [Header("Catalogue de tickets (Optionnel)")]
        [SerializeField] private TicketData[] availableTickets;
        [SerializeField] private Button[] ticketButtons;

        private void OnEnable()
        {
            if (takeLoanButton != null)
            {
                takeLoanButton.onClick.AddListener(OnTakeLoan);
            }

            if (buyLifeButton != null)
            {
                buyLifeButton.onClick.AddListener(OnBuyLife);
            }

            if (availableTickets != null && ticketButtons != null)
            {
                int count = Mathf.Min(availableTickets.Length, ticketButtons.Length);
                for (int i = 0; i < count; i++)
                {
                    TicketData ticketData = availableTickets[i];
                    if (ticketButtons[i] != null)
                    {
                        ticketButtons[i].onClick.AddListener(() => OnBuyTicket(ticketData));
                    }
                }
            }
            
            if (timeManager != null)
            {
                timeManager.OnHourTick += RefreshTicketButtons;
            }
            RefreshTicketButtons();
        }

        private void OnDisable()
        {
            if (takeLoanButton != null)
            {
                takeLoanButton.onClick.RemoveListener(OnTakeLoan);
            }

            if (buyLifeButton != null)
            {
                buyLifeButton.onClick.RemoveListener(OnBuyLife);
            }

            if (ticketButtons != null)
            {
                for (int i = 0; i < ticketButtons.Length; i++)
                {
                    if (ticketButtons[i] != null)
                    {
                        ticketButtons[i].onClick.RemoveAllListeners();
                    }
                }
            }
            
            if (timeManager != null)
            {
                timeManager.OnHourTick -= RefreshTicketButtons;
            }
        }
        
        /*
         * Grise ou débloque les boutons de tickets selon l'heure en jeu
         */
        public void RefreshTicketButtons()
        {
            if (availableTickets == null || ticketButtons == null || shopSystem == null)
            {
                return;
            }

            int count = Mathf.Min(availableTickets.Length, ticketButtons.Length);
            for (int i = 0; i < count; i++)
            {
                if (ticketButtons[i] != null)
                {
                    ticketButtons[i].interactable = shopSystem.IsTicketUnlocked(availableTickets[i]);
                }
            }
        }
        
        // Appel shopSystem pour chaque actions sur le shop bank
        public void OnBuyLife()
        {
            if (shopSystem != null)
            {
                shopSystem.BuyLife();
            }
        }

        public void OnTakeLoan()
        {
            if (bankSystem != null)
            {
                bankSystem.TakeLoan();
            }
        }

        public void OnBuyTicket(TicketData d)
        {
            if (shopSystem != null && d != null)
            {
                shopSystem.BuyTicket(d);
            }
        }
    }
}