using Project.Scripts.Core;
using UnityEngine;

namespace Project.Scripts.Effects
{
    [CreateAssetMenu(fileName = "HourglassEffect", menuName = "Scriptable Objects/Effects/Malus/HourglassEffect")]
    public class HourglassEffect : MalusEffect
    {
        [Header("Paramètres Sablier")]
        [SerializeField] private float hoursSkipped = 1f;

        public override void Apply(GameContext ctx)
        {
            if (ctx == null)
            {
                return;
            }

            if (ctx.Time != null)
            {
                ctx.Time.SkipHours(hoursSkipped);
            }

            if (ctx.Fx != null)
            {
                ctx.Fx.PlayClockAccelerate();
            }
        }
    }
}