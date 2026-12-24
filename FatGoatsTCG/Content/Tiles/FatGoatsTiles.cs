using FatGoatsTCG.Common.Data;
using FatGoatsTCG.Common.Players;
using FatGoatsTCG.Common.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace FatGoatsTCG.Content.Tiles
{
    // --- SOLID STADIUM CONSTRUCTION TILES ---
    public class ArenaFloorTile : ModTile
    {
        public override string Texture => "FatGoatsTCG/Assets/Tiles/ArenaFloorTile";
        public override void SetStaticDefaults() { Main.tileSolid[Type] = true; Main.tileMergeDirt[Type] = true; Main.tileBlockLight[Type] = true; AddMapEntry(new Color(28, 30, 44)); }
    }
    public class ArenaCarpetTile : ModTile
    {
        public override string Texture => "FatGoatsTCG/Assets/Tiles/ArenaCarpetTile";
        public override void SetStaticDefaults() { Main.tileSolid[Type] = true; Main.tileBlockLight[Type] = true; AddMapEntry(new Color(148, 28, 46)); }
    }
    public class ArenaWallPanelTile : ModTile
    {
        public override string Texture => "FatGoatsTCG/Assets/Tiles/ArenaWallPanelTile";
        public override void SetStaticDefaults() { Main.tileSolid[Type] = true; Main.tileBlockLight[Type] = true; AddMapEntry(new Color(20, 22, 34)); }
    }
    public class ArenaPillarTile : ModTile
    {
        public override string Texture => "FatGoatsTCG/Assets/Tiles/ArenaPillarTile";
        public override void SetStaticDefaults() { Main.tileSolid[Type] = false; AddMapEntry(new Color(235, 192, 88)); }
    }
    public class ArenaLightStripTile : ModTile
    {
        public override string Texture => "FatGoatsTCG/Assets/Tiles/ArenaLightStripTile";
        public override void SetStaticDefaults() { Main.tileLighted[Type] = true; Main.tileSolid[Type] = true; AddMapEntry(new Color(98, 232, 255)); }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) { r = 0.35f; g = 0.85f; b = 1.0f; }
    }
    public class ArenaBleacherTile : ModTile
    {
        public override string Texture => "FatGoatsTCG/Assets/Tiles/ArenaBleacherTile";
        public override void SetStaticDefaults() { Main.tileSolidTop[Type] = true; Main.tileTable[Type] = true; AddMapEntry(new Color(168, 36, 54)); }
    }
    public class ArenaRailGlassTile : ModTile
    {
        public override string Texture => "FatGoatsTCG/Assets/Tiles/ArenaRailGlassTile";
        public override void SetStaticDefaults() { Main.tileSolid[Type] = false; Main.tileBlockLight[Type] = false; AddMapEntry(new Color(120, 210, 240)); }
    }
    public class ArenaTrimGoldTile : ModTile
    {
        public override string Texture => "FatGoatsTCG/Assets/Tiles/ArenaTrimGoldTile";
        public override void SetStaticDefaults() { Main.tileSolid[Type] = true; Main.tileLighted[Type] = true; AddMapEntry(new Color(235, 192, 88)); }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) { r = 0.55f; g = 0.42f; b = 0.14f; }
    }

    // --- INTERACTIVE FURNITURE BASE ---
    public abstract class FatGoatsStationTileBase : ModTile
    {
        protected virtual int WidthTiles => 2;
        protected virtual int HeightTiles => 2;
        protected virtual Color MapColor => new(245, 208, 122);
        protected virtual bool EmitsLight => true;

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLighted[Type] = EmitsLight;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
            TileObjectData.newTile.Width = WidthTiles;
            TileObjectData.newTile.Height = HeightTiles;
            TileObjectData.newTile.Origin = new Point16(WidthTiles / 2, HeightTiles - 1);
            TileObjectData.newTile.CoordinateHeights = new int[HeightTiles];
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 0;
            for (int k = 0; k < HeightTiles; k++) TileObjectData.newTile.CoordinateHeights[k] = 16;
            TileObjectData.addTile(Type);
            AddMapEntry(MapColor);
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            if (EmitsLight) { r = 0.45f; g = 0.38f; b = 0.22f; }
        }

        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
        }
    }

    public class DuelArenaTile : FatGoatsStationTileBase
    {
        public override string Texture => "FatGoatsTCG/Assets/Tiles/DuelArenaTile";
        protected override int WidthTiles => 3;
        protected override int HeightTiles => 2;
        protected override Color MapColor => new(69, 179, 110);
        public override bool RightClick(int i, int j)
        {
            SoundEngine.PlaySound(SoundID.Item4);
            FatGoatsUISystem.Instance?.ToggleDuel();
            return true;
        }
    }

    public class EclipseArenaTile : DuelArenaTile
    {
        public override string Texture => "FatGoatsTCG/Assets/Tiles/EclipseArenaTile";
        protected override Color MapColor => new(179, 120, 240);
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) { r = 0.55f; g = 0.30f; b = 0.85f; }
    }

    public class VendingStandTile : FatGoatsStationTileBase
    {
        public override string Texture => "FatGoatsTCG/Assets/Tiles/VendingStandTile";
        protected override int WidthTiles => 2;
        protected override int HeightTiles => 3;
        public override bool RightClick(int i, int j)
        {
            FatGoatsUISystem.Instance?.ToggleMerchant();
            return true;
        }
    }

    public class GachaMachineTile : FatGoatsStationTileBase
    {
        public override string Texture => "FatGoatsTCG/Assets/Tiles/GachaMachineTile";
        protected override int WidthTiles => 2;
        protected override int HeightTiles => 3;
        protected override Color MapColor => new(240, 106, 106);
        public override bool RightClick(int i, int j)
        {
            Player p = Main.LocalPlayer;
            FatGoatsPlayer fg = p.GetModPlayer<FatGoatsPlayer>();
            if (fg.Shards < 60) { Main.NewText($"Need 60◆ Shards to spin Gacha! (Have {fg.Shards}◆)", Color.OrangeRed); return true; }
            fg.AddShards(-60);
            double r = Main.rand.NextDouble();
            SoundEngine.PlaySound(SoundID.Item4, p.position);
            if (r < 0.08) { p.QuickSpawnItem(p.GetSource_GiftOrReward(), ModContent.ItemType<Items.Packs.GodPackItem>()); Main.NewText("✦ GACHA JACKPOT: GOD PACK!", Color.Gold); }
            else if (r < 0.25) { p.QuickSpawnItem(p.GetSource_GiftOrReward(), ModContent.ItemType<Items.Packs.ChaosPackItem>()); Main.NewText("✦ GACHA: CHAOS PACK!", new Color(240, 140, 232)); }
            else if (r < 0.45) { p.QuickSpawnItem(p.GetSource_GiftOrReward(), ModContent.ItemType<Items.Tools.FoilSprayItem>()); Main.NewText("✦ GACHA: FOIL SPRAY!", Color.Magenta); }
            else { p.QuickSpawnItem(p.GetSource_GiftOrReward(), ModContent.ItemType<Items.Packs.BoosterPackItem>()); Main.NewText("✦ GACHA: BOOSTER PACK!", Color.Cyan); }
            return true;
        }
    }

    public class FusionAnvilTile : FatGoatsStationTileBase
    {
        public override string Texture => "FatGoatsTCG/Assets/Tiles/FusionAnvilTile";
        protected override Color MapColor => new(179, 120, 240);
        public override bool RightClick(int i, int j)
        {
            FatGoatsUISystem.Instance?.ToggleBinder();
            return true;
        }
    }

    public class PrizeWheelTile : FatGoatsStationTileBase
    {
        public override string Texture => "FatGoatsTCG/Assets/Tiles/PrizeWheelTile";
        protected override int WidthTiles => 2;
        protected override int HeightTiles => 3;
        public override bool RightClick(int i, int j)
        {
            Player p = Main.LocalPlayer;
            FatGoatsPlayer fg = p.GetModPlayer<FatGoatsPlayer>();
            if (fg.Shards < 50) { Main.NewText($"Need 50◆ Shards to spin Wheel of Goats! (Have {fg.Shards}◆)", Color.OrangeRed); return true; }
            fg.AddShards(-50);
            int roll = Main.rand.Next(8);
            string[] names = { "BOOSTER PACK", "+100◆ SHARDS", "FOIL SPRAY", "BUST", "CHAOS PACK", "+250◆ SHARDS", "GOD PACK", "+50◆ SHARDS" };
            switch (roll)
            {
                case 0: p.QuickSpawnItem(p.GetSource_GiftOrReward(), ModContent.ItemType<Items.Packs.BoosterPackItem>()); break;
                case 1: fg.AddShards(100); break;
                case 2: p.QuickSpawnItem(p.GetSource_GiftOrReward(), ModContent.ItemType<Items.Tools.FoilSprayItem>()); break;
                case 4: p.QuickSpawnItem(p.GetSource_GiftOrReward(), ModContent.ItemType<Items.Packs.ChaosPackItem>()); break;
                case 5: fg.AddShards(250); break;
                case 6: p.QuickSpawnItem(p.GetSource_GiftOrReward(), ModContent.ItemType<Items.Packs.GodPackItem>()); break;
                case 7: fg.AddShards(50); break;
            }
            SoundEngine.PlaySound(roll == 3 ? SoundID.Item16 : SoundID.Coins, p.position);
            Main.NewText($"✦ WHEEL OF GOATS: {names[roll]}!", roll == 6 ? Color.Gold : (roll == 3 ? Color.Gray : Color.Aqua));
            return true;
        }
    }

    public class ClawMachineTile : FatGoatsStationTileBase
    {
        public override string Texture => "FatGoatsTCG/Assets/Tiles/ClawMachineTile";
        protected override int WidthTiles => 2;
        protected override int HeightTiles => 3;
        protected override Color MapColor => new(255, 110, 180);
        public override bool RightClick(int i, int j)
        {
            Player p = Main.LocalPlayer;
            FatGoatsPlayer fg = p.GetModPlayer<FatGoatsPlayer>();
            if (fg.Shards < 45) { Main.NewText($"Need 45◆ Shards to play Claw Machine! (Have {fg.Shards}◆)", Color.OrangeRed); return true; }
            fg.AddShards(-45);
            if (Main.rand.NextDouble() < 0.65)
            {
                int reward = Main.rand.NextBool(4) ? ModContent.ItemType<Items.Packs.ChaosPackItem>() : ModContent.ItemType<Items.Packs.BoosterPackItem>();
                p.QuickSpawnItem(p.GetSource_GiftOrReward(), reward);
                SoundEngine.PlaySound(SoundID.Coins, p.position);
                Main.NewText("✦ CLAW GRABBED A PACK!", Color.HotPink);
            }
            else
            {
                Main.NewText("Claw slipped! Try again!", Color.Silver);
            }
            return true;
        }
    }

    public class FoilChamberTile : FatGoatsStationTileBase
    {
        public override string Texture => "FatGoatsTCG/Assets/Tiles/FoilChamberTile";
        protected override int WidthTiles => 2;
        protected override int HeightTiles => 3;
        protected override Color MapColor => new(198, 124, 255);
        public override bool RightClick(int i, int j)
        {
            FatGoatsUISystem.Instance?.OpenToolPicker(CardToolMode.FoilChamber, null);
            return true;
        }
    }

    public class PrestigeShrineTile : FatGoatsStationTileBase
    {
        public override string Texture => "FatGoatsTCG/Assets/Tiles/PrestigeShrineTile";
        protected override int WidthTiles => 2;
        protected override int HeightTiles => 3;
        protected override Color MapColor => new(240, 140, 232);
        public override bool RightClick(int i, int j)
        {
            FatGoatsUISystem.Instance?.OpenToolPicker(CardToolMode.Prestige, null);
            return true;
        }
    }

    public class SummonAltarTile : FatGoatsStationTileBase
    {
        public override string Texture => "FatGoatsTCG/Assets/Tiles/SummonAltarTile";
        protected override int WidthTiles => 3;
        protected override int HeightTiles => 2;
        protected override Color MapColor => new(179, 120, 240);
        public override bool RightClick(int i, int j)
        {
            Player p = Main.LocalPlayer;
            FatGoatsPlayer fg = p.GetModPlayer<FatGoatsPlayer>();
            if (fg.Shards < 250) { Main.NewText($"Dragon Summon Altar requires 250◆ Shards! (Have {fg.Shards}◆)", Color.OrangeRed); return true; }
            fg.AddShards(-250);
            CardDefinition def = ModCards.RandomWeighted(Main.rand, CardRarity.MythicRare);
            fg.Unlock(def.Id);
            fg.SetFoil(def.Id);
            CardHelper.GiveCardOrDrop(p, def, true, 0);
            SkyShowSystem.StartBoosterShow(p, "★ DRAGON SUMMON ALTAR ★", new[] { def }, new[] { true }, new[] { true }, Color.Gold);
            Main.NewText($"✦ ALTAR SUMMONED: FOIL {def.Name}!", def.Rarity.ToColor());
            return true;
        }
    }

    public class StreakKioskTile : FatGoatsStationTileBase
    {
        public override string Texture => "FatGoatsTCG/Assets/Tiles/StreakKioskTile";
        protected override int WidthTiles => 2;
        protected override int HeightTiles => 3;
        protected override Color MapColor => new(98, 214, 245);
        public override bool RightClick(int i, int j)
        {
            Player p = Main.LocalPlayer;
            FatGoatsPlayer fg = p.GetModPlayer<FatGoatsPlayer>();
            int today = (int)(System.DateTime.UtcNow - new System.DateTime(2025, 1, 1)).TotalDays;
            if (fg.LastCheckInDay == today)
            {
                Main.NewText($"Daily Streak already claimed today! ({fg.DailyStreak}/7)", Color.Silver);
                return true;
            }
            fg.DailyStreak = (fg.LastCheckInDay == today - 1) ? ((fg.DailyStreak % 7) + 1) : 1;
            fg.LastCheckInDay = today;
            int shards = fg.DailyStreak * 25;
            fg.AddShards(shards);
            if (fg.DailyStreak == 7)
            {
                p.QuickSpawnItem(p.GetSource_GiftOrReward(), ModContent.ItemType<Items.Packs.GodPackItem>());
                Main.NewText($"✦ DAY 7 JACKPOT! +{shards}◆ Shards & GOD PACK!", Color.Gold);
            }
            else
            {
                Main.NewText($"✦ Daily Check-In Day {fg.DailyStreak}/7! +{shards}◆ Shards!", Color.Aqua);
            }
            SoundEngine.PlaySound(SoundID.Coins, p.position);
            return true;
        }
    }

    // --- COLLECTOR HALL & ARENA DECOR STATIONS ---
    public class HallOfFameTile : FatGoatsStationTileBase { public override string Texture => "FatGoatsTCG/Assets/Tiles/HallOfFameTile"; }
    public class CardDisplayStandTile : FatGoatsStationTileBase { public override string Texture => "FatGoatsTCG/Assets/Tiles/CardDisplayStandTile"; }
    public class BountyBoardTile : FatGoatsStationTileBase { public override string Texture => "FatGoatsTCG/Assets/Tiles/BountyBoardTile"; protected override int WidthTiles => 3; }
    public class AuctionPodiumTile : FatGoatsStationTileBase { public override string Texture => "FatGoatsTCG/Assets/Tiles/AuctionPodiumTile"; }
    public class HoloDummyTile : FatGoatsStationTileBase { public override string Texture => "FatGoatsTCG/Assets/Tiles/HoloDummyTile"; protected override int HeightTiles => 3; }
    public class BoosterRackTile : FatGoatsStationTileBase { public override string Texture => "FatGoatsTCG/Assets/Tiles/BoosterRackTile"; }
    public class AppraisalDeskTile : FatGoatsStationTileBase { public override string Texture => "FatGoatsTCG/Assets/Tiles/AppraisalDeskTile"; protected override int WidthTiles => 3; }
    public class PackRipperTile : FatGoatsStationTileBase { public override string Texture => "FatGoatsTCG/Assets/Tiles/PackRipperTile"; }
    public class TradeTableTile : FatGoatsStationTileBase { public override string Texture => "FatGoatsTCG/Assets/Tiles/TradeTableTile"; protected override int WidthTiles => 3; }
    public class CardVaultTile : FatGoatsStationTileBase { public override string Texture => "FatGoatsTCG/Assets/Tiles/CardVaultTile"; }
    public class TournamentBoardTile : FatGoatsStationTileBase { public override string Texture => "FatGoatsTCG/Assets/Tiles/TournamentBoardTile"; protected override int WidthTiles => 3; }
    public class DeckPortalTile : FatGoatsStationTileBase { public override string Texture => "FatGoatsTCG/Assets/Tiles/DeckPortalTile"; protected override int HeightTiles => 3; }
    public class PackCannonTile : FatGoatsStationTileBase { public override string Texture => "FatGoatsTCG/Assets/Tiles/PackCannonTile"; }
    public class ShowcaseRingTile : FatGoatsStationTileBase { public override string Texture => "FatGoatsTCG/Assets/Tiles/ShowcaseRingTile"; }
    public class WalkoutGateTile : FatGoatsStationTileBase { public override string Texture => "FatGoatsTCG/Assets/Tiles/WalkoutGateTile"; protected override int WidthTiles => 3; protected override int HeightTiles => 3; }
    public class PhotoBoothTile : FatGoatsStationTileBase { public override string Texture => "FatGoatsTCG/Assets/Tiles/PhotoBoothTile"; protected override int HeightTiles => 3; }
}
