using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Testing.Content.Buffs.Negative.Bleed;
using Testing.Content.Items.Placeable.PreHardmode;


namespace Testing.Content.Items.Tools.PreHardmode
{
    public class bloodAxe : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 28;
            Item.knockBack = 6;
            Item.Size = new Vector2(57, 42);
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 10;
            Item.useAnimation = 10;
            Item.autoReuse = true;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.UseSound = SoundID.Item1;
            Item.axe = 35;
            Item.hammer = 150;
            Item.attackSpeedOnlyAffectsWeaponAnimation = true;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.buyPrice(gold: 1);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<bloodBar>(15)
                .AddTile(TileID.Anvils)
                .Register();
        }
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<BleedingDebuff>(), 60);
        }
    }
}
