using System;
using Project.Scripts.Economie;
using Project.Scripts.Effects;
using UnityEngine;
using UnityEngine.UI;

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
        [SerializeField] private GraphicRaycaster tvRaycaster;

        [Header("Audio Révélation")]
        [SerializeField] private AudioSource revealAudioSource;
        [SerializeField] private AudioClip normalCellClip;
        [SerializeField] private AudioClip cashoutClip;
        [SerializeField] private Vector2 normalPitchRange = new Vector2(0.95f, 1.15f);
        
        private TicketInstance current;
        private TicketView currentView;
        private ScratchCellView activeCell;
        private bool canScratchAfterRelease;

        public bool HasInspectedTicket => currentView != null && currentView.IsInspected;
        public bool IsScratchingInProgress => activeCell != null;
        
        // Permet d'alerter l'IU donc icones / autres qu'il s'est passé qqch en rapport avec celle-ci
        public event Action<int, int> OnCellRevealed;
        public event Action OnTicketDestroyed;
        public event Action<int> OnTicketCashedOut;

        private void Update()
        {
            if (currentView == null || !currentView.IsReadyToScratch)
            {
                canScratchAfterRelease = false;
                return;
            }

            // Attend que le joueur ait relâché le clic de sélection après l'arrivée du ticket
            if (!canScratchAfterRelease && !Input.GetMouseButton(0))
            {
                canScratchAfterRelease = true;
            }
        }

        /*
         * Enregistre le ticket actuellement inspecté par le joueur
         */
        public void SetActiveTicket(TicketInstance t, TicketView view)
        {
            current = t;
            currentView = view;
            activeCell = null;
            canScratchAfterRelease = false;

            SetTvInteractable(currentView == null);
            
            // Avec (indexCase (ici initialisation donc 0 à 24), gain)
            OnCellRevealed?.Invoke(-1, current != null ? current.CurrentGain() : 0);
        }

        /*
         * Verrouille la première case grattée jusqu'à sa révélation complète
         * et fait surbriller la case en cours si le joueur tente d'en gratter une autre
         */
        public bool CanScratchCell(ScratchCellView cell)
        {
            if (current == null || current.IsDestroyed || cell == null)
            {
                return false;
            }

            // Bloque le grattage tant que le ticket n'est pas arrivé devant la caméra et que le clic initial n'a pas été relâché
            if (currentView == null || !currentView.IsReadyToScratch || !canScratchAfterRelease)
            {
                return false;
            }

            if (activeCell == null)
            {
                activeCell = cell;
                return true;
            }

            if (activeCell != cell)
            {
                activeCell.TriggerHighlight();
                return false;
            }

            return true;
        }

        /*
         * Si la cellule a fini d'être grattée alors on regarde
         * quelle est sa catégorie et on déclenche les effets ou pas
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

            activeCell = null;
            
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
         * Encaisse gains du ticket actuel (bloqué si une case est en cours de grattage)
         */
        public void Cashout()
        {
            if (current == null || current.IsDestroyed)
            {
                return;
            }

            if (IsScratchingInProgress)
            {
                activeCell.TriggerHighlight();
                return;
            }

            int gain = current.Cashout();

            if (gain > 0 && economyManager != null)
            {
                economyManager.AddMoney(gain);
                PlayCashoutSound();
            }

            CleanupCurrentTicket();
            // Récupération du gain actuel de la case, peut être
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
            activeCell = null;
            canScratchAfterRelease = false;

            SetTvInteractable(true);

            if (ticketSpawner != null && viewToRemove != null)
            {
                ticketSpawner.ClearTicket(viewToRemove);
            }
            else if (viewToRemove != null)
            {
                viewToRemove.PlayDestroyEffect();
            }
        }

        private void SetTvInteractable(bool interactable)
        {
            if (tvRaycaster != null)
            {
                tvRaycaster.enabled = interactable;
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