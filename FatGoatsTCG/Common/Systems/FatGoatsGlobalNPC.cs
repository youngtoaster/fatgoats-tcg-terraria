using FatGoatsTCG.Common.Players;
using FatGoatsTCG.Content.Items.Packs;
using FatGoatsTCG.Content.Items.Tools;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace FatGoatsTCG.Common.Systems
{
    /// <summary>
    /// Drops Booster Packs, Grading Slabs, and Goat Shards from Terraria bosses & hostile monsters!
    /// Matches Minecraft Forge's QuestEvents.onEntityDeath drop rates.
    /// </summary>
    public class FatGoatsGlobalNPC : GlobalNPC
    {
        public override void OnKill(NPC npc)
        {
            if (npc.friendly || npc.lifeMax <= 5 || npc.SpawnedFromStatue) return;

            int nearest = Player.FindClosest(npc.position, npc.width, npc.height);
            Player player = nearest >= 0 && nearest < Main.maxPlayers ? Main.player[nearest] : null;
            if (player == null || !player.active) return;

            FatGoatsPlayer fg = player.GetModPlayer<FatGoatsPlayer>();

            if (npc.boss)
            {
                Item.NewItem(npc.GetSource_Loot(), npc.getRect(), ModContent.ItemType<BoosterPackItem>(), 1);
                Item.NewItem(npc.GetSource_Loot(), npc.getRect(), ModContent.ItemType<CardSlabItem>(), 1);
                if (Main.rand.NextBool(4))
                    Item.NewItem(npc.GetSource_Loot(), npc.getRect(), ModContent.ItemType<GodPackItem>(), 1);

                fg.AddShards(100);
                Main.NewText("✦ Boss Bounty! Dropped Booster Pack, Grading Slab & +100◆ Goat Shards!", new Color(245, 208, 122));
            }
            else
            {
                double roll = Main.rand.NextDouble();
                if (roll < 0.025)
                {
                    Item.NewItem(npc.GetSource_Loot(), npc.getRect(), ModContent.ItemType<BoosterPackItem>(), 1);
                }
                else if (roll < 0.14)
                {
                    fg.AddShards(5);
                }

                // Mikey stealth assassination quest
                if (player.controlDown && !fg.IsUnlocked("mikey"))
                {
                    fg.UnlockCard("mikey");
                }
            }
        }
    }
}
