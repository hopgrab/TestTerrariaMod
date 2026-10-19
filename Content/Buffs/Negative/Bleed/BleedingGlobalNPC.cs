using System;
using Terraria;
using Terraria.ModLoader;

namespace Testing.Content.Buffs.Negative.Bleed
{
    public class BleedingGlobalNPC : GlobalNPC
    {
        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (npc.HasBuff(ModContent.BuffType<BleedingDebuff>()))
            {
                if (npc.lifeRegen > 0)
                {
                    npc.lifeRegen = 0;
                }

                npc.lifeRegen -= 20;
                if (damage < 2)
                {
                    damage = 2;
                }
            }
        }
    }
}
