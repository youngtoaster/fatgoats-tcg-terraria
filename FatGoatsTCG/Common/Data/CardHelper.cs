using System;
using FatGoatsTCG.Content.Items.Cards;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace FatGoatsTCG.Common.Data
{
    public static class CardHelper
    {
        public static string SleeveName(int sleeve) => sleeve switch
        {
            1 => "Clear Sleeve",
            2 => "Gold Sleeve",
            3 => "Crimson Sleeve",
            4 => "Galaxy Sleeve",
            _ => ""
        };

        public static Color SleeveColor(int sleeve) => sleeve switch
        {
            1 => new Color(0xB8, 0xEC, 0xFF),
            2 => new Color(0xFF, 0xD9, 0x66),
            3 => new Color(0xFF, 0x5C, 0x6A),
            4 => new Color(0xD2, 0x8C, 0xFF),
            _ => Color.White
        };

        public static string GradeLabel(int grade) => grade switch
        {
            10 => "GEM MT 10",
            9 => "MINT 9",
            8 => "NM-MT 8",
            7 => "NM 7",
            6 => "EX-MT 6",
            5 => "EX 5",
            4 => "VG-EX 4",
            3 => "VG 3",
            2 => "GOOD 2",
            1 => "POOR 1",
            _ => ""
        };

        public static Color GradeColor(int grade) => grade switch
        {
            10 => new Color(0xFF, 0xD9, 0x66),
            9 => new Color(0x7C, 0xE0, 0x8A),
            8 => new Color(0x62, 0xD6, 0xF5),
            7 => new Color(0xC8, 0xD2, 0xE8),
            6 => new Color(0xE8, 0xC8, 0x7A),
            5 => new Color(0xE0, 0xA8, 0x60),
            4 => new Color(0xD9, 0x8B, 0x52),
            3 => new Color(0xD9, 0x6D, 0x52),
            2 => new Color(0xC9, 0x52, 0x52),
            1 => new Color(0x9E, 0x42, 0x42),
            _ => new Color(0xD9, 0x9B, 0x66)
        };

        public static string ConditionName(int grade) => grade switch
        {
            10 => "Flawless",
            9 => "Mint",
            8 => "Tiny Nick",
            7 => "Minor Edge Wear",
            6 => "Scuffed",
            5 => "Light Crease",
            4 => "Worn & Folded",
            3 => "Heavily Creased",
            2 => "Stained & Bent",
            1 => "Completely Beat Up",
            _ => "Raw"
        };

        public static bool IsCard(Item item) => item != null && !item.IsAir && item.ModItem is TradingCardItem;

        public static TradingCardItem AsCard(Item item) => IsCard(item) ? (TradingCardItem)item.ModItem : null;

        public static CardDefinition GetDef(Item item) => AsCard(item)?.Def;

        public static Item CreateCardStack(string cardId, int count = 1, bool foil = false, int grade = 0, int sleeve = 0, int prestige = 0)
        {
            CardDefinition def = ModCards.Get(cardId);
            if (def == null) return new Item();

            int type = ModContent.Find<ModItem>("FatGoatsTCG", def.ItemName).Type;
            Item item = new();
            item.SetDefaults(type);
            item.stack = Math.Max(1, count);
            if (item.ModItem is TradingCardItem card)
            {
                card.Foil = foil;
                card.Grade = Math.Clamp(grade, 0, 10);
                card.Sleeve = Math.Clamp(sleeve, 0, 4);
                card.Prestige = Math.Clamp(prestige, 0, 3);
            }
            return item;
        }

        public static Item CreateCardStack(CardDefinition def, bool foil = false, int grade = 0, int sleeve = 0, int prestige = 0)
            => CreateCardStack(def.Id, 1, foil, grade, sleeve, prestige);

        public static void GiveCardOrDrop(Player player, CardDefinition def, bool foil = false, int grade = 0, int sleeve = 0, int prestige = 0)
        {
            Item item = CreateCardStack(def, foil, grade, sleeve, prestige);
            if (!item.IsAir)
            {
                player.QuickSpawnItem(player.GetSource_GiftOrReward(), item, item.stack);
            }
        }
    }
}
