using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Testing.Content.Items.Tools.PreHardmode
{
    internal class obsidianAxe : ModItem
    {
        public override void SetDefaults() {
            Item.damage = 25;
            Item.DamageType = DamageClass.Melee;
            Item.Size = new Vector2(62, 51);
            Item.useTime = 15;
            Item.useAnimation = 15;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6;
            Item.value = Item.buyPrice(silver: 55);
            Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.axe = 35;
            Item.hammer = 150;
            Item.attackSpeedOnlyAffectsWeaponAnimation = true;
        }
        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            //add dusts
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Obsidian, 30)
                .AddIngredient(ItemID.SilverBar, 10)
                .AddTile(TileID.Anvils)
                .Register();
            CreateRecipe()
                .AddIngredient(ItemID.Obsidian, 30)
                .AddIngredient(ItemID.TungstenBar, 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
