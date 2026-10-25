using Microsoft.Xna.Framework;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Testing.Content.Projectiles.Arrows
{
    public class fireIceProjectile : ModProjectile
    {
        private int variant; // 0 = fire, 1 = ice, 2 = both

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 4;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = true;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
        }

        public override void OnSpawn(IEntitySource source)
        {
            variant = (int)Projectile.ai[0];
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((byte)variant);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            variant = reader.ReadByte();
        }

        public override void AI()
        {
            if (variant == 0)
            {
                Lighting.AddLight(Projectile.Center, 1f, 0.1f, 0.1f);
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch);
            }
            else if (variant == 1)
            {
                Lighting.AddLight(Projectile.Center, 0.1f, 0.3f, 1f);
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.IceTorch);
            }
            else
            {
                Lighting.AddLight(Projectile.Center, 0.7f, 0.1f, 0.1f);
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (variant == 0 || variant == 2)
                target.AddBuff(BuffID.OnFire, 300);
            if (variant == 1 || variant == 2)
                target.AddBuff(BuffID.Frostburn, 300);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return variant switch
            {
                0 => new Color(255, 60, 60),
                1 => new Color(60, 120, 255),
                2 => new Color(180, 60, 255),
                _ => lightColor
            };
        }
    }
}
