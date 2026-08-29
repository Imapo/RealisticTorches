using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using RealisticTorches.Content.Dusts;

namespace RealisticTorches.Content.Tiles
{
    public static class AshSpawner
    {
        public static void SpawnAt(int tileX, int tileY)
        {
            Vector2 origin = new Vector2(tileX * 16f + 8f, tileY * 16f + 8f);

            // Пепел — много лёгких частиц, разлетаются широко
            for (int i = 0; i < 12; i++)
            {
                Vector2 pos = origin + new Vector2(Main.rand.NextFloat(-16f, 16f), Main.rand.NextFloat(-6f, 6f));
                Dust d = Dust.NewDustDirect(pos, 0, 0, ModContent.DustType<AshDust>());
                d.velocity = new Vector2(Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(0.2f, 0.8f));
                d.scale = Main.rand.NextFloat(0.2f, 0.4f);
            }

            // Сажа — тёмные хлопья, среднее количество
            for (int i = 0; i < 8; i++)
            {
                Vector2 pos = origin + new Vector2(Main.rand.NextFloat(-14f, 14f), Main.rand.NextFloat(-4f, 8f));
                Dust d = Dust.NewDustDirect(pos, 0, 0, ModContent.DustType<SootDust>());
                d.velocity = new Vector2(Main.rand.NextFloat(-1.5f, 1.5f), Main.rand.NextFloat(0.4f, 1.2f));
                d.scale = Main.rand.NextFloat(0.2f, 0.4f);
            }

            // Угольки — яркие, много, разлетаются в стороны
            for (int i = 0; i < 8; i++)
            {
                Vector2 pos = origin + new Vector2(Main.rand.NextFloat(-10f, 10f), Main.rand.NextFloat(-2f, 10f));
                Dust d = Dust.NewDustDirect(pos, 0, 0, ModContent.DustType<EmberDust>());
                d.velocity = new Vector2(Main.rand.NextFloat(-2.5f, 2.5f), Main.rand.NextFloat(0.8f, 2f));
                d.scale = Main.rand.NextFloat(0.25f, 0.45f);
            }

            // Дополнительные мелкие угольки — для эффекта "россыпи"
            for (int i = 0; i < 5; i++)
            {
                Vector2 pos = origin + new Vector2(Main.rand.NextFloat(-20f, 20f), Main.rand.NextFloat(0f, 12f));
                Dust d = Dust.NewDustDirect(pos, 0, 0, ModContent.DustType<EmberDust>());
                d.velocity = new Vector2(Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(1.5f, 3f));
                d.scale = Main.rand.NextFloat(0.15f, 0.3f);
            }
        }
    }
}