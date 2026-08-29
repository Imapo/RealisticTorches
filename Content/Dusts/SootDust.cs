using Microsoft.Xna.Framework;

namespace RealisticTorches.Content.Dusts
{
    public class SootDust : FallingDustBase
    {
        protected override int SettledLifetimeFrames => 60 * 8; // 8 секунд
        protected override Color SettledColor => new Color(40, 40, 45);
        protected override float Gravity => 0.05f;
    }
}