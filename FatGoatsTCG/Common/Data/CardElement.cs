using Microsoft.Xna.Framework;

namespace FatGoatsTCG.Common.Data
{
    public enum CardElement
    {
        Fire,
        Water,
        Earth,
        Wind,
        Lightning,
        Nature,
        Dark,
        Shadow,
        Arcane,
        Divine,
        Celestial,
        Chaos,
        Steel
    }

    public readonly record struct ElementInfo(string Label, string Code, uint Rgb)
    {
        public Color Color => new((int)((Rgb >> 16) & 0xFF), (int)((Rgb >> 8) & 0xFF), (int)(Rgb & 0xFF));
    }

    public static class CardElementExt
    {
        public static ElementInfo Info(this CardElement el) => el switch
        {
            CardElement.Fire => new("Fire", "FIR", 0xFF6B4A),
            CardElement.Water => new("Water", "WTR", 0x4DB8FF),
            CardElement.Earth => new("Earth", "ERT", 0xC49A5A),
            CardElement.Wind => new("Wind", "WND", 0x8CE8B5),
            CardElement.Lightning => new("Lightning", "LTG", 0xFFE052),
            CardElement.Nature => new("Nature", "NAT", 0x62D96B),
            CardElement.Dark => new("Dark", "DRK", 0xA468E0),
            CardElement.Shadow => new("Shadow", "SHD", 0x6D789C),
            CardElement.Arcane => new("Arcane", "ARC", 0xC87CFF),
            CardElement.Divine => new("Divine", "DIV", 0xFFF0A6),
            CardElement.Celestial => new("Celestial", "CEL", 0xFFD966),
            CardElement.Chaos => new("Chaos", "CHS", 0xFF5C8A),
            CardElement.Steel => new("Steel", "STL", 0xB8C4D4),
            _ => new("Arcane", "ARC", 0xC87CFF)
        };

        public static string Label(this CardElement e) => e.Info().Label;
        public static string Code(this CardElement e) => e.Info().Code;
        public static Color ToColor(this CardElement e) => e.Info().Color;

        /// <summary>
        /// Tactical affinity multiplier when attacker strikes defender.
        /// 1.35f (Super Effective), 0.78f (Resisted), or 1.0f (Neutral).
        /// </summary>
        public static float MatchupAgainst(this CardElement attacker, CardElement defender)
        {
            if (attacker == defender) return 1.0f;
            return attacker switch
            {
                CardElement.Fire => (defender is CardElement.Nature or CardElement.Earth) ? 1.35f : (defender == CardElement.Water ? 0.78f : 1.0f),
                CardElement.Water => (defender is CardElement.Fire or CardElement.Earth) ? 1.35f : (defender is CardElement.Lightning or CardElement.Nature ? 0.78f : 1.0f),
                CardElement.Nature => (defender is CardElement.Water or CardElement.Earth) ? 1.35f : (defender is CardElement.Fire or CardElement.Wind ? 0.78f : 1.0f),
                CardElement.Earth => (defender is CardElement.Lightning or CardElement.Fire) ? 1.35f : (defender is CardElement.Water or CardElement.Nature ? 0.78f : 1.0f),
                CardElement.Lightning => (defender is CardElement.Water or CardElement.Wind) ? 1.35f : (defender == CardElement.Earth ? 0.78f : 1.0f),
                CardElement.Wind => (defender is CardElement.Nature or CardElement.Earth) ? 1.35f : (defender == CardElement.Lightning ? 0.78f : 1.0f),
                CardElement.Dark or CardElement.Shadow => (defender is CardElement.Arcane or CardElement.Divine) ? 1.35f : (defender == CardElement.Celestial ? 0.78f : 1.0f),
                CardElement.Divine or CardElement.Celestial => (defender is CardElement.Dark or CardElement.Shadow or CardElement.Chaos) ? 1.35f : 1.0f,
                CardElement.Arcane => (defender is CardElement.Chaos or CardElement.Wind) ? 1.35f : (defender == CardElement.Shadow ? 0.78f : 1.0f),
                CardElement.Chaos => (defender is CardElement.Divine or CardElement.Earth) ? 1.35f : (defender == CardElement.Celestial ? 0.78f : 1.0f),
                CardElement.Steel => (defender is CardElement.Nature or CardElement.Earth or CardElement.Wind) ? 1.35f : ((defender is CardElement.Fire or CardElement.Lightning) ? 0.78f : 1.0f),
                _ => 1.0f
            };
        }
    }
}
