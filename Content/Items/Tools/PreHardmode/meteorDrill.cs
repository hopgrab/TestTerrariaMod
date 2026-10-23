using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Testing.Content.Projectiles.Drills;

namespace Testing.Content.Items.Tools.PreHardmode
{
    internal class meteorDrill : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.IsDrill[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.damage = 12;
            Item.DamageType = DamageClass.MeleeNoSpeed;
            Item.Size = new Vector2(21, 20);
            Item.useTime = 4;
            Item.useAnimation = 15;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.autoReuse = true;
            Item.knockBack = 0.5f;
            Item.value = Item.buyPrice(silver: 55);
            Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item23;
            Item.shoot = ModContent.ProjectileType<DrillProjectile<meteorDrill>>();
            Item.shootSpeed = 32f;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;
            Item.tileBoost = -1;
            Item.pick = 70;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.MeteoriteBar, 30)
                .AddIngredient(ItemID.Obsidian, 10)
                .AddIngredient(ItemID.Torch, 20)
                .AddTile(TileID.DemonAltar)
                .Register();
        }
        public override void Load()
        {
            Mod.AddContent(new DrillProjectile<meteorDrill>());
        }
    }
}
