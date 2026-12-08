using Project.Scripts.Core;
using Project.Scripts.Tickets;
using UnityEngine;

namespace Project.Scripts.Effects
{
    [CreateAssetMenu(fileName = "GoldenTicketEffect", menuName = "Scriptable Objects/Effects/Bonus/GoldenTicketEffect")]
    public class GoldenTicketEffect : BonusEffect
    {
        [Header("Paramètres Ticket Doré")]
        [SerializeField] private TicketData goldenTicketData;

        public override void Apply(GameContext ctx)
        {
            if (ctx == null || ctx.Spawner == null)
            {
                return;
            }

            if (goldenTicketData == null)
            {
                Debug.LogWarning("GoldenTicketEffect : goldenTicketData non assigné !");
                return;
            }

            ctx.Spawner.SpawnTicket(goldenTicketData);
        }
    }
}