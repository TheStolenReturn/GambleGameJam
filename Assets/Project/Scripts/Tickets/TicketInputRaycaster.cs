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

        [Header("Layers de détection")] 
        [SerializeField] private LayerMask ticketLayer;
        [SerializeField] private LayerMask cellLayer;

        [Header("Paramètres Raycast")] 
        [SerializeField] private float maxRayDistance = 20f;

        private Vector3 lastMousePos;

        private void Awake()
        {
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }
        }

        public void Update()
        {
            if (mainCamera == null)
            {
                return;
            }
            
            // Si bouton gauche sourie clické vers bas alors selection ticket 
            if (Input.GetMouseButtonDown(0))
            {
                lastMousePos = Input.mousePosition;
                TrySelectTicket();
            }
            
            // Si on maintient le click gauche de la sourie, on scratch le marron
            if (Input.GetMouseButton(0))
            {
                TryScratchCell();
            }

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
        private void TryScratchCell()
        {
            // Détermine vitesse sourie
            float mouseDelta = (Input.mousePosition - lastMousePos).magnitude;
            // Evite les micro movement ( genre click ) de sourie
            if (mouseDelta <= 0.01f)
            {
                return;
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
                        cell.Scratch(mouseDelta);
                    }
                }
                
            }
        }
    }
}