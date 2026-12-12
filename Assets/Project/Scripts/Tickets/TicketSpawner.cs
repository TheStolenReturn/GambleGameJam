using System.Collections.Generic;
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
        
        [Header("Audio Imprimante")]
        [SerializeField] private AudioSource printerAudioSource;
        [SerializeField] private AudioClip printTicketClip;
        [SerializeField] private Vector2 printPitchRange = new Vector2(0.95f, 1.05f);

        [Header("Physique d'impression")]
        [SerializeField] private float ejectForce = 1.2f;
        [SerializeField] private float randomSpread = 0.03f;

        private readonly List<TicketView> spawnedTickets = new List<TicketView>();
        private readonly TicketFactory factory = new TicketFactory();

        /*
         * Récupère la position du dernier ticket apparu ou du point de spawn
         */
        public Vector3 CurrentTicketPosition
        {
            get
            {
                spawnedTickets.RemoveAll(t => t == null);
                if (spawnedTickets.Count > 0)
                {
                    return spawnedTickets[spawnedTickets.Count - 1].transform.position;
                }

                return printerSpawnPoint != null ? printerSpawnPoint.position : transform.position;
            }
        }
        
        /*
         * génère les données du ticket aléatoirement,
         * instancie le préfab avec physique et l'initialise
         */
        public void SpawnTicket(TicketData data)
        {
            if (data == null || ticketPrefab == null || printerSpawnPoint == null)
            {
                Debug.LogError("Il manque soit le TicketPrefab, soit TicketData ou soit SpawnPoint dans TicketSpawner");
                return;
            }

            TicketInstance instance = factory.Create(data);
            if (instance == null)
            {
                return;
            }

            Vector3 offset = new Vector3(
                Random.Range(-randomSpread, randomSpread),
                0f,
                Random.Range(-randomSpread, randomSpread)
            );

            TicketView newView = Instantiate(ticketPrefab, printerSpawnPoint.position + offset, printerSpawnPoint.rotation);
            spawnedTickets.Add(newView);

            newView.Bind(instance, scratchController);
            newView.EnablePhysics(printerSpawnPoint.forward * ejectForce);
            PlayPrintSound();
        }

        /*
         * Retire un ticket précis de la liste (ou tous s'il n'est pas précisé)
         */
        public void ClearTicket(TicketView viewToRemove = null)
        {
            if (viewToRemove != null)
            {
                spawnedTickets.Remove(viewToRemove);
                Destroy(viewToRemove.gameObject);
                return;
            }

            for (int i = 0; i < spawnedTickets.Count; i++)
            {
                if (spawnedTickets[i] != null)
                {
                    Destroy(spawnedTickets[i].gameObject);
                }
            }
            spawnedTickets.Clear();
        }
        
        private void PlayPrintSound()
        {
            if (printerAudioSource == null || printTicketClip == null) return;

            printerAudioSource.pitch = Random.Range(printPitchRange.x, printPitchRange.y);
            printerAudioSource.PlayOneShot(printTicketClip);
        }
    }
}