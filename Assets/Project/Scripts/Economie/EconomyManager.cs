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
        public event Action<int> OnMoneyChanged;

        private void Start()
        {
            Money = startingMoney;
            OnMoneyChanged?.Invoke(Money);
        }
        
        // Ajouter de l'argent dans le portefeuille du joueur
        public void AddMoney(int amount)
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
            float debt = bankSystem != null ? bankSystem.TotalDebt : 0f;
            return Mathf.RoundToInt(Money - debt);
        }
    }
}