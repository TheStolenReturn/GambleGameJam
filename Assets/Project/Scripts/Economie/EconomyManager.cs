using System;
using UnityEngine;

namespace Project.Scripts.Economie
{
    public class EconomyManager : MonoBehaviour
    {
        [Header("Références et départ")] 
        [SerializeField] private BankSystem bankSystem;
        [SerializeField] private int startingMoney = 0;
        
        public int Money { get; private set; }
        public int TotalGains { get; private set; }
        public int TotalSpent { get; private set; }
        public float TotalDebt => bankSystem != null ? bankSystem.TotalDebt : 0f;

        public event Action<int> OnMoneyChanged;

        private void Start()
        {
            ResetEconomy();
        }

        public void ResetEconomy()
        {
            Money = startingMoney;
            TotalGains = 0;
            TotalSpent = 0;
            OnMoneyChanged?.Invoke(Money);
        }
        
        // Ajouter de l'argent gagné (tickets / cashout) dans le portefeuille du joueur
        public void AddMoney(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            Money += amount;
            TotalGains += amount;
            OnMoneyChanged?.Invoke(Money);
        }

        // Ajouter l'argent d'un prêt bancaire (n'est pas compté comme un gain)
        public void AddLoanMoney(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            Money += amount;
            OnMoneyChanged?.Invoke(Money);
        }

        /*
         * Permet de vérifier que l'on peut payer l'item
         * ( ou chose ) que l'on veut acheter 
         */
        public bool TrySpend(int amount)
        {
            if (amount < 0 || Money < amount)
            {
                return false;
            }

            Money -= amount;
            TotalSpent += amount;
            OnMoneyChanged?.Invoke(Money);
            return true;
        }

        /*
         * Exprime le score final qui va notamment être affiché
         * à la fin de la partie ( cela représente les bénéfices /
         * pertes finales )
         */
        public int NetScore()
        {
            return Mathf.RoundToInt(Money - TotalDebt);
        }
    }
}