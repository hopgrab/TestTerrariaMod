using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Terraria.ObjectData;
using Terraria.Localization;

namespace Testing.Content.Tiles.PreHardmode
{
    public class bloodBar : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileShine[Type] = 1100;
            Main.tileSolidTop[Type] = true;
            Main.tileFrameImportant[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.LavaDeath = true;
            TileObjectData.addTile(Type);

            VanillaFallbackOnModDeletion = TileID.MetalBars;
            AddMapEntry(new Color(165, 0, 0), Language.GetText("MapObject.MetalBar"));
        }
        public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
        { 
            if (!WorldGen.SolidTileAllowBottomSlope(i, j + 1))
            {
                WorldGen.KillTile(i, j);
            }
            return true;
        }
    }
}
