using Project.Scripts.Effects;
using UnityEngine;

namespace Project.Scripts.Tickets
{
    public class TicketCell
    {
        public CellType Type;
        public Sprite Icon;
        public bool IsRevealed;
        public ITicketEffect Effect;

    }
}


