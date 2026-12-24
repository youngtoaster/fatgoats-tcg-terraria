using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FatGoatsTCG.Common.Data
{
    /// <summary>
    /// Terraria-adapted passive Relic Staff buffs for all 48 FatGoats cards.
    /// Applied only while holding an Elemental Relic Staff with a socketed card!
    /// </summary>
    public static class CardRelicEffects
    {
        public static void Apply(Player player, CardDefinition def)
        {
            if (player == null || def == null) return;
            bool inWater = player.wet;
            bool moving = player.velocity.LengthSquared() > 4f;
            bool sneak = player.controlDown;

            switch (def.Id)
            {
                case "donovan":
                    if (inWater)
                    {
                        player.AddBuff(BuffID.Gills, 60);
                        player.AddBuff(BuffID.Flipper, 60);
                        player.AddBuff(BuffID.Regeneration, 60);
                    }
                    break;
                case "yungdueler":
                    player.AddBuff(BuffID.Lucky, 60);
                    player.AddBuff(BuffID.ManaRegeneration, 60);
                    break;
                case "yungdueler_new_kid":
                    player.AddBuff(BuffID.Ironskin, 60);
                    player.AddBuff(BuffID.Endurance, 60);
                    break;
                case "aaron":
                    player.AddBuff(BuffID.Ironskin, 60);
                    player.noFallDmg = true;
                    break;
                case "toaster":
                    player.AddBuff(BuffID.ObsidianSkin, 60);
                    player.AddBuff(BuffID.Regeneration, 60);
                    break;
                case "toaster_ranger":
                    player.AddBuff(BuffID.Wrath, 60);
                    player.AddBuff(BuffID.ObsidianSkin, 60);
                    player.AddBuff(BuffID.Featherfall, 60);
                    break;
                case "cyrus":
                    if (inWater)
                    {
                        player.AddBuff(BuffID.Flipper, 60);
                        player.AddBuff(BuffID.NightOwl, 120);
                    }
                    break;
                case "mikey":
                    if (sneak)
                    {
                        player.AddBuff(BuffID.NightOwl, 120);
                        player.AddBuff(BuffID.Swiftness, 60);
                        player.GetCritChance(DamageClass.Generic) += 12f;
                    }
                    break;
                case "mikey_bear":
                    player.AddBuff(BuffID.WellFed2, 60);
                    player.AddBuff(BuffID.Regeneration, 60);
                    if (sneak) player.AddBuff(BuffID.Endurance, 60);
                    break;
                case "stealth":
                    player.AddBuff(BuffID.Swiftness, 60);
                    player.AddBuff(BuffID.Mining, 60);
                    if (moving) SpawnTrail(player, DustID.Electric, Color.Cyan);
                    break;
                case "black_mr_beast":
                    player.AddBuff(BuffID.Lucky, 60);
                    player.AddBuff(BuffID.Spelunker, 60);
                    break;
                case "rupert":
                    player.AddBuff(BuffID.Mining, 60);
                    player.AddBuff(BuffID.Swiftness, 60);
                    player.jumpSpeedBoost += 1.5f;
                    break;
                case "camila":
                    player.AddBuff(BuffID.Featherfall, 60);
                    player.AddBuff(BuffID.Swiftness, 60);
                    player.jumpSpeedBoost += 2f;
                    if (moving) SpawnTrail(player, DustID.PinkFairy, Color.Magenta);
                    break;
                case "dylan":
                    player.AddBuff(BuffID.Endurance, 60);
                    player.AddBuff(BuffID.NightOwl, 120);
                    if (moving) SpawnTrail(player, DustID.PurpleTorch, Color.Purple);
                    break;
                case "syd":
                    player.AddBuff(BuffID.Mining, 60);
                    player.AddBuff(BuffID.Swiftness, 60);
                    player.AddBuff(BuffID.SugarRush, 60);
                    break;
                case "nkosi":
                    player.AddBuff(BuffID.Swiftness, 60);
                    player.jumpSpeedBoost += 2.2f;
                    break;
                case "nickolas":
                    player.AddBuff(BuffID.Wrath, 60);
                    player.AddBuff(BuffID.Ironskin, 60);
                    break;
                case "royal_dickhead":
                    player.AddBuff(BuffID.WellFed, 60);
                    player.AddBuff(BuffID.Endurance, 60);
                    break;
                case "bdlap":
                    player.AddBuff(BuffID.Wrath, 60);
                    player.AddBuff(BuffID.Swiftness, 60);
                    if (moving) SpawnTrail(player, DustID.GoldCoin, Color.Gold);
                    break;
                case "berry_host":
                    player.AddBuff(BuffID.Lucky, 60);
                    player.AddBuff(BuffID.Shine, 60);
                    break;
                case "berry_camo":
                    if (sneak) player.AddBuff(BuffID.Invisibility, 60);
                    player.AddBuff(BuffID.Swiftness, 60);
                    player.AddBuff(BuffID.Ironskin, 60);
                    break;
                case "berry_ninja":
                    player.AddBuff(BuffID.Wrath, 60);
                    player.AddBuff(BuffID.NightOwl, 120);
                    if (moving) SpawnTrail(player, DustID.Torch, Color.Crimson);
                    break;
                case "toaster_sage_toads":
                    player.jumpSpeedBoost += 2.0f;
                    player.AddBuff(BuffID.Endurance, 60);
                    player.AddBuff(BuffID.Lifeforce, 60);
                    break;
                case "toaster_tailed_beast":
                    player.AddBuff(BuffID.ObsidianSkin, 60);
                    player.AddBuff(BuffID.Swiftness, 60);
                    player.AddBuff(BuffID.Regeneration, 60);
                    if (moving) SpawnTrail(player, DustID.SolarFlare, Color.OrangeRed);
                    break;
                case "toaster_six_paths":
                    player.AddBuff(BuffID.Featherfall, 60);
                    player.AddBuff(BuffID.Wrath, 60);
                    player.AddBuff(BuffID.Rage, 60);
                    player.AddBuff(BuffID.Lifeforce, 60);
                    break;
                case "toaster_ninja_hero":
                    player.AddBuff(BuffID.Mining, 60);
                    player.AddBuff(BuffID.Swiftness, 60);
                    break;
                case "dueler_kame_hero":
                    player.AddBuff(BuffID.Wrath, 60);
                    player.AddBuff(BuffID.Swiftness, 60);
                    if (moving) SpawnTrail(player, DustID.Electric, Color.Gold);
                    break;
                case "aaron_faithful_wizard":
                    player.AddBuff(BuffID.Regeneration, 60);
                    player.AddBuff(BuffID.ManaRegeneration, 60);
                    break;
                case "toaster_brave_knight":
                    player.AddBuff(BuffID.Ironskin, 60);
                    player.AddBuff(BuffID.ObsidianSkin, 60);
                    player.AddBuff(BuffID.Wrath, 60);
                    break;
                case "toaster_paper_bag_vigilante":
                    player.AddBuff(BuffID.Swiftness, 60);
                    player.AddBuff(BuffID.Mining, 60);
                    player.AddBuff(BuffID.WellFed, 60);
                    break;
                case "devin_colorado_kid":
                    player.AddBuff(BuffID.Ironskin, 60);
                    player.AddBuff(BuffID.Warmth, 60);
                    break;
                case "jacob_block_survivor":
                    player.AddBuff(BuffID.Mining, 60);
                    player.AddBuff(BuffID.Ironskin, 60);
                    break;
                case "jacob_the_celebrant":
                    player.AddBuff(BuffID.Regeneration, 60);
                    player.AddBuff(BuffID.Lifeforce, 60);
                    player.AddBuff(BuffID.Lucky, 60);
                    break;
                case "jacob_ark_survivor":
                    player.AddBuff(BuffID.Hunter, 120);
                    player.AddBuff(BuffID.NightOwl, 120);
                    player.AddBuff(BuffID.Wrath, 60);
                    break;
                case "mr_lean_party_king":
                    player.AddBuff(BuffID.Swiftness, 60);
                    player.AddBuff(BuffID.Shine, 60);
                    player.jumpSpeedBoost += 1.5f;
                    break;
                case "lord_toaster_bedroom_vigilante":
                    player.AddBuff(BuffID.Regeneration, 60);
                    player.AddBuff(BuffID.Endurance, 60);
                    break;
                case "jacob_ritz_cracker":
                    player.AddBuff(BuffID.WellFed2, 60);
                    player.AddBuff(BuffID.Regeneration, 60);
                    break;
                case "devin_rat_king":
                    player.AddBuff(BuffID.NightOwl, 120);
                    player.AddBuff(BuffID.Swiftness, 60);
                    break;
                case "king_ritz":
                    player.AddBuff(BuffID.Lifeforce, 60);
                    player.AddBuff(BuffID.Endurance, 60);
                    player.AddBuff(BuffID.Wrath, 60);
                    break;
                case "stealth_lee_clan":
                    if (sneak) player.AddBuff(BuffID.Invisibility, 60);
                    player.AddBuff(BuffID.Swiftness, 60);
                    player.jumpSpeedBoost += 2f;
                    break;
                case "yungdoor":
                    player.AddBuff(BuffID.Endurance, 60);
                    player.AddBuff(BuffID.Ironskin, 60);
                    player.AddBuff(BuffID.Thorns, 60);
                    break;
                case "fatgoats_brotherhood":
                    player.AddBuff(BuffID.Wrath, 60);
                    player.AddBuff(BuffID.Rage, 60);
                    player.AddBuff(BuffID.Swiftness, 60);
                    player.AddBuff(BuffID.Endurance, 60);
                    player.AddBuff(BuffID.Regeneration, 60);
                    player.AddBuff(BuffID.Lifeforce, 60);
                    break;
                case "high_on_stealth":
                    player.AddBuff(BuffID.Featherfall, 60);
                    player.AddBuff(BuffID.Regeneration, 60);
                    break;
                case "devin_pregame_boot":
                    player.AddBuff(BuffID.Wrath, 60);
                    player.AddBuff(BuffID.Swiftness, 60);
                    break;
                case "devin_pregame_couch":
                    player.AddBuff(BuffID.Endurance, 60);
                    player.AddBuff(BuffID.WellFed, 60);
                    break;
                case "devin_over_indulged":
                    player.AddBuff(BuffID.Regeneration, 60);
                    player.AddBuff(BuffID.ObsidianSkin, 60);
                    break;
                case "nick_cameraman_chronicles":
                    player.AddBuff(BuffID.NightOwl, 120);
                    player.AddBuff(BuffID.Swiftness, 60);
                    player.AddBuff(BuffID.Mining, 60);
                    break;
                case "jacob_swashbuckler":
                    player.AddBuff(BuffID.Swiftness, 60);
                    player.AddBuff(BuffID.Wrath, 60);
                    player.jumpSpeedBoost += 1.8f;
                    break;
            }
        }

        private static void SpawnTrail(Player player, int dustType, Color color)
        {
            if (Main.rand.NextBool(3))
            {
                int d = Dust.NewDust(player.position, player.width, player.height, dustType, 0f, 0f, 120, color, 1.1f);
                Main.dust[d].noGravity = true;
                Main.dust[d].velocity *= 0.25f;
            }
        }
    }
}
