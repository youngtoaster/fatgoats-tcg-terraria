using Terraria.ModLoader;

namespace FatGoatsTCG.Common.Systems
{
    public class FatGoatsKeybinds : ModSystem
    {
        public static ModKeybind OpenBinderKey { get; private set; }
        public static ModKeybind FlipOrRulesKey { get; private set; }
        public static ModKeybind ToggleCompanionKey { get; private set; }

        public override void Load()
        {
            OpenBinderKey = KeybindLoader.RegisterKeybind(Mod, "Open Collector's Vault Binder", "B");
            FlipOrRulesKey = KeybindLoader.RegisterKeybind(Mod, "Flip Card / Duel Rules", "R");
            ToggleCompanionKey = KeybindLoader.RegisterKeybind(Mod, "Summon / Recall World Companion", "G");
        }

        public override void Unload()
        {
            OpenBinderKey = null;
            FlipOrRulesKey = null;
            ToggleCompanionKey = null;
        }
    }
}
