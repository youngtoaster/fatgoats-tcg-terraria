using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace FatGoatsTCG.Common.Data
{
    /// <summary>
    /// Exact port of FatGoats Duel Rules 2.0 from Minecraft Forge v20.0.0.
    /// Deterministic rule engine shared by Duel UI, AI rival logic, and combat math.
    /// </summary>
    public static class DuelRules
    {
        public const int StartingLp = 4000;
        public const int MaxEnergy = 100;
        public const int StartEnergy = 50;
        public const int EnergyPerTurn = 25;
        public const int GuardEnergyBonus = 20;
        public const int SkillCost = 30;
        public const int SkillCooldown = 2;
        public const int MaxKos = 3;
        public const int OvertimeRound = 12;
        public const int WeatherShiftRounds = 4;

        public enum Weather
        {
            Clear,
            Solar,
            Monsoon,
            Eclipse,
            Bloom
        }

        public readonly record struct WeatherInfo(string Label, string Code, Color Color, string Summary);

        public readonly record struct SkillSpec(string Name, string Desc, Color Color);

        private static readonly Weather[] AllWeathers =
        {
            Weather.Clear, Weather.Solar, Weather.Monsoon, Weather.Eclipse, Weather.Bloom
        };

        public static WeatherInfo Info(this Weather w) => w switch
        {
            Weather.Clear => new("Clear Skies", "CLR", new Color(0x9B, 0xB6, 0xD8), "Neutral battlefield"),
            Weather.Solar => new("Solar Flare", "SOL", new Color(0xFF, 0x9C, 0x38), "Fire/Divine/Celestial +20% ATK · Water -10%"),
            Weather.Monsoon => new("Monsoon", "MON", new Color(0x4E, 0xC8, 0xFF), "Water/Lightning/Wind +20% ATK · Fire -15%"),
            Weather.Eclipse => new("Eclipse", "ECL", new Color(0xB8, 0x62, 0xFF), "Dark/Shadow/Chaos +20% ATK · Arcane +10 Energy"),
            Weather.Bloom => new("Verdant Bloom", "BLM", new Color(0x62, 0xE8, 0x7A), "Nature/Earth/Steel +150 Regen & +15% DEF"),
            _ => new("Clear Skies", "CLR", new Color(0x9B, 0xB6, 0xD8), "Neutral battlefield")
        };

        public static float AttackMult(this Weather w, CardElement el) => w switch
        {
            Weather.Solar => (el is CardElement.Fire or CardElement.Divine or CardElement.Celestial)
                ? 1.20f : (el == CardElement.Water ? 0.90f : 1.0f),
            Weather.Monsoon => (el is CardElement.Water or CardElement.Lightning or CardElement.Wind)
                ? 1.20f : (el == CardElement.Fire ? 0.85f : 1.0f),
            Weather.Eclipse => (el is CardElement.Dark or CardElement.Shadow or CardElement.Chaos)
                ? 1.20f : 1.0f,
            _ => 1.0f
        };

        public static float DefMult(this Weather w, CardElement el)
            => (w == Weather.Bloom && el is CardElement.Nature or CardElement.Earth or CardElement.Steel) ? 1.15f : 1.0f;

        public static int BonusEnergy(this Weather w, CardElement el)
            => (w == Weather.Eclipse && el == CardElement.Arcane) ? 10 : 0;

        public static int BonusRegen(this Weather w, CardElement el)
            => (w == Weather.Bloom && el is CardElement.Nature or CardElement.Earth or CardElement.Steel) ? 150 : 0;

        public static Weather WeatherForRound(int round)
            => AllWeathers[(Math.Max(0, round - 1) / WeatherShiftRounds) % AllWeathers.Length];

        public static int SummonCost(CardRarity rarity) => rarity switch
        {
            CardRarity.Rare => 0,
            CardRarity.UltraRare => 15,
            CardRarity.Legendary => 25,
            CardRarity.MythicRare => 40,
            CardRarity.SecretRare => 55,
            _ => 0
        };

        /// <summary>Anti-softlock guarantee: if you cannot afford any card in your roster, the cheapest costs 0.</summary>
        public static int EffectiveSummonCost(CardDefinition card, IReadOnlyList<CardDefinition> roster, int energy)
        {
            int baseCost = SummonCost(card.Rarity);
            if (energy >= baseCost) return baseCost;
            bool anyAffordable = false;
            int cheapest = int.MaxValue;
            foreach (CardDefinition c in roster)
            {
                int cost = SummonCost(c.Rarity);
                if (cost <= energy) anyAffordable = true;
                if (cost < cheapest) cheapest = cost;
            }
            return (!anyAffordable && baseCost == cheapest) ? 0 : baseCost;
        }

        public static SkillSpec SkillFor(CardElement el) => el switch
        {
            CardElement.Fire => new("Inferno Burst", "Strike + BURN (180/turn, 3t)", new Color(0xFF, 0x6B, 0x3A)),
            CardElement.Water => new("Tidal Mend", "+520 HP & cleanse debuffs", new Color(0x4D, 0xB8, 0xFF)),
            CardElement.Earth => new("Fortress Wall", "SHIELD 600 + DEF stance", new Color(0xC4, 0x9A, 0x5A)),
            CardElement.Wind => new("Gale Strike", "Pierce Guard + HASTE (2t)", new Color(0x8C, 0xE8, 0xB5)),
            CardElement.Lightning => new("Volt Shock", "Strike + 35% STUN chance", new Color(0xFF, 0xE0, 0x52)),
            CardElement.Nature => new("Bloom Restore", "+350 LP + REGEN (220/turn, 3t)", new Color(0x62, 0xD9, 0x6B)),
            CardElement.Dark => new("Shadow Siphon", "Drain 40% HP + CURSE (2t)", new Color(0xA4, 0x68, 0xE0)),
            CardElement.Shadow => new("Nightfall Fang", "Drain 40% HP + CURSE (2t)", new Color(0x7E, 0x8A, 0xB8)),
            CardElement.Arcane => new("Arcane Surge", "Strike + +40% ULT & +25% HYPE", new Color(0xC8, 0x7C, 0xFF)),
            CardElement.Divine => new("Sacred Aegis", "Cleanse + SHIELD 450 + +300 LP", new Color(0xFF, 0xF0, 0xA6)),
            CardElement.Celestial => new("Starlight Ward", "Cleanse + SHIELD 450 + +300 LP", new Color(0xFF, 0xD9, 0x66)),
            CardElement.Chaos => new("Wild Dice", "Random: 1.8x hit / Steal 30E / Debuff", new Color(0xFF, 0x5C, 0x8A)),
            CardElement.Steel => new("Iron Counter", "THORNS (40% reflect) + SHIELD 350", new Color(0xB8, 0xC4, 0xD4)),
            _ => new("Arcane Surge", "Strike + +40% ULT & +25% HYPE", new Color(0xC8, 0x7C, 0xFF))
        };

        public static bool HasSynergy(string prevTag, CardDefinition next)
            => !string.IsNullOrWhiteSpace(prevTag) && next != null && string.Equals(prevTag, next.Character, StringComparison.OrdinalIgnoreCase);

        public static int ComputeDamage(
            CardDefinition atkDef,
            CardDefinition defDef,
            Weather weather,
            bool atkSynergy,
            bool atkHaste,
            bool atkCurse,
            bool defGuarded,
            bool defStance,
            bool isUlt,
            bool hypeCrit,
            bool speedCrit,
            bool pierceGuard,
            int round,
            float rngRoll
        )
        {
            float mult = defDef != null ? atkDef.Element.MatchupAgainst(defDef.Element) : 1.0f;
            mult *= weather.AttackMult(atkDef.Element);
            if (atkSynergy) mult *= 1.15f;
            if (atkHaste) mult *= 1.20f;
            if (atkCurse) mult *= 0.80f;
            if (isUlt) mult *= 1.85f;
            if (hypeCrit) mult *= 1.25f;
            if (speedCrit) mult *= 1.20f;
            if (round >= OvertimeRound) mult *= 1.35f;

            float effDef = defDef != null ? defDef.Def * weather.DefMult(defDef.Element) : 0f;
            float defFactor = 1.0f - Math.Min(0.34f, effDef / 7200f);
            float guardMult = (defGuarded && !pierceGuard) ? 0.45f : 1.0f;
            float stanceMult = defStance ? 0.62f : 1.0f;

            float raw = atkDef.Atk * mult * defFactor * guardMult * stanceMult * (0.45f + 0.14f * rngRoll);
            return Math.Max(140, (int)MathF.Round(raw));
        }

        public static float DodgeChance(CardDefinition atkDef, CardDefinition defDef, bool defHaste)
        {
            if (atkDef == null || defDef == null) return 0f;
            int diff = defDef.Spd - atkDef.Spd;
            float b = diff > 0 ? Math.Min(0.18f, diff / 2800f) : 0f;
            if (defHaste) b += 0.10f;
            return Math.Min(0.24f, b);
        }

        public static bool IsSpeedCrit(CardDefinition atkDef, CardDefinition defDef)
            => atkDef != null && defDef != null && (atkDef.Spd - defDef.Spd) >= 300;
    }
}
