using Terraria.ModLoader;

namespace RealisticTorches
{
    public class RealisticTorches : Mod
    {
        // Удобный доступ к конфигу из любого места
        public static RealisticTorchesConfig Config => ModContent.GetInstance<RealisticTorchesConfig>();
    }
}