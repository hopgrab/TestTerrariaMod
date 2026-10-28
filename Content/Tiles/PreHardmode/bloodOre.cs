using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Threading;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace Testing.Content.Tiles.PreHardmode
{
    public class bloodOre : ModTile
    {
        public override void SetStaticDefaults()
        {
            TileID.Sets.Ore[Type] = true;
            TileID.Sets.FriendlyFairyCanLureTo[Type] = true;
            Main.tileSpelunker[Type] = true;
            Main.tileOreFinderPriority[Type] = 310;
            Main.tileShine2[Type] = true;
            Main.tileShine[Type] = 975;
            Main.tileMergeDirt[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(165, 0, 0), name);
            DustType = DustID.CrimsonTorch;
            VanillaFallbackOnModDeletion = TileID.Crimtane;
            HitSound = SoundID.Tink;
            MineResist = 2f;
            MinPick = 55;
        }

       
        public class bloodOreSystem : ModSystem
        {
            public static LocalizedText bloodOrePassMessage { get; private set; }
            public static LocalizedText blessedWithBloodOreMessage { get; private set; }

            public override void SetStaticDefaults()
            {
                bloodOrePassMessage = Mod.GetLocalization($"WorldGen.{nameof(bloodOrePassMessage)}");
                blessedWithBloodOreMessage = Mod.GetLocalization($"WorldGen.{nameof(blessedWithBloodOreMessage)}");
            }

            //call this func on first kill on BatBoss
            public void blessWorldWithBloodOre()
            {
                if (Main.netMode == NetmodeID.MultiplayerClient)
                {
                    return; // This should not happen, but just in case.
                }

                ThreadPool.QueueUserWorkItem(_ =>
                {
                    // Broadcast a message to notify the user.
                    if (Main.netMode == NetmodeID.SinglePlayer)
                    {
                        Main.NewText(blessedWithBloodOreMessage.Value, 50, 255, 130);
                    }
                    else if (Main.netMode == NetmodeID.Server)
                    {
                        ChatHelper.BroadcastChatMessage(blessedWithBloodOreMessage.ToNetworkText(), new Color(50, 255, 130));
                    }

                    // 100 is how much ore is spawned 
                    int splotches = (int)(100 * (Main.maxTilesX / 4200f));
                    int highestY = (int)Utils.Lerp(Main.rockLayer, Main.UnderworldLayer, 0.5);
                    for (int iteration = 0; iteration < splotches; iteration++)
                    {
                        // Cavern Layer
                        int i = WorldGen.genRand.Next(100, Main.maxTilesX - 100);
                        int j = WorldGen.genRand.Next(highestY, Main.UnderworldLayer);

                        WorldGen.OreRunner(i, j, WorldGen.genRand.Next(5, 9), WorldGen.genRand.Next(5, 9), (ushort)ModContent.TileType<bloodOre>());
                    }
                });
            }

            public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
            {
                int ShiniesIndex = tasks.FindIndex(genpass => genpass.Name.Equals("Shinies"));

                if (ShiniesIndex != -1)
                {
                    tasks.Insert(ShiniesIndex + 1, new bloodOrePass("Example Mod Ores", 237.4298f));
                }
            }
        }

        public class bloodOrePass : GenPass
        {
            public bloodOrePass(string name, float loadWeight) : base(name, loadWeight)
            {
            }

            protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
            {
                progress.Message = bloodOreSystem.bloodOrePassMessage.Value;

                for (int k = 0; k < (int)(Main.maxTilesX * Main.maxTilesY * 6E-05); k++)
                {
                    int x = WorldGen.genRand.Next(0, Main.maxTilesX);

                    int y = WorldGen.genRand.Next((int)GenVars.worldSurfaceLow, Main.maxTilesY);

                    WorldGen.TileRunner(x, y, WorldGen.genRand.Next(3, 6), WorldGen.genRand.Next(2, 6), ModContent.TileType<bloodOre>());

                }
            }
        }
    }
}
