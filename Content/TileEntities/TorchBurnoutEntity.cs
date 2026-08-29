using System;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using RealisticTorches.Content.Tiles;

namespace RealisticTorches.Content.TileEntities
{
    public class TorchBurnoutEntity : ModTileEntity
    {
        public float TotalLifetime;
        public float Elapsed;

        private int _lastUpdateFrame;

        public override bool IsTileValidForEntity(int x, int y)
        {
            Tile t = Main.tile[x, y];
            return t.HasTile && TileID.Sets.Torch[t.TileType];
        }

        public override void OnNetPlace() { }

        public override void Update()
        {
            if (++_lastUpdateFrame < 60) return;
            _lastUpdateFrame = 0;

            Elapsed += 1f;

            if (Elapsed >= TotalLifetime)
            {
                Extinguish();
            }
        }

        public void Extinguish()
        {
            int x = Position.X;
            int y = Position.Y;

            if (RealisticTorches.Config.LeaveAshes)
            {
                AshSpawner.SpawnAt(x, y);
            }

            // Уничтожаем факел БЕЗ дропа предмета (третий параметр = true)
            WorldGen.KillTile(x, y, false, false, true);

            // Удаляем entity
            TileEntity.ByPosition.Remove(Position);
            TileEntity.ByID.Remove(ID);
        }

        public float BurnProgress => Math.Clamp(Elapsed / TotalLifetime, 0f, 1f);

        public override void SaveData(TagCompound tag)
        {
            tag.Add("total", TotalLifetime);
            tag.Add("elapsed", Elapsed);
        }

        public override void LoadData(TagCompound tag)
        {
            TotalLifetime = tag.GetFloat("total");
            Elapsed = tag.GetFloat("elapsed");
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(TotalLifetime);
            writer.Write(Elapsed);
        }

        public override void NetReceive(BinaryReader reader)
        {
            TotalLifetime = reader.ReadSingle();
            Elapsed = reader.ReadSingle();
        }
    }
}