using System;
using System.Collections;
using Project.Scripts.UI;
using UnityEngine;

namespace Project.Scripts.Tickets
{
    /*
     * Fait le parallèle entre la partie création logique du ticket
     * donc ticket instance et les 25 cases de ScratchCellView
     */
    public class TicketView : MonoBehaviour
    {
        [Header("Références des 25 cases")]
        [SerializeField] private Transform cellsContainer;
        [SerializeField] private ScratchCellView[] cellViews = new ScratchCellView[25];

        [Header("UI Cashout sur le ticket")]
        [SerializeField] private GameObject cashoutCanvas;
        
        [Header("Animation d'inspection")] 
        [SerializeField] private float moveDuration = 0.25f;
        
        public bool IsInspected { get; private set; }
        public bool IsReadyToScratch { get; private set; }
        public TicketInstance Instance { get; private set; }

        private ScratchController controller;
        private Rigidbody rb;
        private Coroutine moveRoutine;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();

            // remplissage auto tableau si pas renseigné dans editeur
            if ((cellViews == null || cellViews.Length == 0
                                   || cellViews[0] == null) && cellsContainer != null)
            {
                cellViews = cellsContainer.GetComponentsInChildren<ScratchCellView>(true);
            }
        }

        /*
         * Active la chute physique du ticket à sa sortie de l'imprimante
         */
        public void EnablePhysics(Vector3 initialImpulse)
        {
            if (rb == null) rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.useGravity = true;
                rb.AddForce(initialImpulse, ForceMode.Impulse);
                rb.AddTorque(UnityEngine.Random.insideUnitSphere * 0.15f, ForceMode.Impulse);
            }
        }

        /*
         * Associe données aléatoires de ticket instance aux 25 cases du ticket
         */
        public void Bind(TicketInstance instance, ScratchController scratchController)
        {
            if (instance == null || instance.Cells == null)
            {
                Debug.LogError("Pas d'instance de ticketInstance");
                return;
            }

            Instance = instance;
            controller = scratchController;

            // Si le ticket est initialisé, il ne doit pas être grattable
            IsInspected = false;
            IsReadyToScratch = false;
            
            if (cashoutCanvas != null)
            { 
                cashoutCanvas.SetActive(false); 
               
                CashoutButton cashoutBtn = cashoutCanvas.GetComponentInChildren<CashoutButton>(true);
                if (cashoutBtn != null) 
                { 
                    cashoutBtn.Init(controller); 
                } 
            }

            // Initialisation des 25 cellulles 
            int count = Mathf.Min(cellViews.Length, instance.Cells.Length);
            for (int i = 0; i < count; i++)
            {
                if (cellViews[i] != null && instance.Cells[i] != null)
                {
                    cellViews[i].Init(i, instance.Cells[i].Icon, controller);
                }
            }
        }
        
        /*
         * Déplace le ticket devant la camera du joueur
         */
        public void MoveToCamera(Transform holdPoint)
        {
            if (holdPoint == null || IsInspected)
            {
                return;
            }

            if (controller != null && controller.HasInspectedTicket)
            {
                return;
            }

            IsInspected = true;
            IsReadyToScratch = false;

            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.isKinematic = true;
            }

            if (controller != null)
            {
                controller.SetActiveTicket(Instance, this);
            }
            
            if (cashoutCanvas != null)
            { 
                cashoutCanvas.SetActive(true);
            }

            if (moveRoutine != null)
            {
                StopCoroutine(moveRoutine);
            }

            moveRoutine = StartCoroutine(MoveRoutine(holdPoint));
        }

        /*
         * Bouge le ticket devant la caméra de façon fluide
         */
        private IEnumerator MoveRoutine(Transform holdPoint)
        {
            transform.SetParent(holdPoint, true);

            Vector3 startPos = transform.localPosition;
            Quaternion startRot = transform.localRotation;
            float elapsed = 0f;

            while (elapsed < moveDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / moveDuration);
                // Création du movement fluide de la caméra
                float smoothT = t * t * (3f - 2f * t);

                transform.localPosition = Vector3.Lerp(startPos, Vector3.zero, smoothT);
                transform.localRotation = Quaternion.Slerp(startRot, Quaternion.identity, smoothT);

                yield return null;
            }

            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            moveRoutine = null;
            IsReadyToScratch = true;
        }

        /*
         * Détruit ticket / retire du jeu
         */
        public void PlayDestroyEffect()
        {
            IsInspected = false;
            IsReadyToScratch = false;
            Destroy(gameObject);
        }
    }
}