using System.Collections.Generic;
using FatGoatsTCG.Common.Systems;
using FatGoatsTCG.Content.Items.Packs;
using FatGoatsTCG.Content.Items.Placeable;
using FatGoatsTCG.Content.Items.Tools;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FatGoatsTCG.Content.NPCs
{
    [AutoloadHead]
    public class CardMerchantNPC : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 25;
            NPCID.Sets.ExtraFramesCount[Type] = 9;
            NPCID.Sets.AttackFrameCount[Type] = 4;
            NPCID.Sets.DangerDetectRange[Type] = 500;
            NPCID.Sets.PrettySafe[Type] = 300;
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 24;
            NPC.height = 44;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 12;
            NPC.defense = 18;
            NPC.lifeMax = 300;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0.5f;
            AnimationType = NPCID.Merchant;
        }

        public override bool CanTownNPCSpawn(int numTownNPCs) => numTownNPCs >= 2;

        public override List<string> SetNPCNameList() => new()
        {
            "Velvet", "Gildor", "Aurelius", "Foilman", "Slabby", "Goatsworth"
        };

        public override string GetChat()
        {
            return Main.rand.Next(4) switch
            {
                0 => "Care for a fresh Booster Pack? Only the rarest FatGoats foil pulls in my satchel!",
                1 => "Got spare cards? Trade them for Goat Shards in my Shard Exchange!",
                2 => "Ever stepped inside an Eclipse Coliseum? Build one and test your Duel Rules 2.0 skills!",
                _ => "PSA 10 or bust, my friend. Try a Golden Master Slab if you're feeling royal!"
            };
        }

        public override void SetChatButtons(ref string button, ref string button2)
        {
            button = "Coin Shop";
            button2 = "Shard Exchange";
        }

        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
            if (firstButton)
            {
                shopName = "FatGoatsShop";
            }
            else
            {
                Main.npcChatText = "";
                FatGoatsUISystem.Instance?.ToggleMerchant();
            }
        }

        public override void AddShops()
        {
            new NPCShop(Type, "FatGoatsShop")
                .Add<BoosterPackItem>()
                .Add<ChaosPackItem>()
                .Add<CardSlabItem>()
                .Add<CardSleeveItem>()
                .Add<CardRestorerItem>()
                .Add<ScratchTicketItem>()
                .Add<PartyPopperItem>()
                .Add<DuelArenaItem>()
                .Add<CardDisplayStandItem>()
                .Add<GachaMachineItem>()
                .Add<VendingStandItem>()
                .Add<PrizeWheelItem>()
                .Add<ClawMachineItem>()
                .Register();
        }
    }
}
