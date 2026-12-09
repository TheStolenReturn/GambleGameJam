using UnityEngine;

namespace Project.Scripts.Core
{
    /*
     * Contient toutes les variables du jeux, notamment au niveau temps,
     * la durée de jeux et au niveau des ressources du joueur,
     * sa vie, et le prix de la vie / les interets...
     */
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Scriptable Objects/GameConfig")]
    public class GameConfig : ScriptableObject
    {
        [Header("Temps")]
        public float RealDurationSeconds = 600;
        public float SecondsPerHour = 37.5f;
        public int StartHour = 8;
        public int EndHour = 24;
        
        [Header("Vies et Economies")]
        public int StartingLives = 3;
        public int LoanAmount = 1000;
        public float InterestRate = 0.02f;
        public int LifePrice = 2000;
    }
}