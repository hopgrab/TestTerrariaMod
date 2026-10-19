using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;
using Testing.Content.Projectiles.Shortsword;

namespace Testing.Content.Items.Weapons.Melee.PreHardmode.AgingBlade
{
    public class aging_blade : ModItem
    {
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
        }

        public override void SetDefaults()
        {
            Item.Size = new Vector2(64, 64);
            Item.scale = 1.0f;
            Item.useStyle = ItemUseStyleID.Rapier;
            Item.useTime = 12;
            Item.useAnimation = 12;
            Item.autoReuse = true;
            Item.useTurn = true;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.shootSpeed = 3.0f;
            Item.shoot = ModContent.ProjectileType<aging_blade_projectile>();

            Item.DamageType = DamageClass.Melee;
            Item.damage = 24;
            Item.knockBack = 6;
            Item.crit = 6;

            Item.value = Item.buyPrice(silver: 85);
            Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item1;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SilverBar, 20)
                .AddRecipeGroup(RecipeGroupID.IronBar, 30)
                .AddRecipeGroup(RecipeGroupID.Wood, 50)
                .AddTile(TileID.LivingLoom)
                .Register();
            CreateRecipe()
                .AddIngredient(ItemID.TungstenBar, 20)
                .AddRecipeGroup(RecipeGroupID.IronBar, 30)
                .AddRecipeGroup(RecipeGroupID.Wood, 50)
                .AddTile(TileID.LivingLoom)
                .Register();
        }
    }
    public class aging_blade_projectile : MyShortswordProjectile<aging_blade> { }
}
