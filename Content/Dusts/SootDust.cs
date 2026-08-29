using Microsoft.Xna.Framework;

namespace RealisticTorches.Content.Dusts
{
    public class SootDust : FallingDustBase
    {
        protected override int SettledLifetimeFrames => 60 * 20; // 20 секунд
        protected override Color SettledColor => new Color(40, 40, 45);
        protected override float Gravity => 0.08f;
        protected override float Bounciness => 0.2f;
    }
}