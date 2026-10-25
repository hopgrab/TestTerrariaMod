using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Testing.Content.Projectiles.Arrows;

namespace Testing.Content.Items.Weapons.Ranged.HardMode
{
    public class fireIceBow : ModItem
    {
        private int nextProjectile = 0;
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
            Item.shoot = ModContent.ProjectileType<fireIceProjectile>();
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
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (type == ProjectileID.WoodenArrowFriendly) {
                Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<fireIceProjectile>(), damage, knockback, player.whoAmI, nextProjectile);
                nextProjectile = (nextProjectile + 1) % 3;
                return false;
            }
            return true;
        }
    }
}
