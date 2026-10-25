using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Testing.Content.Items.Weapons.Ranged.HardMode
{
    public class fireIceBow : ModItem
    {
        public override void SetDefaults()
        {
            Item.Size = new Vector2(24, 62);
            Item.rare = ItemRarityID.Pink;
            Item.useTime = 14;
            Item.useAnimation = 14;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item5;
            Item.value = Item.buyPrice(gold: 35);

            Item.DamageType = DamageClass.Ranged;
            Item.damage = 50;
            Item.knockBack = 5f;
            Item.noMelee = true;

            Item.shootSpeed = 10f;
            Item.shoot = AmmoID.Arrow;
            Item.useAmmo = AmmoID.Arrow;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.IceBow, 1)
                .AddIngredient(ItemID.HellwingBow, 1)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
