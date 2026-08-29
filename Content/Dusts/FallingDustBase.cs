using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace RealisticTorches.Content.Dusts
{
    public abstract class FallingDustBase : ModDust
    {
        protected abstract int SettledLifetimeFrames { get; }
        protected abstract Color SettledColor { get; }
        protected abstract float Gravity { get; }

        public override void OnSpawn(Dust dust)
        {
            dust.noGravity = false;
            dust.noLight = true;
            dust.fadeIn = 0;
            // Уменьшаем видимую область текстуры
            dust.frame = new Rectangle(0, 0, 4, 4);
            dust.customData = 0;
        }

        public override bool Update(Dust dust)
        {
            dust.position += dust.velocity;
            dust.velocity.Y += Gravity;
            dust.velocity.X *= 0.96f;
            dust.rotation += dust.velocity.X * 0.1f;

            int tileX = (int)(dust.position.X / 16f);
            int tileY = (int)((dust.position.Y + 2f) / 16f);

            bool hitGround = false;
            if (tileY < Main.maxTilesY - 1 && tileX >= 0 && tileX < Main.maxTilesX)
            {
                Tile t = Main.tile[tileX, tileY];
                if (t != null && t.HasTile && Main.tileSolid[t.TileType])
                    hitGround = true;
            }
            if (dust.position.Y >= (Main.maxTilesY - 2) * 16f)
                hitGround = true;

            if (hitGround)
            {
                dust.velocity = Vector2.Zero;
                dust.noGravity = true;

                // Небольшой финальный разброс при приземлении
                if (dust.customData is int n && n == 0)
                {
                    dust.position.X += Main.rand.NextFloat(-3f, 3f);
                    dust.customData = 1;
                }
            }

            if (dust.customData is int frames && frames > 0)
            {
                frames++;
                dust.customData = frames;

                if (frames >= SettledLifetimeFrames)
                {
                    dust.active = false;
                    return false;
                }

                float lifeRatio = (float)frames / SettledLifetimeFrames;
                dust.color = Color.Lerp(SettledColor, Color.Transparent, lifeRatio);
                dust.scale *= 0.999f;
            }
            else
            {
                dust.color = SettledColor;
            }

            return false;
        }
    }
}