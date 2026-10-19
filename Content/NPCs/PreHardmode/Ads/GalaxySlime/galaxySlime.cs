using Terraria;
using Terraria.ModLoader;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader.Utilities;
using Testing.Content.Items.Weapons.Melee.PreHardmode.flakeBlade;

namespace Testing.Content.NPCs.PreHardmode.Ads.GalaxySlime
{
    internal class galaxySlime : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.BlueSlime];
            NPCID.Sets.ShimmerTransformToNPC[NPC.type] =NPCID.ShimmerSlime;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Velocity = 1f
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.CloneDefaults(NPCID.BlueSlime); //mimic slime AI alt NPC.aiStyle = x
            NPC.damage = 40;
            NPC.defense = 10;
            NPC.lifeMax = 200;
            NPC.value = 10000; //gold drop 1=copper 100=silver 10000=gold 1000000=platinum
            NPC.knockBackResist = -0.15f;
            AIType = NPCID.BlueSlime;
            AnimationType= NPCID.BlueSlime;
            Banner = Item.NPCtoBanner(NPCID.BlueSlime); //placeholder need to create new banner
            BannerItem = Item.BannerToItem(Banner);
        }
        
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            var slimeDropRule = Main.ItemDropsDB.GetRulesForNPCID(NPCID.BlueSlime, false);
            foreach (var rule in slimeDropRule) {
                npcLoot.Add(rule);
            }
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<flakeBlade>(), 10, 1, 1)); //first number percentage 10 = 10%, next is min, max drop amt
        }
        
        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            return SpawnCondition.OverworldNightMonster.Chance - 0.65f;
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime,
                new FlavorTextBestiaryInfoElement("This is a slime that has been staring at the night sky for too long.")
            });
        }
    }
}
