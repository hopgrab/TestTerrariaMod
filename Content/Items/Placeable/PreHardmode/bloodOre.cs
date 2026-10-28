using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Testing.Content.Items.Placeable.PreHardmode
{
    public class bloodOre : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
            ItemID.Sets.SortingPriorityMaterials[Type] = 310;
            ItemID.Sets.OreDropsFromSlime[Type] = (5, 18);
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.PreHardmode.bloodOre>());

        }
    }
}
