using System;
using Project.Scripts.Economie;
using Project.Scripts.Effects;
using UnityEngine;

namespace Project.Scripts.Tickets
{
    /*
     * Gère l'oganisation générale du ticket instancié,
     * communication entre ticket view, scratchCellView, Ticket Instance,
     * Effectmanager, Economymanager, TicketSpawner, HudView
     */
    public class ScratchController : MonoBehaviour
    {
        [Header("Dépendances")] 
        [SerializeField] private EffectManager effectManager;
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private TicketSpawner ticketSpawner;

        [Header("Audio Révélation")]
        [SerializeField] private AudioSource revealAudioSource;
        [SerializeField] private AudioClip normalCellClip;
        [SerializeField] private AudioClip cashoutClip;
        [SerializeField] private Vector2 normalPitchRange = new Vector2(0.95f, 1.15f);
        
        private TicketInstance current;
        private TicketView currentView;

        public bool HasInspectedTicket => currentView != null && currentView.IsInspected;
        
        // Permet d'alerte l'IU donc icones / autres que il c'est passé qqch en rapport avec celle-ci
        public event Action<int, int> OnCellRevealed;
        public event Action OnTicketDestroyed;
        public event Action<int> OnTicketCashedOut;

        /*
         * Enregistre le ticket actuellement inspecté par le joueur
         */
        public void SetActiveTicket(TicketInstance t, TicketView view)
        {
            current = t;
            currentView = view;
            
            // Avec (indexCase (ici initialisation donc 0 à 24), gain)
            OnCellRevealed?.Invoke(-1, current != null ? current.CurrentGain() : 0);
        }

        /*
         * Si la cellulle a fini d'être grattée alors on regarde
         * quel est sa catégorie et on déclenche les effets ou pas
         * en fonction.
         */
        public void OnCellScratched(int index)
        {
            if (current == null)
            {
                return;
            }

            RevealResult result = current.Reveal(index);
            if (result == RevealResult.Ignored)
            {
                return;
            }
            
            if (result == RevealResult.Normal)
            {
                PlayNormalCellSound();
                OnCellRevealed?.Invoke(index, current.CurrentGain());
                return;
            }

            ITicketEffect effect = current.Cells[index]?.Effect;
            
            CleanupCurrentTicket();
            OnTicketDestroyed?.Invoke();
            
            if (effect != null && effectManager != null)
            {
                effectManager.Trigger(effect);
            }
        }

        /*
         * Encaisse gains du ticket actuel
         */
        public void Cashout()
        {
            if (current == null || current.IsDestroyed)
            {
                return;
            }

            int gain = current.Cashout();

            if (gain > 0 && economyManager != null)
            {
                economyManager.AddMoney(gain);
                PlayCashoutSound();
            }

            CleanupCurrentTicket();
            // Récupération du gain actuel de la case, peut etre
            // récupéré pour être affiché sur UI
            OnTicketCashedOut?.Invoke(gain);
        }
        
        /*
         * Nettoie le ticket avec effet de destruction 
         */
        private void CleanupCurrentTicket()
        {
            TicketView viewToRemove = currentView;
            currentView = null;
            current = null;

            if (ticketSpawner != null && viewToRemove != null)
            {
                ticketSpawner.ClearTicket(viewToRemove);
            }
            else if (viewToRemove != null)
            {
                viewToRemove.PlayDestroyEffect();
            }
        }

        private void PlayNormalCellSound()
        {
            if (revealAudioSource == null || normalCellClip == null) return;

            revealAudioSource.pitch = UnityEngine.Random.Range(normalPitchRange.x, normalPitchRange.y);
            revealAudioSource.PlayOneShot(normalCellClip);
        }

        private void PlayCashoutSound()
        {
            if (revealAudioSource == null || cashoutClip == null) return;

            revealAudioSource.pitch = 1f;
            revealAudioSource.PlayOneShot(cashoutClip);
        }
    }
}