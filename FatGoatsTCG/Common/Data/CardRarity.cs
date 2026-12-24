using Microsoft.Xna.Framework;

namespace FatGoatsTCG.Common.Data
{
    public enum CardRarity
    {
        Rare = 0,
        UltraRare = 1,
        Legendary = 2,
        MythicRare = 3,
        SecretRare = 4
    }

    public readonly record struct RarityInfo(
        string Label,
        string ShortLabel,
        uint Rgb,
        int Stars,
        int SalvageShards,
        int CraftShards,
        int PackWeight
    )
    {
        public Color Color => new((int)((Rgb >> 16) & 0xFF), (int)((Rgb >> 8) & 0xFF), (int)(Rgb & 0xFF));
    }

    public static class CardRarityExt
    {
        public static RarityInfo Info(this CardRarity rarity) => rarity switch
        {
            CardRarity.Rare => new("Rare", "RARE", 0x62D6F5, 3, 15, 60, 42),
            CardRarity.UltraRare => new("Ultra Rare", "ULTRA", 0xB378F0, 4, 30, 120, 28),
            CardRarity.Legendary => new("Legendary", "LEGEND", 0xF5D07A, 5, 50, 220, 18),
            CardRarity.MythicRare => new("Mythic Rare", "MYTHIC", 0xFF7B54, 6, 100, 420, 9),
            CardRarity.SecretRare => new("Secret Rare", "SECRET", 0xF08CE8, 7, 200, 800, 3),
            _ => new("Legendary", "LEGEND", 0xF5D07A, 5, 50, 220, 18)
        };

        public static string Label(this CardRarity r) => r.Info().Label;
        public static string ShortLabel(this CardRarity r) => r.Info().ShortLabel;
        public static Color ToColor(this CardRarity r) => r.Info().Color;
        public static int Stars(this CardRarity r) => r.Info().Stars;
        public static int SalvageShards(this CardRarity r) => r.Info().SalvageShards;
        public static int CraftShards(this CardRarity r) => r.Info().CraftShards;
        public static int PackWeight(this CardRarity r) => r.Info().PackWeight;
    }
}
