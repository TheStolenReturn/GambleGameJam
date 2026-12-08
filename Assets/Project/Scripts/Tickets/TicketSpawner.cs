using UnityEngine;

namespace Project.Scripts.Tickets
{
    /*
     * Gère l'apparition des tickets au bon endroit et lie
     * ticket factory et scratch controller
     */
    public class TicketSpawner : MonoBehaviour
    {
        [Header("Références Préfab et Scène")]
        [SerializeField] private TicketView ticketPrefab;
        [SerializeField] private ScratchController scratchController;
        [SerializeField] private Transform printerSpawnPoint;

        private TicketView currentView;
        private readonly TicketFactory factory = new TicketFactory();

        /*
         * Récupère la position du ticket actuel 
         */
        public Vector3 CurrentTicketPosition
        {
            get
            {
                if (currentView != null)
                {
                    return currentView.transform.position;
                }

                return printerSpawnPoint != null ? printerSpawnPoint.position : transform.position;
            }
        }
        
        /*
         * génère les données du ticket aléatoirement,
         * instancie le préfab et l'enregistre pour scratchController
         */
        public void SpawnTicket(TicketData data)
        {
            if (data == null || ticketPrefab == null || printerSpawnPoint == null)
            {
                Debug.LogError("Il manque soit le TicketPrefab, soit TicketData ou soit SpawnPoint dans TicketSpawner");
                return;
            }
            ClearTicket();

            TicketInstance instance = factory.Create(data);
            if (instance == null)
            {
                return;
            }
            
            currentView = Instantiate(ticketPrefab, printerSpawnPoint.position, printerSpawnPoint.rotation);
            if (scratchController != null)
            {
                scratchController.SetTicket(instance, currentView);
            }
        }

        /*
         * Supprime le visuel du ticket s'il existe encore dans la scène
         */
        public void ClearTicket()
        {
            if (currentView != null)
            {
                Destroy(currentView.gameObject);
                currentView = null;
            }
        }

    }
}