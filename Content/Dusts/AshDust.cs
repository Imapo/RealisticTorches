using Microsoft.Xna.Framework;

namespace RealisticTorches.Content.Dusts
{
    public class AshDust : FallingDustBase
    {
        protected override int SettledLifetimeFrames => 60 * 10; // 10 секунд
        protected override Color SettledColor => new Color(180, 180, 180);
        protected override float Gravity => 0.03f;
    }
}