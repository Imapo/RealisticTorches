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
        protected abstract float Bounciness { get; }

        public override void OnSpawn(Dust dust)
        {
            dust.noGravity = false;
            dust.noLight = true;
            dust.fadeIn = 0;
            dust.frame = new Rectangle(0, 0, 4, 4);
            dust.scale = Main.rand.NextFloat(0.2f, 0.6f);
            dust.customData = new float[] { 0f, 0f };
        }

        public override bool Update(Dust dust)
        {
            // Применяем гравитацию
            dust.velocity.Y += Gravity;
            
            // Воздушное сопротивление
            dust.velocity.X *= 0.98f;
            dust.velocity.Y *= 0.99f;

            // Ограничиваем скорость
            if (dust.velocity.Y > 3f) dust.velocity.Y = 3f;
            if (dust.velocity.Y < -3f) dust.velocity.Y = -3f;
            if (dust.velocity.X > 2f) dust.velocity.X = 2f;
            if (dust.velocity.X < -2f) dust.velocity.X = -2f;

            // Получаем данные
            float[] data = dust.customData as float[];
            if (data == null)
            {
                data = new float[] { 0f, 0f };
                dust.customData = data;
            }

            int bounceCount = (int)data[0];
            bool settled = data[1] > 0.5f;

            if (!settled)
            {
                // Проверяем, где будет частица после движения
                Vector2 nextPos = dust.position + dust.velocity;
                int tileX = (int)((nextPos.X + 2f) / 16f);
                int tileY = (int)((nextPos.Y + 4f) / 16f);

                bool hitGround = false;
                if (tileY < Main.maxTilesY - 1 && tileX >= 0 && tileX < Main.maxTilesX)
                {
                    Tile t = Main.tile[tileX, tileY];
                    if (t != null && t.HasTile && Main.tileSolid[t.TileType])
                    {
                        hitGround = true;
                        // Вычисляем точную позицию поверхности
                        float groundY = tileY * 16f + 4f;
                        
                        // Проверяем, насколько мы выше/ниже поверхности
                        if (nextPos.Y + 4f > groundY)
                        {
                            // Частица ударилась о поверхность
                            if (bounceCount < 3 && System.Math.Abs(dust.velocity.Y) > 0.3f)
                            {
                                // Отскок
                                dust.position.Y = groundY - 4f;
                                dust.velocity.Y = -dust.velocity.Y * Bounciness;
                                dust.velocity.X *= 0.7f;
                                dust.velocity.X += Main.rand.NextFloat(-0.2f, 0.2f);
                                data[0] = bounceCount + 1;
                            }
                            else
                            {
                                // Оседаем на поверхности
                                dust.position.Y = groundY - 4f;
                                dust.velocity = Vector2.Zero;
                                dust.noGravity = true;
                                data[1] = 1f;
                                dust.position.X += Main.rand.NextFloat(-2f, 2f);
                            }
                        }
                    }
                }

                // Обновляем позицию
                dust.position += dust.velocity;
                dust.rotation += dust.velocity.X * 0.1f;
            }

            // Обновляем счётчик лежания
            if (settled)
            {
                data[0]++;
                int frames = (int)data[0];

                if (frames >= SettledLifetimeFrames)
                {
                    dust.active = false;
                    return false;
                }

                float lifeRatio = (float)frames / SettledLifetimeFrames;
                dust.color = Color.Lerp(SettledColor, Color.Transparent, lifeRatio);
                dust.scale *= 0.9998f;
            }
            else
            {
                dust.color = SettledColor;
            }

            return false;
        }
    }
}