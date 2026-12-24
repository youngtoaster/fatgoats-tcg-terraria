using FatGoatsTCG.Content.Tiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FatGoatsTCG.Content.Items.Placeable
{
    public abstract class PlaceableTileItem : ModItem
    {
        protected abstract int TileType { get; }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType);
            Item.width = 28;
            Item.height = 28;
            Item.rare = ItemRarityID.Cyan;
            Item.value = Item.buyPrice(gold: 1);
        }
    }

    /// <summary>
    /// Eclipse Coliseum Stadium Kit — builds a grand physical 2D arena stadium around the player
    /// with tiled floor, crimson carpet, gold trim, glass rails, tiered bleachers, neon lights,
    /// twin pillars, and a central Eclipse Duel Arena!
    /// </summary>
    public class DuelStadiumKitItem : ModItem
    {
        public override string Texture => "FatGoatsTCG/Assets/Items/duel_stadium_kit";

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = 4;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.buyPrice(gold: 15);
        }

        public override bool? UseItem(Player player)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient) return true;

            int cx = (int)(player.Center.X / 16f);
            int by = (int)(player.Bottom.Y / 16f);

            int floor = ModContent.TileType<ArenaFloorTile>();
            int carpet = ModContent.TileType<ArenaCarpetTile>();
            int gold = ModContent.TileType<ArenaTrimGoldTile>();
            int light = ModContent.TileType<ArenaLightStripTile>();
            int pillar = ModContent.TileType<ArenaPillarTile>();
            int bleacher = ModContent.TileType<ArenaBleacherTile>();
            int glass = ModContent.TileType<ArenaRailGlassTile>();
            int arena = ModContent.TileType<EclipseArenaTile>();

            // Build 31-wide, 16-high Eclipse Coliseum shell cleanly
            for (int dx = -15; dx <= 15; dx++)
            {
                int x = cx + dx;
                if (x < 10 || x >= Main.maxTilesX - 10) continue;

                // Clear interior airspace
                for (int dy = -12; dy <= -1; dy++)
                {
                    int y = by + dy;
                    if (y >= 10 && y < Main.maxTilesY - 10)
                        WorldGen.KillTile(x, y, false, false, true);
                }

                // Floor & crimson center carpet
                PlaceClean(x, by, System.Math.Abs(dx) <= 6 ? carpet : floor);
                PlaceClean(x, by + 1, gold);

                // Overhead star truss lights
                PlaceClean(x, by - 13, (System.Math.Abs(dx) % 4 == 0) ? light : gold);
                if (System.Math.Abs(dx) == 14 || System.Math.Abs(dx) == 8)
                {
                    for (int dy = -12; dy <= -1; dy++)
                        PlaceClean(x, by + dy, pillar);
                }

                // Tiered bleachers on both sides!
                int adx = System.Math.Abs(dx);
                if (adx >= 9 && adx <= 13)
                {
                    int step = adx - 9;
                    if (step <= 3) PlaceClean(x, by - 1 - step, bleacher);
                    if (step == 0) PlaceClean(x, by - 2, glass);
                }
            }

            // Place central Eclipse Duel Arena
            WorldGen.PlaceObject(cx, by - 1, arena, true);

            SoundEngine.PlaySound(SoundID.Item122, player.position);
            Main.NewText("✦ ECLIPSE COLISEUM constructed! Right-click the center table to Duel!", new Color(245, 208, 122));
            return true;
        }

        private static void PlaceClean(int x, int y, int type)
        {
            if (x < 2 || y < 2 || x >= Main.maxTilesX - 2 || y >= Main.maxTilesY - 2) return;
            Tile t = Main.tile[x, y];
            t.HasTile = true;
            t.TileType = (ushort)type;
            t.TileFrameX = 0;
            t.TileFrameY = 0;
            WorldGen.SquareTileFrame(x, y, true);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.GoldBar, 15)
                .AddIngredient(ItemID.FallenStar, 5)
                .AddIngredient(ItemID.Glass, 20)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }

    // Placeable items for every station
    public class DuelArenaItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/duel_arena"; protected override int TileType => ModContent.TileType<DuelArenaTile>(); public override void AddRecipes() { CreateRecipe().AddIngredient(ItemID.GoldBar, 6).AddIngredient(ItemID.Wood, 12).AddTile(TileID.WorkBenches).Register(); } }
    public class VendingStandItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/vending_stand"; protected override int TileType => ModContent.TileType<VendingStandTile>(); public override void AddRecipes() { CreateRecipe().AddIngredient(ItemID.IronBar, 8).AddIngredient(ItemID.GoldBar, 4).AddIngredient(ItemID.Glass, 6).AddTile(TileID.Anvils).Register(); } }
    public class GachaMachineItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/gacha_machine"; protected override int TileType => ModContent.TileType<GachaMachineTile>(); public override void AddRecipes() { CreateRecipe().AddIngredient(ItemID.IronBar, 6).AddIngredient(ItemID.Glass, 8).AddIngredient(ItemID.Ruby, 2).AddTile(TileID.Anvils).Register(); } }
    public class FusionAnvilItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/fusion_anvil"; protected override int TileType => ModContent.TileType<FusionAnvilTile>(); public override void AddRecipes() { CreateRecipe().AddIngredient(ItemID.IronAnvil).AddIngredient(ItemID.Amethyst, 3).AddTile(TileID.WorkBenches).Register(); } }
    public class HallOfFameItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/hall_of_fame"; protected override int TileType => ModContent.TileType<HallOfFameTile>(); }
    public class CardDisplayStandItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/card_display_stand"; protected override int TileType => ModContent.TileType<CardDisplayStandTile>(); public override void AddRecipes() { CreateRecipe().AddIngredient(ItemID.Wood, 8).AddTile(TileID.WorkBenches).Register(); } }
    public class ClawMachineItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/claw_machine"; protected override int TileType => ModContent.TileType<ClawMachineTile>(); }
    public class PrizeWheelItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/prize_wheel"; protected override int TileType => ModContent.TileType<PrizeWheelTile>(); }
    public class FoilChamberItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/foil_chamber"; protected override int TileType => ModContent.TileType<FoilChamberTile>(); }
    public class SummonAltarItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/summon_altar"; protected override int TileType => ModContent.TileType<SummonAltarTile>(); }
    public class PrestigeShrineItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/prestige_shrine"; protected override int TileType => ModContent.TileType<PrestigeShrineTile>(); }
    public class StreakKioskItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/streak_kiosk"; protected override int TileType => ModContent.TileType<StreakKioskTile>(); }
    public class BountyBoardItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/bounty_board"; protected override int TileType => ModContent.TileType<BountyBoardTile>(); }
    public class AuctionPodiumItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/auction_podium"; protected override int TileType => ModContent.TileType<AuctionPodiumTile>(); }
    public class HoloDummyItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/holo_dummy"; protected override int TileType => ModContent.TileType<HoloDummyTile>(); }
    public class BoosterRackItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/booster_rack"; protected override int TileType => ModContent.TileType<BoosterRackTile>(); }
    public class AppraisalDeskItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/appraisal_desk"; protected override int TileType => ModContent.TileType<AppraisalDeskTile>(); }
    public class PackRipperItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/pack_ripper"; protected override int TileType => ModContent.TileType<PackRipperTile>(); }
    public class TradeTableItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/trade_table"; protected override int TileType => ModContent.TileType<TradeTableTile>(); }
    public class CardVaultItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/card_vault"; protected override int TileType => ModContent.TileType<CardVaultTile>(); }
    public class TournamentBoardItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/tournament_board"; protected override int TileType => ModContent.TileType<TournamentBoardTile>(); }
    public class DeckPortalItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/deck_portal"; protected override int TileType => ModContent.TileType<DeckPortalTile>(); }
    public class PackCannonItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/pack_cannon"; protected override int TileType => ModContent.TileType<PackCannonTile>(); }
    public class ShowcaseRingItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/showcase_ring"; protected override int TileType => ModContent.TileType<ShowcaseRingTile>(); }
    public class WalkoutGateItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/walkout_gate"; protected override int TileType => ModContent.TileType<WalkoutGateTile>(); }
    public class PhotoBoothItem : PlaceableTileItem { public override string Texture => "FatGoatsTCG/Assets/Items/photo_booth"; protected override int TileType => ModContent.TileType<PhotoBoothTile>(); }
}
