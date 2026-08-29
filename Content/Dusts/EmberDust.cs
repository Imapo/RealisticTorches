using Microsoft.Xna.Framework;
using Terraria;

namespace RealisticTorches.Content.Dusts
{
    public class EmberDust : FallingDustBase
    {
        protected override int SettledLifetimeFrames => 60 * 15; // 15 секунд
        protected override Color SettledColor => new Color(255, 120, 40);
        protected override float Gravity => 0.12f;
        protected override float Bounciness => 0.5f;

        public override void OnSpawn(Dust dust)
        {
            base.OnSpawn(dust);
            dust.noLight = false;
            dust.color = new Color(255, 140 + Main.rand.Next(60), 40, 200);
        }
    }
}