using Project.Scripts.Tickets;
using UnityEngine;

namespace Project.Scripts.UI
{
    /*
     * Boutton qui permet au joueur de cashout sont le gain / perte
     */
    public class CashoutButton : MonoBehaviour
    {
        [Header("Références")]
        [SerializeField] private ScratchController scratchController;

        public void Init(ScratchController controller)
        {
            scratchController = controller;
        }

        private void Awake()
        {
            if (scratchController == null)
            {
                scratchController = FindFirstObjectByType<ScratchController>();
            }
        }

        public void OnClick()
        {
            if (scratchController == null)
            {
                Debug.LogWarning("ScratchController non assigné dans le CashoutButton");
                return;
            }

            scratchController.Cashout();
        }
    }
}