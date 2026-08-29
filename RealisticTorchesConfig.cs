using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace RealisticTorches
{
    public class RealisticTorchesConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ServerSide;

        [DefaultValue(30f)]
        [Range(5f, 600f)]
        [Increment(1f)]
        public float BurnTimeSeconds { get; set; } = 30f;

        [DefaultValue(0.15f)]
        [Range(0f, 1f)]
        [Increment(0.05f)]
        public float BurnTimeVariance { get; set; } = 0.15f;

        [DefaultValue(true)]
        public bool LeaveAshes { get; set; } = true;
    }
}