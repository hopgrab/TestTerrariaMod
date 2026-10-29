using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.ModLoader;
using Testing.Content.Buffs.Negative.Bleed;
using Testing.Content.Items.Placeable.PreHardmode;

namespace Testing.Content.Items.Tools.PreHardmode
{
    public class bloodPick : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 20;
            Item.DamageType = DamageClass.Melee;
            Item.Size = new Vector2(64, 64);
            Item.knockBack = 3;
            Item.useTime = 10;
            Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.buyPrice(gold: 1);
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.pick = 70;
            Item.attackSpeedOnlyAffectsWeaponAnimation = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<bloodBar>(25)
                .AddTile(TileID.Anvils)
                .Register();
        }
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<BleedingDebuff>(), 60);
        }
    }
}
