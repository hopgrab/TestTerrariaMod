using Terraria;
using Terraria.ModLoader;

namespace Testing.Content.Buffs.Negative.Bleed
{
    public class BleedingDebuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
        }
    }
}
