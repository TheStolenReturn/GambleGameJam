using Project.Scripts.Core;
using Project.Scripts.Tickets;
using UnityEngine;

namespace Project.Scripts.Economie
{
    /*
     * Permet de relier la boutique à l'économie / achat vie ou imprimante
     */
    public class ShopSystem : MonoBehaviour
    {
        [Header("Dépendances")] 
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private TicketSpawner ticketSpawner;

        [Header("Tarifs Boutique")] 
        [SerializeField] private int lifePrice = 2000;


        
        /*
         * Permet d'acheter une vie si le joueur n'est pas au max ( 3 )
         */
        public bool BuyLife()
        {
            if (economyManager == null || gameManager == null)
            {
                return false;
            }

            if (gameManager.Lives >= gameManager.MaxLives)
            {
                return false;
            }

            // On teste si le joueur peut payer la vie sinon, on retourne faux
            if (!economyManager.TrySpend(lifePrice))
            {
                return false;
            }

            gameManager.AddLife();
            return true;
        }

        /*
         * Permet d'acheter un ticket et lance l'impression sur l'imprimante
         */
        public bool BuyTicket(TicketData data)
        {
            if (data == null || economyManager == null || ticketSpawner == null)
            {
                return false;
            }

            if (!economyManager.TrySpend(data.Price))
            {
                return false;
            }
            
            ticketSpawner.SpawnTicket(data);
            return true;
        }
    }
}