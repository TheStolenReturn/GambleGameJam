using System.Collections.Generic;
using UnityEngine;

namespace Project.Scripts.Tickets
{
    /*
     * Partie logique du ticket ( ticket actuel instancié donné )
     */
    public class TicketInstance
    {
        // Permet l'accès facile aux valeurs sans pouvoir les modifiers
        public TicketData Data { get; private set; }
        public TicketCell[] Cells { get; private set; }
        public int NormalsRevealed { get; private set; }
        public bool IsDestroyed { get; private set; }

        public TicketInstance(TicketData data, List<TicketCell> generatedCells)
        {
            Data = data;
            // Instantiation nombre de cellules à 25 par défaut pour chaque ticket
            Cells = new TicketCell[25];
            
            // Permet que si un ticket est généré avec moins de cellules cela ne crée pas un erreur
            int count = Mathf.Min(25, generatedCells.Count);
            for (int i = 0; i < count; i++)
            {
                Cells[i] = generatedCells[i];
            }

            NormalsRevealed = 0;
            IsDestroyed = false;

            Shuffle();
        }
        
        public int CurrentGain()
        {
            if (IsDestroyed || Data == null)
            {
                return 0;
            }
            // Calcule le gain actuel du ticket en fonction des parametre sités
            return GainCalculator.Gain(Data.Price, NormalsRevealed, 
                                          Data.CurveA, Data.CurveR); 
        }

        public RevealResult Reveal(int index)
        {
            if (IsDestroyed || index < 0 || index >= Cells.Length)
            {
                return RevealResult.Ignored;
            }
            
            // Si cellule à l'index sité est null ou déjà révélé alors on ignore le résultat
            TicketCell cell = Cells[index];
            if (cell == null || cell.IsRevealed)
            {
                return RevealResult.Ignored;
            }

            // On met la case comme révealed et ducoup en fonction du type de la cellule on exécute certains résultats
            cell.IsRevealed = true;
            if (cell.Type == CellType.Normal)
            {
                NormalsRevealed++;
                return RevealResult.Normal;
            }

            IsDestroyed = true;
            if (cell.Type == CellType.Malus)
            {
                return RevealResult.Malus;
            }

            return RevealResult.Bonus;
        }
        
        /*
         * Si le joueur veut arréter, il peut cashout et donc encaisser les gains
         */
        public int Cashout()
        {
            if (IsDestroyed)
            {
                return 0;
            }

            int gain = CurrentGain();
            IsDestroyed = true;
            return gain;
        }
        
        /*
         * Mélange les différentes cases du ticket aléatoirement
         */
        private void Shuffle()
        {
            for (int i = Cells.Length - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                TicketCell temp = Cells[i];
                Cells[i] = Cells[j];
                Cells[j] = temp;
            }
        }
    }
}