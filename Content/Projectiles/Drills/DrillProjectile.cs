using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Testing.Content.Projectiles.Drills
{
    public class DrillProjectile<TItem> : ModProjectile where TItem : ModItem
    {
        public override string Texture => ModContent.GetInstance<TItem>().Texture;
        public override string Name => typeof(TItem).Name + "Projectile";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.HeldProjDoesNotUsePlayerGfxOffY[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.Size = new Vector2(22,22);
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.DamageType=DamageClass.Melee;
            Projectile.ownerHitCheck = true;
            Projectile.aiStyle = 20;
            Projectile.hide=true;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 origin = texture.Size() / 2f;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            SpriteEffects effects = Main.player[Projectile.owner].direction == -1
                ? SpriteEffects.FlipVertically
                : SpriteEffects.None;
            Main.EntitySpriteDraw(
                texture,
                drawPos,
                null,
                lightColor,
                Projectile.rotation - MathHelper.PiOver2, // right sprite -> upward sprite
                origin,
                Projectile.scale,
                effects,
                0);
            return false;
        }
    }
}
