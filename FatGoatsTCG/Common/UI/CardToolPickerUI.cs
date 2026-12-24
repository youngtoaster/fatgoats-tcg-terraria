using System;
using System.Collections.Generic;
using FatGoatsTCG.Common.Data;
using FatGoatsTCG.Common.Players;
using FatGoatsTCG.Common.Systems;
using FatGoatsTCG.Content.Items.Cards;
using FatGoatsTCG.Content.Items.Tools;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;
using Terraria.UI.Chat;

namespace FatGoatsTCG.Common.UI
{
    public class CardToolPickerUI : UIState
    {
        private CardToolMode _mode;
        private Item _toolItem;
        private UIPanel _root;
        private UIElement _listContainer;
        private UIText _title;
        private UIText _subtitle;

        public override void OnInitialize()
        {
            _root = new UIPanel();
            _root.Width.Set(560, 0f);
            _root.Height.Set(420, 0f);
            _root.HAlign = 0.5f;
            _root.VAlign = 0.5f;
            _root.BackgroundColor = new Color(16, 18, 30, 245);
            _root.BorderColor = new Color(245, 208, 122);
            Append(_root);

            _title = new UIText("Select a Card", 1.1f) { Top = new StyleDimension(10, 0), Left = new StyleDimension(16, 0) };
            _title.TextColor = new Color(245, 208, 122);
            _root.Append(_title);

            _subtitle = new UIText("", 0.85f) { Top = new StyleDimension(36, 0), Left = new StyleDimension(16, 0) };
            _subtitle.TextColor = Color.LightGray;
            _root.Append(_subtitle);

            UITextPanel<string> closeBtn = new("X", 0.85f)
            {
                Width = new StyleDimension(36, 0),
                Height = new StyleDimension(30, 0),
                Left = new StyleDimension(-44, 1f),
                Top = new StyleDimension(8, 0),
                BackgroundColor = new Color(90, 28, 36),
                BorderColor = new Color(240, 106, 106)
            };
            closeBtn.OnLeftClick += (_, _) => FatGoatsUISystem.Instance?.CloseAll();
            _root.Append(closeBtn);

            _listContainer = new UIElement
            {
                Top = new StyleDimension(66, 0),
                Left = new StyleDimension(12, 0),
                Width = new StyleDimension(-24, 1f),
                Height = new StyleDimension(-80, 1f)
            };
            _root.Append(_listContainer);
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            Main.LocalPlayer.mouseInterface = true;
        }

        public void Open(CardToolMode mode, Item toolItem)
        {
            _mode = mode;
            _toolItem = toolItem;
            if (_root == null) Activate();
            _listContainer.RemoveAllChildren();

            _title.SetText(mode switch
            {
                CardToolMode.StaffSocket => "Socket Card into Relic Staff",
                CardToolMode.GradeNormal => "PSA Slab Grading (1–10)",
                CardToolMode.GradeGolden => "Golden Master Slab (PSA 8–10)",
                CardToolMode.Restorer => "Card Minting Cream (+1 PSA Grade)",
                CardToolMode.FoilSpray => "Holographic Foil Spray",
                CardToolMode.Sleeve => "Card Protector Sleeve (Min PSA 5)",
                CardToolMode.Cracker => "Card Cracker (De-Slab to Raw)",
                CardToolMode.Duplicator => "Card Duplicator (Exact Clone)",
                CardToolMode.FoilChamber => "Foil Infusion Chamber (120◆ · 80%)",
                CardToolMode.Prestige => "Prismatic Prestige Shrine (150◆)",
                _ => "Select a Card"
            });

            _subtitle.SetText(mode == CardToolMode.FoilChamber ? "Cards are safely returned on fizzle."
                : mode == CardToolMode.Prestige ? "Ascends a card to Prismatic ★1–★3 (+20% Relic Staff DMG/★)!"
                : "Click a card from your inventory:");

            Player p = Main.LocalPlayer;
            int row = 0;
            for (int i = 0; i < p.inventory.Length; i++)
            {
                Item slotItem = p.inventory[i];
                if (!CardHelper.IsCard(slotItem)) continue;
                TradingCardItem card = CardHelper.AsCard(slotItem);
                if (!IsEligible(card)) continue;
                if (row >= 7) break;

                int capturedIdx = i;
                string badge = card.Grade > 0 ? $" [PSA {card.Grade}]" : (card.Sleeve > 0 ? " [SLEEVED]" : "");
                string foil = card.Foil ? " ✦FOIL" : "";
                string prest = card.Prestige > 0 ? $" ★{card.Prestige}" : "";
                UITextPanel<string> btn = new($"{card.Def.Name}{prest}{foil}{badge}  (x{slotItem.stack})", 0.8f)
                {
                    Width = new StyleDimension(0, 1f),
                    Height = new StyleDimension(38, 0),
                    Top = new StyleDimension(row * 44, 0),
                    BackgroundColor = new Color(28, 32, 52),
                    BorderColor = card.Def.Rarity.ToColor()
                };
                btn.OnLeftClick += (_, _) => ApplyToSlot(capturedIdx);
                _listContainer.Append(btn);
                row++;
            }

            if (row == 0)
            {
                _listContainer.Append(new UIText("No eligible cards in your inventory!", 0.95f)
                {
                    HAlign = 0.5f,
                    VAlign = 0.4f,
                    TextColor = Color.OrangeRed
                });
            }
        }

        private bool IsEligible(TradingCardItem c) => _mode switch
        {
            CardToolMode.GradeNormal or CardToolMode.GradeGolden => c.Grade == 0,
            CardToolMode.Restorer => c.Grade is > 0 and < 10,
            CardToolMode.FoilSpray or CardToolMode.FoilChamber => !c.Foil,
            CardToolMode.Sleeve => c.Grade == 0 && c.Sleeve == 0,
            CardToolMode.Cracker => c.Grade > 0,
            CardToolMode.Prestige => c.Prestige < 3,
            _ => true
        };

        private void ApplyToSlot(int invIndex)
        {
            Player p = Main.LocalPlayer;
            FatGoatsPlayer fg = p.GetModPlayer<FatGoatsPlayer>();
            Item target = p.inventory[invIndex];
            if (!CardHelper.IsCard(target)) { FatGoatsUISystem.Instance?.CloseAll(); return; }
            TradingCardItem c = CardHelper.AsCard(target);

            bool consumeTool = false;
            switch (_mode)
            {
                case CardToolMode.StaffSocket:
                    if (_toolItem?.ModItem is RelicStaffItem staff)
                    {
                        staff.Socket(c.Def, c.Foil, c.Grade, c.Prestige);
                        SoundEngine.PlaySound(SoundID.Item29, p.position);
                        Main.NewText($"✦ Socketed {c.Def.Name} into Elemental Relic Staff!", c.Def.Element.ToColor());
                    }
                    break;
                case CardToolMode.GradeNormal:
                case CardToolMode.GradeGolden:
                    int minGrade = _mode == CardToolMode.GradeGolden ? 8 : (c.Sleeve > 0 ? 5 : 1);
                    int rolled = Main.rand.Next(minGrade, 11);
                    SplitAndModify(p, target, copy => copy.Grade = rolled);
                    consumeTool = true;
                    SoundEngine.PlaySound(SoundID.Item4, p.position);
                    Main.NewText($"✦ Graded {c.Def.Name}: PSA {rolled} ({CardHelper.GradeLabel(rolled)})!", CardHelper.GradeColor(rolled));
                    break;
                case CardToolMode.Restorer:
                    SplitAndModify(p, target, copy => copy.Grade = Math.Min(10, copy.Grade + 1));
                    consumeTool = true;
                    SoundEngine.PlaySound(SoundID.Item4, p.position);
                    Main.NewText($"✦ Restored {c.Def.Name} to PSA {Math.Min(10, c.Grade + 1)}!", Color.LightGreen);
                    break;
                case CardToolMode.FoilSpray:
                    SplitAndModify(p, target, copy => copy.Foil = true);
                    fg.SetFoil(c.Def.Id);
                    consumeTool = true;
                    SoundEngine.PlaySound(SoundID.Item29, p.position);
                    Main.NewText($"✦ Sprayed holographic FOIL onto {c.Def.Name}!", new Color(240, 140, 232));
                    break;
                case CardToolMode.FoilChamber:
                    if (fg.Shards < 120) { Main.NewText("Need 120◆ Shards for Foil Infusion!", Color.OrangeRed); return; }
                    fg.AddShards(-120);
                    if (Main.rand.NextDouble() < 0.80)
                    {
                        SplitAndModify(p, target, copy => copy.Foil = true);
                        fg.SetFoil(c.Def.Id);
                        SoundEngine.PlaySound(SoundID.Item29, p.position);
                        Main.NewText($"✦ Foil Infusion SUCCESS on {c.Def.Name}!", new Color(240, 140, 232));
                    }
                    else
                    {
                        Main.NewText("Foil Chamber fizzled — your card is completely safe!", Color.Yellow);
                    }
                    break;
                case CardToolMode.Sleeve:
                    int slv = 1 + Main.rand.Next(4);
                    SplitAndModify(p, target, copy => copy.Sleeve = slv);
                    consumeTool = true;
                    SoundEngine.PlaySound(SoundID.Item1, p.position);
                    Main.NewText($"✦ Wrapped {c.Def.Name} in a {CardHelper.SleeveName(slv)}! (Min PSA 5)", CardHelper.SleeveColor(slv));
                    break;
                case CardToolMode.Cracker:
                    SplitAndModify(p, target, copy => copy.Grade = 0);
                    consumeTool = true;
                    SoundEngine.PlaySound(SoundID.Shatter, p.position);
                    Main.NewText($"✦ Cracked slab! {c.Def.Name} returned to Raw condition.", Color.Gold);
                    break;
                case CardToolMode.Duplicator:
                    CardHelper.GiveCardOrDrop(p, c.Def, c.Foil, c.Grade, c.Sleeve, c.Prestige);
                    consumeTool = true;
                    SoundEngine.PlaySound(SoundID.Item4, p.position);
                    Main.NewText($"✦ Duplicated exact copy of {c.Def.Name}!", Color.Gold);
                    break;
                case CardToolMode.Prestige:
                    if (fg.Shards < 150) { Main.NewText("Need 150◆ Shards for Prestige Ascension!", Color.OrangeRed); return; }
                    fg.AddShards(-150);
                    int next = Math.Min(3, c.Prestige + 1);
                    SplitAndModify(p, target, copy => copy.Prestige = next);
                    SoundEngine.PlaySound(SoundID.Item122, p.position);
                    Main.NewText($"✦ PRISMATIC ASCENSION! {c.Def.Name} is now ★{next}!", new Color(240, 140, 255));
                    break;
            }

            if (consumeTool && _toolItem != null && !_toolItem.IsAir)
            {
                _toolItem.stack--;
                if (_toolItem.stack <= 0) _toolItem.TurnToAir();
            }

            FatGoatsUISystem.Instance?.CloseAll();
        }

        private static void SplitAndModify(Player p, Item stack, Action<TradingCardItem> modify)
        {
            TradingCardItem src = CardHelper.AsCard(stack);
            if (stack.stack == 1)
            {
                modify(src);
                return;
            }
            stack.stack--;
            Item single = CardHelper.CreateCardStack(src.Def, src.Foil, src.Grade, src.Sleeve, src.Prestige);
            modify(CardHelper.AsCard(single));
            p.QuickSpawnItem(p.GetSource_GiftOrReward(), single, 1);
        }
    }
}
