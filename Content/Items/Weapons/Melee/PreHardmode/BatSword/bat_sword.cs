using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent.Creative;
using Testing.Content.Buffs.Negative.Bleed;

namespace Testing.Content.Items.Weapons.Melee.PreHardmode.BatSword
{
    public class bat_sword : ModItem
    {
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
        }
        public override void SetDefaults()
        {
            Item.Size = new Vector2(64, 64);
            Item.scale = 1.0f;
            Item.useStyle=ItemUseStyleID.Swing;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.autoReuse = true;
            Item.useTurn = true;

            Item.DamageType = DamageClass.Melee;
            Item.damage = 35;
            Item.knockBack = 6;
            Item.crit = 6;

            Item.value = Item.buyPrice(silver:90);
            Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item1;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SilverBroadsword, 1)
                .AddIngredient(ItemID.BloodMoonStarter, 2)
                .AddIngredient(ItemID.BatBat, 1)
                .AddTile(TileID.DemonAltar)
                .Register();
            CreateRecipe()
                .AddIngredient(ItemID.TungstenBroadsword, 1)
                .AddIngredient(ItemID.BloodMoonStarter, 2)
                .AddIngredient(ItemID.BatBat, 1)
                .AddTile(TileID.DemonAltar)
                .Register();
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            int bleedDuration = hit.Crit ? 300 : 180;
            target.AddBuff(ModContent.BuffType<BleedingDebuff>(), bleedDuration);
            if (player.whoAmI == Main.myPlayer)
            {
                int batCount = hit.Crit ? 3 : 1;
                int batDamage = Math.Max(1, (int)(damageDone * 0.5f));

                for (int i = 0; i < batCount; i++)
                {
                    Vector2 spawnPosition = player.Center + new Vector2(Main.rand.NextFloat(-30, 30f), Main.rand.NextFloat(-40, 10f));
                    Vector2 velocity = new Vector2(Main.rand.NextFloat(-5f, 5f), Main.rand.NextFloat(-7f, -3f));
                    Projectile.NewProjectile(player.GetSource_OnHit(target), spawnPosition, velocity, ProjectileID.Bat, batDamage, 2f, player.whoAmI);
                }
            }
            int healAmount = (int)Math.Floor(damageDone * 0.15f);
            if (healAmount > 0) { 
                player.Heal(healAmount);
            }
        }

    }
}