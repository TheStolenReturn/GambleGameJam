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
        [Tooltip("Nombre d'heures en jeu après 08h00 avant que le ticket soit débloqué (0, 5 ou 10)")]
        public float UnlockAfterHours = 0f;

        [Header("Visuel 3D")]
        [Tooltip("Prefab TicketView propre à ce ticket (laisse vide pour utiliser le prefab par défaut du Spawner)")]
        public TicketView TicketPrefab;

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