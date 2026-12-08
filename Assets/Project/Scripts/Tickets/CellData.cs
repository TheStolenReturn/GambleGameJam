
using UnityEngine;
using Project.Scripts.Effects;

namespace Project.Scripts.Tickets
{
    [CreateAssetMenu(fileName = "CellData", menuName = "Scriptable Objects/CellData")]
    public class CellData : ScriptableObject
    {
        public CellType Type;
        public Sprite Icon;
        public EffectData Effect;
    }
}

