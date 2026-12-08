using Project.Scripts.Core;
using UnityEngine;

namespace Project.Scripts.Effects
{
    [CreateAssetMenu(fileName = "BombEffect", menuName = "Scriptable Objects/Effects/Malus/BombEffect")]
    public class BombEffect : MalusEffect
    {
        [Header("Paramètres Bombe")] 
        [SerializeField] private int livesLost = 1;
        [SerializeField] private float shakeIntensity = 0.5f;
        [SerializeField] private float shakeDuration = 0.4f;

        public override void Apply(GameContext ctx)
        {
            if (ctx == null)
            {
                return;
            }
            
            // Bombe provoque perte vie
            if (ctx.Game != null)
            {
                ctx.Game.LoseLife(livesLost);
            }

            // Bombe provoque explosion et camera shake
            if (ctx.Fx != null)
            {
                if (ctx.Spawner != null)
                {
                    ctx.Fx.SpawnExplosion(ctx.Spawner.CurrentTicketPosition);
                }
                
                ctx.Fx.ShakeCamera(shakeIntensity * Intensity, shakeDuration);
            }
        }
        
    }
}