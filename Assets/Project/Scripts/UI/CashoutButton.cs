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
        

        public void OnClick()
        {
            if (scratchController == null)
            {
                Debug.LogWarning("ScrashController non assigné dans le CashoutButton");
                return;
            }
            
            scratchController.Cashout();
        }
    }
}