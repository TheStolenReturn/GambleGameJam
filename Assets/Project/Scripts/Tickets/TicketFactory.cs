using System.Collections.Generic;
using Project.Scripts.Effects;
using UnityEngine;

namespace Project.Scripts.Tickets
{
    /*
     * Transforme un ticket data en ticket instance ( sert juste de passerelle )
     */
    public class TicketFactory
    {
        public TicketInstance Create(TicketData data)
        {
            if (data == null)
            {
                Debug.LogWarning("La data du ticket reçu par ticketFactory est null");
                return null;
            }

            List<TicketCell> cells = new List<TicketCell>(25);

            /*
             * Ajout des cases normales en fonction du nb de cases normales décidés
             */
            for (int i = 0; i < data.NormalCount; i++)
            {
                cells.Add(CreateNormalCell(data));
            }
            
            /*
             * Choix des cases malus et bonus
             */
            if (data.Specials != null)
            {
                foreach (SpecialCellEntry entry in data.Specials)
                {
                    if (entry == null || entry.cell == null)
                    {
                        continue;
                    }

                    for (int i = 0; i < entry.count; i++)
                    {
                        cells.Add(new TicketCell
                        {
                            Type = entry.cell.Type,
                            Icon = entry.cell.Icon,
                            IsRevealed = false,
                            Effect = entry.cell.Effect as ITicketEffect
                        });
                    }

                    
                }
            }
            
            // Vérification que le nombre de cases est bien de 25 ou inférieur
            while (cells.Count < 25)
            {
                Debug.LogWarning($"TicketData '{data.Name}' contient {cells.Count}/25 cases. Complété avec des cases normales.");
                cells.Add(CreateNormalCell(data));
            }

            return new TicketInstance(data, cells);


        }
        
        private TicketCell CreateNormalCell(TicketData data)
        {
            return new TicketCell
            {
                Type = CellType.Normal,
                Icon = data.NormalIcon,
                IsRevealed = false,
                Effect = null
            };
        }
    }
}