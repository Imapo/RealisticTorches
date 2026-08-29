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
                        SpawnBurningEffects(i, j, b.BurnProgress);
                    }
                }
                return;
            }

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

            if (progress > 0.6f)
            {
                float smokeChance = (progress - 0.6f) / 0.4f;
                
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

            if (progress > 0.75f)
            {
                float sparkChance = (progress - 0.75f) / 0.25f;
                
                if (Main.rand.NextFloat() < sparkChance * 0.2f)
                {
                    Dust spark = Dust.NewDustDirect(torchPos, 0, 0, DustID.SparksMech);
                    spark.velocity = new Vector2(Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-3f, -1f));
                    spark.scale = Main.rand.NextFloat(0.5f, 1f);
                    spark.noGravity = true;
                    spark.fadeIn = 0;
                }
            }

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

        // УБРАЛИ PostDraw — квадрат больше не рисуется
    }
}