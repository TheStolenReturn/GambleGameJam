using System.Collections.Generic;
using UnityEngine;

namespace Project.Scripts.Tickets
{
    /*
     * Stocke toutes les données reliés au ticket donné
     */
    [CreateAssetMenu(fileName = "TicketData", menuName = "Scriptable Objects/TicketData")]
    public class TicketData : ScriptableObject
    {
        [Header("Identité & Prix")]
        public string Name;
        public RiskLevel Risk;
        public int Price;
        public bool IsGolden;

        [Header("Composition des 25 cases")]
        public int NormalCount;
        public Sprite NormalIcon;
        public List<SpecialCellEntry> Specials;

        [Header("Courbe de gains exponentiels")]
        public float CurveA = 0.42f;
        public float CurveR = 1.42f;
        public float BreakEvenMultiplier;
    }
}