using Project.Scripts.Core;
using UnityEngine;

namespace Project.Scripts.Effects
{
    [CreateAssetMenu(fileName = "FlashEffect", menuName = "Scriptable Objects/Effects/Malus/FlashEffect")]
    public class FlashEffect : MalusEffect
    {
        public override void Apply(GameContext ctx)
        {
            if (ctx == null || ctx.Fx == null)
            {
                return;
            }

            ctx.Fx.PlayFlash(Duration);
        }
    }
}