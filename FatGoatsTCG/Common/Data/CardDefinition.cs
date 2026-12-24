using Microsoft.Xna.Framework;

namespace FatGoatsTCG.Common.Data
{
    public sealed record CardDefinition(
        int Index,
        string Id,
        string Name,
        string Title,
        string Character,
        string Type,
        CardRarity Rarity,
        CardElement Element,
        int Hp,
        int Atk,
        int Def,
        int Spd,
        uint AccentRgb,
        string Quote,
        string Lore,
        string Ability,
        string QuestId,
        string QuestDesc,
        string QuestHint,
        int[] QuestItemIds
    )
    {
        public string FrontTexturePath => $"FatGoatsTCG/Assets/Cards/{Id}";
        public const string BackTexturePath = "FatGoatsTCG/Assets/Cards/card_back";
        public const string FoilTexturePath = "FatGoatsTCG/Assets/Cards/foil_overlay";
        public string ItemName => $"Card_{Id}";
        public int PowerScore => Hp + Atk + Def + Spd;
        public Color AccentColor => new((int)((AccentRgb >> 16) & 0xFF), (int)((AccentRgb >> 8) & 0xFF), (int)(AccentRgb & 0xFF));
    }
}
