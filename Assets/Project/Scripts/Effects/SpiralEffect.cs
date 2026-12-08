using Project.Scripts.Core;
using UnityEngine;

namespace Project.Scripts.Effects
{
    [CreateAssetMenu(fileName = "SpiralEffect", menuName = "Scriptable Objects/Effects/Malus/SpiralEffect")]
    public class SpiralEffect : MalusEffect
    {
        public override void Apply(GameContext ctx)
        {
            if (ctx == null || ctx.Fx == null)
            {
                return;
            }

            ctx.Fx.PlayBlur(Duration);
        }
    }
}