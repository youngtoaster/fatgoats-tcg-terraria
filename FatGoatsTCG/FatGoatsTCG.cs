using FatGoatsTCG.Common.Data;
using FatGoatsTCG.Content.Items.Cards;
using Terraria.ModLoader;

namespace FatGoatsTCG
{
    public class FatGoatsTCG : Mod
    {
        public static FatGoatsTCG Instance { get; private set; }

        public override void Load()
        {
            Instance = this;
            ModCards.EnsureLoaded();

            // Dynamically register all 48 unique FatGoats Trading Card items!
            foreach (CardDefinition def in ModCards.All)
            {
                AddContent(new TradingCardItem(def));
            }
        }

        public override void Unload()
        {
            Instance = null;
        }
    }
}
