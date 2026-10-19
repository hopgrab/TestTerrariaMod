using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;
using Testing.Content.Projectiles.Shortsword;

namespace Testing.Content.Items.Weapons.Melee.PreHardmode.flakeBlade
{
    public class flakeBlade : ModItem
    {
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
        }

        public override void SetDefaults() {
            Item.Size = new Vector2(64, 64);
            Item.scale = 1.5f;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 15;
            Item.useAnimation = 15;
            Item.autoReuse = true;
            Item.useTurn = true;

            Item.DamageType = DamageClass.Melee;
            Item.damage = 37;
            Item.knockBack = 10;
            Item.crit = 6;

            Item.value = Item.buyPrice(gold: 1, silver: 15);
            Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item1;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            int debuffDuration = hit.Crit ? 300 : 180;
            target.AddBuff(BuffID.Frostburn, debuffDuration);
            target.AddBuff(BuffID.Frostburn2, debuffDuration);
        }
    }
}
