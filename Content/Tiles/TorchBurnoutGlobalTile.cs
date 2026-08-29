using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using RealisticTorches.Content.TileEntities;

namespace RealisticTorches.Content.Tiles
{
    public class TorchBurnoutGlobalTile : GlobalTile
    {
        public override void NearbyEffects(int i, int j, int type, bool closer)
        {
            if (!TileID.Sets.Torch[type]) return;

            // Проверяем, есть ли уже entity для этого факела
            if (TileEntity.ByPosition.TryGetValue(new Point16(i, j), out var existing))
            {
                if (existing is TorchBurnoutEntity b)
                {
                    if (b.TotalLifetime <= 0f)
                    {
                        AssignLifetime(b);
                    }
                    else
                    {
                        // Спавним визуальные эффекты
                        SpawnBurningEffects(i, j, b.BurnProgress);
                    }
                }
                return;
            }

            // Создаём новый entity для только что поставленного факела
            var entityInstance = ModContent.GetInstance<TorchBurnoutEntity>();
            int entityId = entityInstance.Place(i, j);
            
            if (TileEntity.ByID.TryGetValue(entityId, out var te) && te is TorchBurnoutEntity burnout)
            {
                AssignLifetime(burnout);
            }
        }

        private void SpawnBurningEffects(int i, int j, float progress)
        {
            Vector2 torchPos = new Vector2(i * 16f + 8f, j * 16f + 4f);

            // После 60% — начинаем спавнить дым
            if (progress > 0.6f)
            {
                // Чем ближе к догоранию, тем чаще дым
                float smokeChance = (progress - 0.6f) / 0.4f; // 0..1
                
                if (Main.rand.NextFloat() < smokeChance * 0.3f)
                {
                    Dust smoke = Dust.NewDustDirect(torchPos, 0, 0, DustID.Smoke);
                    smoke.velocity = new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), Main.rand.NextFloat(-1.5f, -0.8f));
                    smoke.scale = Main.rand.NextFloat(0.8f, 1.2f);
                    smoke.alpha = Main.rand.Next(100, 180);
                    smoke.noGravity = true;
                    smoke.color = Color.Gray;
                }
            }

            // После 75% — добавляем искры
            if (progress > 0.75f)
            {
                float sparkChance = (progress - 0.75f) / 0.25f; // 0..1
                
                if (Main.rand.NextFloat() < sparkChance * 0.2f)
                {
                    Dust spark = Dust.NewDustDirect(torchPos, 0, 0, DustID.SparksMech);
                    spark.velocity = new Vector2(Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-3f, -1f));
                    spark.scale = Main.rand.NextFloat(0.5f, 1f);
                    spark.noGravity = true;
                    spark.fadeIn = 0;
                }
            }

            // После 85% — очень яркие искры и больше дыма
            if (progress > 0.85f)
            {
                if (Main.rand.NextFloat() < 0.15f)
                {
                    Dust brightSpark = Dust.NewDustDirect(torchPos, 0, 0, DustID.Torch);
                    brightSpark.velocity = new Vector2(Main.rand.NextFloat(-1.5f, 1.5f), Main.rand.NextFloat(-2.5f, -0.5f));
                    brightSpark.scale = Main.rand.NextFloat(0.8f, 1.3f);
                    brightSpark.noGravity = true;
                    brightSpark.fadeIn = 0;
                }

                if (Main.rand.NextFloat() < 0.25f)
                {
                    Dust heavySmoke = Dust.NewDustDirect(torchPos, 0, 0, DustID.Smoke);
                    heavySmoke.velocity = new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), Main.rand.NextFloat(-2f, -1f));
                    heavySmoke.scale = Main.rand.NextFloat(1f, 1.5f);
                    heavySmoke.alpha = Main.rand.Next(150, 220);
                    heavySmoke.noGravity = true;
                    heavySmoke.color = Color.DarkGray;
                }
            }
        }

        private static void AssignLifetime(TorchBurnoutEntity b)
        {
            float baseTime = RealisticTorches.Config.BurnTimeSeconds;
            float variance = RealisticTorches.Config.BurnTimeVariance;
            float multiplier = 1f + (Main.rand.NextFloat() * 2f - 1f) * variance;
            b.TotalLifetime = baseTime * multiplier;
            b.Elapsed = 0f;
        }

        public override void ModifyLight(int i, int j, int type, ref float r, ref float g, ref float b)
        {
            if (!TileID.Sets.Torch[type]) return;
            if (!TileEntity.ByPosition.TryGetValue(new Point16(i, j), out var te) || te is not TorchBurnoutEntity burnout)
                return;

            float progress = burnout.BurnProgress;

            float intensity = 1f;
            if (progress > 0.85f)
            {
                intensity = 0.25f + Main.rand.NextFloat() * 0.4f;
            }
            else if (progress > 0.6f)
            {
                float fade = (progress - 0.6f) / 0.25f;
                intensity = 1f - fade * 0.55f;
            }

            r *= intensity;
            g *= intensity;
            b *= intensity;
        }

        public override void PostDraw(int i, int j, int type, SpriteBatch spriteBatch)
        {
            if (!TileID.Sets.Torch[type]) return;
            if (!TileEntity.ByPosition.TryGetValue(new Point16(i, j), out var te) || te is not TorchBurnoutEntity burnout)
                return;

            float progress = burnout.BurnProgress;
            if (progress <= 0.6f) return;

            float darkness = (progress - 0.6f) / 0.4f;
            Color overlay = new Color(0, 0, 0, (int)(darkness * 140));

            Vector2 worldPos = new Vector2(i * 16f, j * 16f) - Main.screenPosition;
            Texture2D px = Terraria.GameContent.TextureAssets.MagicPixel.Value;
            spriteBatch.Draw(px, new Rectangle((int)worldPos.X, (int)worldPos.Y, 16, 16), overlay);
        }
    }
}