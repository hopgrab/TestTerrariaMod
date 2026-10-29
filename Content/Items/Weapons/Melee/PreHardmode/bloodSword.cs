using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Testing.Content.Buffs.Negative.Bleed;
using Testing.Content.Items.Placeable.PreHardmode;
using Microsoft.Xna.Framework;

namespace Testing.Content.Items.Weapons.Melee.PreHardmode
{
    public   class bloodSword : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 27;
            Item.knockBack = 6;
            Item.DamageType = DamageClass.Melee;
            Item.Size = new Vector2(64, 64);
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.rare = ItemRarityID.Purple;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.value = Item.buyPrice(gold: 1);
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<bloodBar>(30)
                .AddTile(TileID.Anvils)
                .Register();
        }
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            int bleedDuration = hit.Crit ? 300 : 180;
            target.AddBuff(ModContent.BuffType<BleedingDebuff>(), bleedDuration);
        }
    }
}
