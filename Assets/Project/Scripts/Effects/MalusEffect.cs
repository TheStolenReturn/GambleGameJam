using UnityEngine;

namespace Project.Scripts.Effects
{
    /*
     * Classe générale pour les effets négatifs
     */
    public abstract class MalusEffect : EffectData
    {
        [Header("paramètres Malus")] 
        public float Duration = 2f;
    }
}