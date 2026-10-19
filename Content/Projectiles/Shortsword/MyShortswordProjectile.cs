using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Testing.Content.Projectiles.Shortsword
{
    public  class MyShortswordProjectile<TItem> : ModProjectile where TItem : ModItem
    {
        public override string Texture => ModContent.GetInstance<TItem>().Texture;
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.aiStyle = ProjAIStyleID.ShortSword;
            Projectile.friendly = true;
            Projectile.penetrate = -1; //do not destroy on hit
            Projectile.tileCollide = false; //do not destroy on hit world
            Projectile.scale = 1f;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.ownerHitCheck = true; //do not hit over wall
            Projectile.extraUpdates = 1;
            Projectile.timeLeft = 360;
            Projectile.hide = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public override void AI()
        {
            base.AI();
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2 - MathHelper.PiOver4 * Projectile.spriteDirection;
            //                       Rotation on Velocity                                                        1 (left) or -1 (right)
            int halfProjWidth = Projectile.width / 2;
            int halfProjHeight = Projectile.height / 2;
            DrawOriginOffsetX = 0;
            DrawOffsetX = -((64 / 2) - halfProjWidth);
            DrawOriginOffsetY = -((64 / 2) - halfProjHeight);
        }
    }
}
