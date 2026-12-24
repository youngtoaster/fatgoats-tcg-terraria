using System;
using FatGoatsTCG.Common.Data;
using FatGoatsTCG.Common.Players;
using FatGoatsTCG.Common.Systems;
using FatGoatsTCG.Content.Items.Cards;
using FatGoatsTCG.Content.Items.Packs;
using FatGoatsTCG.Content.Items.Tools;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace FatGoatsTCG.Common.UI
{
    public class MerchantUI : UIState
    {
        private UIPanel _root;
        private UIText _shardText;
        private UIElement _content;

        public override void OnInitialize()
        {
            _root = new UIPanel
            {
                Width = new StyleDimension(660, 0),
                Height = new StyleDimension(460, 0),
                HAlign = 0.5f,
                VAlign = 0.5f,
                BackgroundColor = new Color(16, 18, 30, 246),
                BorderColor = new Color(245, 208, 122)
            };
            Append(_root);

            UIText header = new("✦ CARD MERCHANT · SHARD EXCHANGE ✦", 1.15f)
            {
                Top = new StyleDimension(12, 0),
                Left = new StyleDimension(18, 0),
                TextColor = new Color(245, 208, 122)
            };
            _root.Append(header);

            _shardText = new UIText("Shards: 0◆", 0.95f)
            {
                Top = new StyleDimension(40, 0),
                Left = new StyleDimension(18, 0),
                TextColor = Color.Aqua
            };
            _root.Append(_shardText);

            UITextPanel<string> closeBtn = new("X", 0.85f)
            {
                Width = new StyleDimension(36, 0),
                Height = new StyleDimension(30, 0),
                Left = new StyleDimension(-46, 1f),
                Top = new StyleDimension(10, 0),
                BackgroundColor = new Color(90, 28, 36),
                BorderColor = new Color(240, 106, 106)
            };
            closeBtn.OnLeftClick += (_, _) => FatGoatsUISystem.Instance?.CloseAll();
            _root.Append(closeBtn);

            _content = new UIElement
            {
                Top = new StyleDimension(70, 0),
                Left = new StyleDimension(14, 0),
                Width = new StyleDimension(-28, 1f),
                Height = new StyleDimension(-84, 1f)
            };
            _root.Append(_content);
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            Main.LocalPlayer.mouseInterface = true;
        }

        public void Refresh()
        {
            if (_root == null) Activate();
            _content.RemoveAllChildren();
            FatGoatsPlayer fg = Main.LocalPlayer.GetModPlayer<FatGoatsPlayer>();
            _shardText.SetText($"Goat Shards: {fg.Shards}◆");

            // Left column: Buy with Shards
            UIText buyHdr = new("BUY SUPPLIES", 0.9f) { Left = new StyleDimension(6, 0), Top = new StyleDimension(0, 0), TextColor = Color.Gold };
            _content.Append(buyHdr);

            var offers = new (string Label, int Cost, Func<int> ItemType)[]
            {
                ("Booster Pack (3 Cards)", 75, ModContent.ItemType<BoosterPackItem>),
                ("Chaos Pack (Pre-Graded)", 150, ModContent.ItemType<ChaosPackItem>),
                ("Celestial God Pack", 400, ModContent.ItemType<GodPackItem>),
                ("Grading Slab (PSA 1–10)", 35, ModContent.ItemType<CardSlabItem>),
                ("Golden Master Slab (8–10)", 180, ModContent.ItemType<GoldenSlabItem>),
                ("Foil Spray", 140, ModContent.ItemType<FoilSprayItem>),
                ("Card Minting Cream (+1)", 65, ModContent.ItemType<CardRestorerItem>),
                ("Airdrop Flare", 220, ModContent.ItemType<AirdropFlareItem>)
            };

            for (int i = 0; i < offers.Length; i++)
            {
                var offer = offers[i];
                UITextPanel<string> btn = new($"{offer.Label}  —  {offer.Cost}◆", 0.78f)
                {
                    Width = new StyleDimension(300, 0),
                    Height = new StyleDimension(36, 0),
                    Left = new StyleDimension(0, 0),
                    Top = new StyleDimension(26 + i * 42, 0),
                    BackgroundColor = fg.Shards >= offer.Cost ? new Color(28, 38, 60) : new Color(28, 24, 30),
                    BorderColor = fg.Shards >= offer.Cost ? new Color(98, 214, 245) : Color.DarkGray
                };
                btn.OnLeftClick += (_, _) =>
                {
                    Player p = Main.LocalPlayer;
                    FatGoatsPlayer pl = p.GetModPlayer<FatGoatsPlayer>();
                    if (pl.Shards < offer.Cost) { Main.NewText($"Need {offer.Cost}◆ Shards!", Color.OrangeRed); return; }
                    pl.AddShards(-offer.Cost);
                    p.QuickSpawnItem(p.GetSource_GiftOrReward(), offer.ItemType(), 1);
                    SoundEngine.PlaySound(SoundID.Coins, p.position);
                    Refresh();
                };
                _content.Append(btn);
            }

            // Right column: Sell/Salvage held cards for Shards
            UIText sellHdr = new("SELL INVENTORY CARDS", 0.9f) { Left = new StyleDimension(322, 0), Top = new StyleDimension(0, 0), TextColor = Color.LightGreen };
            _content.Append(sellHdr);

            int row = 0;
            Player player = Main.LocalPlayer;
            for (int i = 0; i < player.inventory.Length && row < 8; i++)
            {
                Item it = player.inventory[i];
                if (!CardHelper.IsCard(it)) continue;
                TradingCardItem card = CardHelper.AsCard(it);
                int val = card.Def.Rarity.SalvageShards() * (card.Foil ? 2 : 1) + (card.Grade * 5);
                int slot = i;
                UITextPanel<string> btn = new($"{card.Def.Name}  →  +{val}◆", 0.74f)
                {
                    Width = new StyleDimension(302, 0),
                    Height = new StyleDimension(36, 0),
                    Left = new StyleDimension(322, 0),
                    Top = new StyleDimension(26 + row * 42, 0),
                    BackgroundColor = new Color(26, 44, 34),
                    BorderColor = card.Def.Rarity.ToColor()
                };
                btn.OnLeftClick += (_, _) =>
                {
                    Item target = player.inventory[slot];
                    if (!CardHelper.IsCard(target)) return;
                    target.stack--;
                    if (target.stack <= 0) target.TurnToAir();
                    player.GetModPlayer<FatGoatsPlayer>().AddShards(val);
                    SoundEngine.PlaySound(SoundID.Coins, player.position);
                    Refresh();
                };
                _content.Append(btn);
                row++;
            }

            if (row == 0)
            {
                _content.Append(new UIText("No cards in inventory to sell.", 0.8f)
                {
                    Left = new StyleDimension(328, 0),
                    Top = new StyleDimension(64, 0),
                    TextColor = Color.Gray
                });
            }
        }
    }
}
