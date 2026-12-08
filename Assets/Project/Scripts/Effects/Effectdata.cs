using Project.Scripts.Core;
using UnityEngine;

namespace Project.Scripts.Effects
{
    /*
     * Classe mère de touts les effets de cases spéciales
     */
    public abstract class EffectData : ScriptableObject, ITicketEffect
    {
        [Header("Données visuelles et sonores")]
        public string Name;
        public AudioClip Sound;
        public GameObject VfxPrefab;
        public float Intensity = 1f;

        public abstract void Apply(GameContext ctx);
    }
}