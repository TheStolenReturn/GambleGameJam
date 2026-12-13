using Project.Scripts.Core;
using UnityEngine;

namespace Project.Scripts.Tickets
{
    /*
     * Lanceur de raycast sur le ticket pour le gratter et révéler
     * les différentes cases du ticket
     * Sert aussi pour attraper un ticket qui provient de l'imprimante
     */
    public class TicketInputRaycaster : MonoBehaviour
    {
        [Header("Références Caméra et position")] 
        [SerializeField] private Camera mainCamera;
        [SerializeField] private Transform ticketHoldPoint;
        [SerializeField] private ScratchController scratchController;
        [SerializeField] private TvCameraFocus tvCameraFocus;

        [Header("Layers de détection")] 
        [SerializeField] private LayerMask ticketLayer;
        [SerializeField] private LayerMask cellLayer;

        [Header("Paramètres Raycast")] 
        [SerializeField] private float maxRayDistance = 20f;

        [Header("Audio de grattage")]
        [SerializeField] private AudioSource scratchAudioSource;
        [SerializeField] private float stopDelay = 0.08f;
        [SerializeField] private Vector2 pitchRange = new Vector2(0.9f, 1.15f);

        private Vector3 lastMousePos;
        private float lastScratchTime = -10f;
        private float baseScratchVolume = 1f; 

        private void Awake()
        {
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }

            if (scratchAudioSource != null) 
            {
                baseScratchVolume = scratchAudioSource.volume; 
            } 
        }

        public void Update()
        {
            if (mainCamera == null)
            {
                return;
            }

            // Bloque tout grattage ou sélection si la partie est terminée ou si on regarde la TV
            bool isGameOver = GameManager.Instance != null && GameManager.Instance.State == GameState.GameOver;
            bool isFocusedOnTv = tvCameraFocus != null && tvCameraFocus.IsFocusedOnTv;

            if (isGameOver || isFocusedOnTv)
            {
                UpdateScratchSound(0f);
                return;
            }
            
            // Si bouton gauche sourie clické vers bas alors selection ticket (uniquement si aucun ticket n'est déjà en main)
            if (Input.GetMouseButtonDown(0))
            {
                lastMousePos = Input.mousePosition;
                if (scratchController == null || !scratchController.HasInspectedTicket)
                {
                    TrySelectTicket();
                }
            }
            
            // Si on maintient le click gauche de la sourie, on scratch le marron
            float scratchSpeed = 0f;
            if (Input.GetMouseButton(0))
            {
                scratchSpeed = TryScratchCell();
            }

            UpdateScratchSound(scratchSpeed);

            lastMousePos = Input.mousePosition;
        }

        /*
         * Detecte click sur ticket sur l'imprimante et l'amène devant la caméra du joueur
         */
        private void TrySelectTicket()
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, maxRayDistance, ticketLayer))
            {
                TicketView ticket = hit.collider.GetComponentInParent<TicketView>();
                if (ticket != null && !ticket.IsInspected)
                {
                    ticket.MoveToCamera(ticketHoldPoint);
                }
            }
        }
        
        /*
         * Gratte la case derrière la sourie, si ticket bien devant l'écran
         */
        private float TryScratchCell()
        {
            // Détermine vitesse sourie
            float mouseDelta = (Input.mousePosition - lastMousePos).magnitude;
            // Evite les micro movement ( genre click ) de sourie
            if (mouseDelta <= 0.01f)
            {
                return 0f;
            }

            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, maxRayDistance, cellLayer))
            {
                ScratchCellView cell = hit.collider.GetComponent<ScratchCellView>();
                if (cell != null)
                {
                    TicketView parentTicket = cell.GetComponentInParent<TicketView>();
                    if (parentTicket != null && parentTicket.IsInspected)
                    {
                        cell.ScratchAtWorldPoint(hit.point);
                        return mouseDelta;
                    }
                }
            }

            return 0f;
        }

        /*
         * Garde le son fluide pendant les allers-retours et module le pitch selon la vitesse
         */
        private void UpdateScratchSound(float scratchSpeed)
        {
            if (scratchAudioSource == null)
            {
                return;
            }

            if (scratchSpeed > 0f)
            {
                lastScratchTime = Time.time;

                if (!scratchAudioSource.isPlaying)
                {
                    scratchAudioSource.Play();
                }

                float speedT = Mathf.Clamp01(scratchSpeed / 25f);
                scratchAudioSource.pitch = Mathf.Lerp(pitchRange.x, pitchRange.y, speedT);
                scratchAudioSource.volume = baseScratchVolume * Mathf.Lerp(0.55f, 1f, speedT); 
            }
            else if (scratchAudioSource.isPlaying && Time.time - lastScratchTime > stopDelay)
            {
                scratchAudioSource.Stop();
            }
        }
    }
}