using System;
using System.Collections.Generic;
using Project.Scripts.Temps;
using UnityEngine;

namespace Project.Scripts.Economie
{
    /*
     * Gère tt la partie emprunt / total des detes et les intéréts
     */
    public class BankSystem : MonoBehaviour
    {
        [Header("Dépendances")] 
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private TimeManager timeManager;
        
        [Header("Paramètres Bancaires")] 
        [SerializeField] private float loanAmount = 1000f;
        [SerializeField] private float hourlyInterestRate = 0.02f;

        [Header("Audio Banque")]
        [SerializeField] private AudioSource bankAudioSource;
        [SerializeField] private AudioClip takeLoanClip;
        
        private readonly List<Loan> loans = new List<Loan>();

        public float TotalDebt
        {
            get
            {
                float total = 0f;
                // On récupère tt les loans séparés et on les ajoutent
                for (int i = 0; i < loans.Count; i++)
                {
                    total += loans[i].Total();
                }

                return total;
            }
        }
        
        public event Action<float> OnDebtChanged;

        private void OnEnable()
        {
            if (timeManager != null)
            {
                timeManager.OnHourTick += ApplyHourlyInterest;
            }
        }
        
        private void OnDisable()
        {
            if (timeManager != null)
            {
                timeManager.OnHourTick -= ApplyHourlyInterest;
            }
        }

        /*
         * Permet de contracter un prét et met l'argent dans le
         * portefeuille du joueur
         */
        public void TakeLoan()
        {
            Loan newLoan = new Loan(loanAmount);
            loans.Add(newLoan);

            if (economyManager != null)
            {
                economyManager.AddMoney(Mathf.RoundToInt(loanAmount));
            }

            PlayLoanSound();
            OnDebtChanged?.Invoke(TotalDebt);
        }

        /*
         * Applique les 2 pourcent d'interets toutes les heures
         */
        public void ApplyHourlyInterest()
        {
            if (loans.Count == 0)
            {
                return;
            }

            for (int i = 0; i < loans.Count; i++)
            {
                // Ajout les interets de cette heure à ceux précédents
                float addedInterest = loans[i].Total() * hourlyInterestRate;
                loans[i].Interest += addedInterest;
            }
            
            OnDebtChanged?.Invoke(TotalDebt);
        }

        private void PlayLoanSound()
        {
            if (bankAudioSource == null || takeLoanClip == null)
            {
                return;
            }

            bankAudioSource.PlayOneShot(takeLoanClip);
        }
    }
}