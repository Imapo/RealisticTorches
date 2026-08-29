using Microsoft.Xna.Framework;
using Terraria;

namespace RealisticTorches.Content.Dusts
{
    public class EmberDust : FallingDustBase
    {
        protected override int SettledLifetimeFrames => 60 * 5; // 5 секунд, угольки быстро гаснут
        protected override Color SettledColor => new Color(255, 120, 40);
        protected override float Gravity => 0.1f;

        public override void OnSpawn(Dust dust)
        {
            base.OnSpawn(dust);
            dust.noLight = false;
            // Задаём яркий цвет уголька прямо здесь
            dust.color = new Color(255, 140 + Main.rand.Next(60), 40, 200);
        }
    }
}