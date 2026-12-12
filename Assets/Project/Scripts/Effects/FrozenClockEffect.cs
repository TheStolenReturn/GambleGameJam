using Project.Scripts.Core;
using UnityEngine;

namespace Project.Scripts.Effects
{
    [CreateAssetMenu(fileName = "FrozenClockEffect", menuName = "Scriptable Objects/Effects/Bonus/FrozenClockEffect")]
    public class FrozenClockEffect : BonusEffect
    {
        [Header("Paramètres Horloge Gelée")]
        [SerializeField] private float freezeDurationSeconds = 12.5f;

        public override void Apply(GameContext ctx)
        {
            if (ctx == null || ctx.Time == null)
            {
                return;
            }

            ctx.Time.FreezeTime(freezeDurationSeconds);
            ctx.Fx?.PlayClockFreeze();
        }
    }
}