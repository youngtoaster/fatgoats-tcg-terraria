using FatGoatsTCG.Common.Data;
using FatGoatsTCG.Common.Players;
using FatGoatsTCG.Common.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FatGoatsTCG.Content.Items.Packs
{
    public class BoosterPackItem : ModItem
    {
        public override string Texture => "FatGoatsTCG/Assets/Items/booster_pack";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 32;
            Item.maxStack = 99;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
            Item.rare = ItemRarityID.Cyan;
            Item.value = Item.buyPrice(gold: 1);
            Item.UseSound = SoundID.Item4;
        }

        public override bool? UseItem(Player player)
        {
            if (Main.myPlayer != player.whoAmI) return true;
            FatGoatsPlayer fg = player.GetModPlayer<FatGoatsPlayer>();
            CardDefinition[] cards = new CardDefinition[3];
            bool[] foils = new bool[3];
            bool[] isNew = new bool[3];

            for (int i = 0; i < 3; i++)
            {
                CardDefinition def = ModCards.RandomWeighted(Main.rand, i == 2 ? CardRarity.UltraRare : CardRarity.Rare);
                double foilChance = def.Rarity switch
                {
                    CardRarity.SecretRare => 0.50,
                    CardRarity.MythicRare => 0.35,
                    CardRarity.Legendary => 0.25,
                    _ => 0.20
                };
                bool isFoil = Main.rand.NextDouble() < foilChance;
                cards[i] = def;
                foils[i] = isFoil;
                isNew[i] = !fg.IsUnlocked(def.Id);
                fg.Unlock(def.Id);
                if (isFoil) fg.SetFoil(def.Id);
                if (!isNew[i]) fg.AddShards(def.Rarity.SalvageShards() / 2);
                CardHelper.GiveCardOrDrop(player, def, isFoil, 0);
            }

            fg.PacksOpened++;
            fg.AddShards(15);
            SkyShowSystem.StartBoosterShow(player, "✦ BOOSTER PACK ✦", cards, foils, isNew, new Color(98, 214, 245));
            Main.NewText("✦ Booster Pack opened! (+15◆ Shards)", new Color(245, 208, 122));
            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.GoldBar, 2)
                .AddIngredient(ItemID.FallenStar, 2)
                .AddIngredient(ItemID.Silk, 2)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }

    public class GodPackItem : ModItem
    {
        public override string Texture => "FatGoatsTCG/Assets/Items/god_pack";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 32;
            Item.maxStack = 99;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.buyPrice(gold: 10);
            Item.UseSound = SoundID.Item29;
        }

        public override bool? UseItem(Player player)
        {
            if (Main.myPlayer != player.whoAmI) return true;
            FatGoatsPlayer fg = player.GetModPlayer<FatGoatsPlayer>();
            CardDefinition[] cards = new CardDefinition[3];
            bool[] foils = { true, true, true };
            bool[] isNew = new bool[3];

            for (int i = 0; i < 3; i++)
            {
                CardDefinition def = ModCards.RandomWeighted(Main.rand, CardRarity.Legendary);
                cards[i] = def;
                isNew[i] = !fg.IsUnlocked(def.Id);
                fg.Unlock(def.Id);
                fg.SetFoil(def.Id);
                CardHelper.GiveCardOrDrop(player, def, true, 0);
            }

            fg.PacksOpened++;
            fg.AddShards(50);
            SkyShowSystem.StartBoosterShow(player, "★ CELESTIAL GOD PACK ★", cards, foils, isNew, new Color(255, 217, 102));
            Main.NewText("✦ CELESTIAL GOD PACK! 3 ALL-FOIL LEGENDS! (+50◆ Shards)", new Color(255, 217, 102));
            return true;
        }
    }

    public class ChaosPackItem : ModItem
    {
        public override string Texture => "FatGoatsTCG/Assets/Items/chaos_pack";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 32;
            Item.maxStack = 99;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
            Item.rare = ItemRarityID.LightPurple;
            Item.value = Item.buyPrice(gold: 4);
            Item.UseSound = SoundID.Item4;
        }

        public override bool? UseItem(Player player)
        {
            if (Main.myPlayer != player.whoAmI) return true;
            FatGoatsPlayer fg = player.GetModPlayer<FatGoatsPlayer>();
            CardDefinition[] cards = new CardDefinition[3];
            bool[] foils = new bool[3];
            bool[] isNew = new bool[3];
            int rolledGrade = 1 + Main.rand.Next(10);

            for (int i = 0; i < 3; i++)
            {
                CardDefinition def = ModCards.RandomWeighted(Main.rand);
                bool isFoil = (i == 1) || Main.rand.NextDouble() < 0.30;
                int grade = (i == 2) ? rolledGrade : 0;
                cards[i] = def;
                foils[i] = isFoil;
                isNew[i] = !fg.IsUnlocked(def.Id);
                fg.Unlock(def.Id);
                if (isFoil) fg.SetFoil(def.Id);
                CardHelper.GiveCardOrDrop(player, def, isFoil, grade);
            }

            fg.PacksOpened++;
            fg.AddShards(25);
            SkyShowSystem.StartBoosterShow(player, $"CHAOS PACK (PSA {rolledGrade}!)", cards, foils, isNew, new Color(240, 140, 232));
            Main.NewText($"✦ CHAOS PACK! Includes a pre-graded PSA {rolledGrade} card! (+25◆ Shards)", new Color(240, 140, 232));
            return true;
        }
    }
}
