using System;
using FatGoatsTCG.Common.Data;
using FatGoatsTCG.Common.Players;
using FatGoatsTCG.Common.Systems;
using FatGoatsTCG.Content.Items.Packs;
using FatGoatsTCG.Content.NPCs;
using FatGoatsTCG.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FatGoatsTCG.Content.Items.Tools
{
    public class TradingCardBookItem : ModItem
    {
        public override string Texture => "FatGoatsTCG/Assets/Items/trading_card_book";
        public override void SetDefaults()
        {
            Item.width = 30; Item.height = 30; Item.maxStack = 1;
            Item.useTime = 16; Item.useAnimation = 16; Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ItemRarityID.Purple; Item.value = Item.buyPrice(gold: 2);
        }
        public override bool? UseItem(Player player)
        {
            if (Main.myPlayer == player.whoAmI) FatGoatsUISystem.Instance?.ToggleBinder();
            return true;
        }
        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient(ItemID.Book).AddIngredient(ItemID.GoldBar, 3).AddTile(TileID.WorkBenches).Register();
        }
    }

    public class AstralCrownItem : ModItem
    {
        public override string Texture => "FatGoatsTCG/Assets/Items/astral_crown";
        public override void SetDefaults()
        {
            Item.width = 30; Item.height = 28; Item.maxStack = 1;
            Item.useTime = 24; Item.useAnimation = 24; Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ItemRarityID.Purple; Item.value = Item.sellPrice(platinum: 1);
        }
        public override bool? UseItem(Player player)
        {
            SoundEngine.PlaySound(SoundID.Item29, player.position);
            for (int i = 0; i < 20; i++)
            {
                float ang = i * MathHelper.TwoPi / 20f;
                Vector2 p = player.Top + new Vector2(MathF.Cos(ang) * 26f, -12f + MathF.Sin(ang) * 8f);
                int d = Dust.NewDust(p, 4, 4, DustID.GoldCoin, 0f, -0.5f, 60, Color.Gold, 1.3f);
                Main.dust[d].noGravity = true;
            }
            return true;
        }
    }

    public class CardSlabItem : ModItem
    {
        public override string Texture => "FatGoatsTCG/Assets/Items/card_slab";
        public override void SetDefaults()
        {
            Item.width = 28; Item.height = 32; Item.maxStack = 99;
            Item.useTime = 16; Item.useAnimation = 16; Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ItemRarityID.Green; Item.value = Item.buyPrice(silver: 60);
        }
        public override bool? UseItem(Player player)
        {
            if (Main.myPlayer == player.whoAmI) FatGoatsUISystem.Instance?.OpenToolPicker(CardToolMode.GradeNormal, Item);
            return true;
        }
        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient(ItemID.Glass, 4).AddIngredient(ItemID.IronBar, 2).AddTile(TileID.WorkBenches).Register();
        }
    }

    public class GoldenSlabItem : ModItem
    {
        public override string Texture => "FatGoatsTCG/Assets/Items/golden_slab";
        public override void SetDefaults()
        {
            Item.width = 28; Item.height = 32; Item.maxStack = 99;
            Item.useTime = 16; Item.useAnimation = 16; Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ItemRarityID.Purple; Item.value = Item.buyPrice(gold: 8);
        }
        public override bool? UseItem(Player player)
        {
            if (Main.myPlayer == player.whoAmI) FatGoatsUISystem.Instance?.OpenToolPicker(CardToolMode.GradeGolden, Item);
            return true;
        }
    }

    public class CardRestorerItem : ModItem
    {
        public override string Texture => "FatGoatsTCG/Assets/Items/card_restorer";
        public override void SetDefaults()
        {
            Item.width = 28; Item.height = 30; Item.maxStack = 99;
            Item.useTime = 16; Item.useAnimation = 16; Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ItemRarityID.Green; Item.value = Item.buyPrice(gold: 1);
        }
        public override bool? UseItem(Player player)
        {
            if (Main.myPlayer == player.whoAmI) FatGoatsUISystem.Instance?.OpenToolPicker(CardToolMode.Restorer, Item);
            return true;
        }
    }

    public class FoilSprayItem : ModItem
    {
        public override string Texture => "FatGoatsTCG/Assets/Items/foil_spray";
        public override void SetDefaults()
        {
            Item.width = 28; Item.height = 30; Item.maxStack = 99;
            Item.useTime = 16; Item.useAnimation = 16; Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ItemRarityID.LightPurple; Item.value = Item.buyPrice(gold: 5);
        }
        public override bool? UseItem(Player player)
        {
            if (Main.myPlayer == player.whoAmI) FatGoatsUISystem.Instance?.OpenToolPicker(CardToolMode.FoilSpray, Item);
            return true;
        }
    }

    public class CardSleeveItem : ModItem
    {
        public override string Texture => "FatGoatsTCG/Assets/Items/card_sleeve";
        public override void SetDefaults()
        {
            Item.width = 26; Item.height = 30; Item.maxStack = 99;
            Item.useTime = 16; Item.useAnimation = 16; Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ItemRarityID.Cyan; Item.value = Item.buyPrice(silver: 40);
        }
        public override bool? UseItem(Player player)
        {
            if (Main.myPlayer == player.whoAmI) FatGoatsUISystem.Instance?.OpenToolPicker(CardToolMode.Sleeve, Item);
            return true;
        }
        public override void AddRecipes()
        {
            CreateRecipe(2).AddIngredient(ItemID.Glass, 2).AddIngredient(ItemID.Silk, 1).AddTile(TileID.WorkBenches).Register();
        }
    }

    public class CardCrackerItem : ModItem
    {
        public override string Texture => "FatGoatsTCG/Assets/Items/card_cracker";
        public override void SetDefaults()
        {
            Item.width = 28; Item.height = 28; Item.maxStack = 99;
            Item.useTime = 16; Item.useAnimation = 16; Item.useStyle = ItemUseStyleID.Swing;
            Item.rare = ItemRarityID.Orange; Item.value = Item.buyPrice(silver: 80);
        }
        public override bool? UseItem(Player player)
        {
            if (Main.myPlayer == player.whoAmI) FatGoatsUISystem.Instance?.OpenToolPicker(CardToolMode.Cracker, Item);
            return true;
        }
    }

    public class CardDuplicatorItem : ModItem
    {
        public override string Texture => "FatGoatsTCG/Assets/Items/card_duplicator";
        public override void SetDefaults()
        {
            Item.width = 28; Item.height = 30; Item.maxStack = 20;
            Item.useTime = 16; Item.useAnimation = 16; Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ItemRarityID.Purple; Item.value = Item.buyPrice(gold: 12);
        }
        public override bool? UseItem(Player player)
        {
            if (Main.myPlayer == player.whoAmI) FatGoatsUISystem.Instance?.OpenToolPicker(CardToolMode.Duplicator, Item);
            return true;
        }
    }

    public class ShardPouchItem : ModItem
    {
        public override string Texture => "FatGoatsTCG/Assets/Items/shard_pouch";
        public override void SetDefaults()
        {
            Item.width = 26; Item.height = 28; Item.maxStack = 99;
            Item.useTime = 18; Item.useAnimation = 18; Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true; Item.rare = ItemRarityID.Cyan; Item.value = Item.buyPrice(gold: 1);
            Item.UseSound = SoundID.Coins;
        }
        public override bool? UseItem(Player player)
        {
            if (Main.myPlayer == player.whoAmI)
            {
                player.GetModPlayer<FatGoatsPlayer>().AddShards(100);
                Main.NewText("✦ +100◆ Goat Shards!", Color.Aqua);
            }
            return true;
        }
    }

    public class MerchantBellItem : ModItem
    {
        public override string Texture => "FatGoatsTCG/Assets/Items/merchant_bell";
        public override void SetDefaults()
        {
            Item.width = 28; Item.height = 28; Item.maxStack = 20;
            Item.useTime = 24; Item.useAnimation = 24; Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true; Item.rare = ItemRarityID.Yellow; Item.value = Item.buyPrice(gold: 1);
            Item.UseSound = SoundID.Item35;
        }
        public override bool? UseItem(Player player)
        {
            int npcType = ModContent.NPCType<CardMerchantNPC>();
            if (!NPC.AnyNPCs(npcType) && Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.NewNPC(player.GetSource_ItemUse(Item), (int)player.Center.X + player.direction * 64, (int)player.Bottom.Y - 24, npcType);
                Main.NewText("✦ Summoned the Wandering Card Merchant!", new Color(245, 208, 122));
            }
            else
            {
                Main.NewText("A Wandering Card Merchant is already in your world!", Color.Gold);
            }
            return true;
        }
    }

    public class CardMagnetItem : ModItem
    {
        public override string Texture => "FatGoatsTCG/Assets/Items/card_magnet";
        public override void SetDefaults()
        {
            Item.width = 28; Item.height = 28; Item.maxStack = 1;
            Item.useTime = 20; Item.useAnimation = 20; Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ItemRarityID.Cyan; Item.value = Item.buyPrice(gold: 2);
            Item.UseSound = SoundID.Item8;
        }
        public override bool? UseItem(Player player)
        {
            int pulled = 0;
            foreach (Item it in Main.item)
            {
                if (it != null && it.active && Vector2.Distance(it.Center, player.Center) < 420f)
                {
                    it.Center = player.Center;
                    pulled++;
                }
            }
            player.AddBuff(BuffID.Lucky, 1200);
            player.AddBuff(BuffID.Swiftness, 1200);
            Main.NewText($"✦ Pulled {pulled} item(s) + Luck & Speed!", Color.Gold);
            return true;
        }
    }

    public class PartyPopperItem : ModItem
    {
        public override string Texture => "FatGoatsTCG/Assets/Items/party_popper";
        public override void SetDefaults()
        {
            Item.width = 28; Item.height = 28; Item.maxStack = 99;
            Item.useTime = 16; Item.useAnimation = 16; Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true; Item.rare = ItemRarityID.Yellow;
            Item.UseSound = SoundID.Item14;
        }
        public override bool? UseItem(Player player)
        {
            for (int i = 0; i < 40; i++)
            {
                Vector2 v = new Vector2(Main.rand.NextFloat(-5f, 5f), Main.rand.NextFloat(-8f, -2f));
                Color c = Main.hslToRgb(Main.rand.NextFloat(), 0.9f, 0.65f);
                int d = Dust.NewDust(player.Top, 12, 12, DustID.Confetti, v.X, v.Y, 40, c, 1.4f);
                Main.dust[d].noGravity = false;
            }
            return true;
        }
    }

    public class AirdropFlareItem : ModItem
    {
        public override string Texture => "FatGoatsTCG/Assets/Items/airdrop_flare";
        public override void SetDefaults()
        {
            Item.width = 28; Item.height = 28; Item.maxStack = 20;
            Item.useTime = 24; Item.useAnimation = 24; Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true; Item.rare = ItemRarityID.Red;
            Item.UseSound = SoundID.Item14;
        }
        public override bool? UseItem(Player player)
        {
            if (Main.myPlayer == player.whoAmI)
            {
                Vector2 spawn = player.Center + new Vector2(player.direction * 96f, -520f);
                Projectile.NewProjectile(player.GetSource_ItemUse(Item), spawn, new Vector2(0f, 3.6f),
                    ModContent.ProjectileType<AirdropCrateProjectile>(), 0, 0f, player.whoAmI, player.Bottom.Y - 24f);
                Main.NewText("✦ SUPPLY AIRDROP INBOUND!", Color.Gold);
            }
            return true;
        }
    }

    public class ScratchTicketItem : ModItem
    {
        private int _stage;
        public override string Texture => "FatGoatsTCG/Assets/Items/scratch_ticket";
        protected override bool CloneNewInstances => true;

        public override void SetDefaults()
        {
            Item.width = 30; Item.height = 26; Item.maxStack = 1;
            Item.useTime = 16; Item.useAnimation = 16; Item.useStyle = ItemUseStyleID.Swing;
            Item.rare = ItemRarityID.Yellow; Item.value = Item.buyPrice(silver: 75);
            Item.UseSound = SoundID.Coins;
        }

        public override bool? UseItem(Player player)
        {
            if (Main.myPlayer != player.whoAmI) return true;
            _stage++;
            if (_stage < 3)
            {
                Main.NewText($"✦ Scratched panel {_stage}/3 — use again!", Color.Yellow);
                return true;
            }

            FatGoatsPlayer fg = player.GetModPlayer<FatGoatsPlayer>();
            double r = Main.rand.NextDouble();
            string msg;
            if (r < 0.08) { player.QuickSpawnItem(player.GetSource_GiftOrReward(), ModContent.ItemType<GodPackItem>()); msg = "JACKPOT! GOD PACK!"; }
            else if (r < 0.25) { player.QuickSpawnItem(player.GetSource_GiftOrReward(), ModContent.ItemType<GoldenSlabItem>()); msg = "WINNER! GOLDEN SLAB!"; }
            else if (r < 0.50) { player.QuickSpawnItem(player.GetSource_GiftOrReward(), ModContent.ItemType<FoilSprayItem>()); msg = "WINNER! FOIL SPRAY!"; }
            else if (r < 0.78) { int amt = 80 + Main.rand.Next(120); fg.AddShards(amt); msg = $"WINNER! +{amt}◆ Shards!"; }
            else { player.QuickSpawnItem(player.GetSource_GiftOrReward(), ModContent.ItemType<BoosterPackItem>()); msg = "WINNER! BOOSTER PACK!"; }

            SoundEngine.PlaySound(SoundID.Item4, player.position);
            Main.NewText($"✦ SCRATCH TICKET: {msg}", Color.Gold);
            Item.stack--;
            if (Item.stack <= 0) Item.TurnToAir();
            return true;
        }
    }

    public class MeteorBeaconItem : ModItem
    {
        public override string Texture => "FatGoatsTCG/Assets/Items/meteor_beacon";
        public override void SetDefaults()
        {
            Item.width = 28; Item.height = 30; Item.maxStack = 20;
            Item.useTime = 24; Item.useAnimation = 24; Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true; Item.rare = ItemRarityID.Purple;
            Item.UseSound = SoundID.Item74;
        }
        public override bool? UseItem(Player player)
        {
            if (Main.myPlayer == player.whoAmI)
            {
                Vector2 target = player.Center + new Vector2(player.direction * 110f, 0f);
                Vector2 spawn = target + new Vector2(-180f * player.direction, -560f);
                Vector2 vel = (target - spawn).SafeNormalize(Vector2.UnitY) * 14f;
                Projectile.NewProjectile(player.GetSource_ItemUse(Item), spawn, vel,
                    ModContent.ProjectileType<CardMeteorProjectile>(), 0, 0f, player.whoAmI, target.Y);
                Main.NewText("✦ COSMIC CARD METEOR INBOUND!", new Color(255, 150, 84));
            }
            return true;
        }
    }

    public class CardDroneItem : ModItem
    {
        public override string Texture => "FatGoatsTCG/Assets/Items/card_drone";
        public override void SetDefaults()
        {
            Item.width = 28; Item.height = 28; Item.maxStack = 1;
            Item.useTime = 18; Item.useAnimation = 18; Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ItemRarityID.Cyan; Item.value = Item.buyPrice(gold: 4);
            Item.UseSound = SoundID.Item8;
        }
        public override bool? UseItem(Player player)
        {
            if (Main.myPlayer != player.whoAmI) return true;
            FatGoatsPlayer fg = player.GetModPlayer<FatGoatsPlayer>();
            fg.HoloDroneActive = !fg.HoloDroneActive;
            if (fg.HoloDroneActive && string.IsNullOrEmpty(fg.HoloDroneCardId) && ModCards.All.Count > 0)
                fg.HoloDroneCardId = ModCards.All[0].Id;
            Main.NewText(fg.HoloDroneActive ? "✦ Card Holo-Drone: ONLINE (Magnet Active!)" : "Card Holo-Drone: STANDBY",
                fg.HoloDroneActive ? Color.Aqua : Color.Gray);
            return true;
        }
    }

    public class AdminBookItem : ModItem
    {
        public override string Texture => "FatGoatsTCG/Assets/Items/admin_book";
        public override void SetDefaults()
        {
            Item.width = 30; Item.height = 30; Item.maxStack = 1;
            Item.useTime = 18; Item.useAnimation = 18; Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ItemRarityID.Red;
        }
        public override bool? UseItem(Player player)
        {
            if (Main.myPlayer == player.whoAmI)
            {
                FatGoatsPlayer fg = player.GetModPlayer<FatGoatsPlayer>();
                fg.AddShards(500);
                player.QuickSpawnItem(player.GetSource_GiftOrReward(), ModContent.ItemType<GodPackItem>(), 1);
                Main.NewText("✦ Admin Tome: Granted +500◆ Shards & 1 God Pack!", Color.Gold);
            }
            return true;
        }
    }

    public class TradeScrollItem : ModItem
    {
        public override string Texture => "FatGoatsTCG/Assets/Items/trade_scroll";
        public override void SetDefaults()
        {
            Item.width = 28; Item.height = 28; Item.maxStack = 1;
            Item.useTime = 18; Item.useAnimation = 18; Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ItemRarityID.Cyan;
        }
        public override bool? UseItem(Player player)
        {
            if (Main.myPlayer == player.whoAmI) FatGoatsUISystem.Instance?.ToggleMerchant();
            return true;
        }
    }
}
