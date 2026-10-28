using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent;

namespace Testing.Content.Items.Placeable.PreHardmode
{
    public class bloodBar : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
            ItemID.Sets.SortingPriorityMaterials[Type] = 61;
            ItemTrader.ChlorophyteExtractinator.AddOption_OneWay(Type, 20, ItemID.ChlorophyteOre, 1);
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.PreHardmode.bloodBar>());
            Item.width = 20;
            Item.height = 20;
            Item.value = Item.buyPrice(silver: 7, copper: 50);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<bloodOre>(4)
                .AddTile(TileID.Furnaces)
                .Register();
        }
    }
}
