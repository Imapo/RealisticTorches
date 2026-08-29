using Microsoft.Xna.Framework;

namespace RealisticTorches.Content.Dusts
{
    public class AshDust : FallingDustBase
    {
        protected override int SettledLifetimeFrames => 60 * 25; // 25 секунд
        protected override Color SettledColor => new Color(180, 180, 180);
        protected override float Gravity => 0.05f;
        protected override float Bounciness => 0.3f;
    }
}