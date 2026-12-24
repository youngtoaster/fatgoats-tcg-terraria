using System.Collections.Generic;
using FatGoatsTCG.Common.UI;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace FatGoatsTCG.Common.Systems
{
    public enum CardToolMode
    {
        StaffSocket,
        GradeNormal,
        GradeGolden,
        Restorer,
        FoilSpray,
        Sleeve,
        Cracker,
        Duplicator,
        FoilChamber,
        Prestige
    }

    public class FatGoatsUISystem : ModSystem
    {
        public static FatGoatsUISystem Instance { get; private set; }

        private UserInterface _ui;
        private BinderUI _binder;
        private DuelUI _duel;
        private CardToolPickerUI _picker;
        private MerchantUI _merchant;

        public bool IsDuelOpen => _ui?.CurrentState == _duel && _duel != null;

        public override void Load()
        {
            Instance = this;
            if (!Main.dedServ)
            {
                _ui = new UserInterface();
                _binder = new BinderUI();
                _duel = new DuelUI();
                _picker = new CardToolPickerUI();
                _merchant = new MerchantUI();
            }
        }

        public override void Unload()
        {
            Instance = null;
            _ui = null;
            _binder = null;
            _duel = null;
            _picker = null;
            _merchant = null;
        }

        public void CloseAll()
        {
            _ui?.SetState(null);
            if (Main.LocalPlayer != null)
            {
                Main.LocalPlayer.GetModPlayer<Players.FatGoatsPlayer>().InTableDuel = false;
            }
        }

        public void ToggleBinder()
        {
            if (_ui == null) return;
            if (_ui.CurrentState == _binder) CloseAll();
            else { _binder.Refresh(); _ui.SetState(_binder); }
        }

        public void ToggleDuel()
        {
            if (_ui == null) return;
            if (_ui.CurrentState == _duel) CloseAll();
            else { _duel.OpenLobby(); _ui.SetState(_duel); }
        }

        public void ToggleDuelRules()
        {
            if (IsDuelOpen) _duel.ToggleRulesOverlay();
        }

        public void OpenToolPicker(CardToolMode mode, Item toolItem)
        {
            if (_ui == null) return;
            _picker.Open(mode, toolItem);
            _ui.SetState(_picker);
        }

        public void ToggleMerchant()
        {
            if (_ui == null) return;
            if (_ui.CurrentState == _merchant) CloseAll();
            else { _merchant.Refresh(); _ui.SetState(_merchant); }
        }

        public override void UpdateUI(GameTime gameTime)
        {
            if (_ui?.CurrentState != null)
            {
                _ui.Update(gameTime);
                if (Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Escape))
                {
                    CloseAll();
                }
            }
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int mouseIdx = layers.FindIndex(l => l.Name.Equals("Vanilla: Mouse Text"));
            if (mouseIdx != -1)
            {
                layers.Insert(mouseIdx, new LegacyGameInterfaceLayer(
                    "FatGoatsTCG: UI",
                    () =>
                    {
                        if (_ui?.CurrentState != null)
                        {
                            _ui.Draw(Main.spriteBatch, new GameTime());
                        }
                        return true;
                    },
                    InterfaceScaleType.UI));
            }
        }
    }
}
