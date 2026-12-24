using System;
using System.Collections.Generic;
using System.Linq;
using FatGoatsTCG.Common.Data;
using FatGoatsTCG.Common.Players;
using FatGoatsTCG.Common.Systems;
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
    public class BinderUI : UIState
    {
        private enum FilterMode { All, Unlocked, Missing, Foil, Squad }

        private FilterMode _filter = FilterMode.All;
        private int _page;
        private const int PerPage = 12; // 4 x 3
        private CardDefinition _selected;
        private List<CardDefinition> _filtered = new();

        private UIPanel _root;
        private Rectangle _panelRect;
        private List<(Rectangle Rect, CardDefinition Card)> _cardSlots = new();
        private Dictionary<string, Rectangle> _buttons = new();
        private int _prevMouseDown;

        public override void OnInitialize()
        {
            _root = new UIPanel
            {
                Width = new StyleDimension(920, 0),
                Height = new StyleDimension(560, 0),
                HAlign = 0.5f,
                VAlign = 0.5f,
                BackgroundColor = new Color(13, 15, 24, 248),
                BorderColor = new Color(245, 208, 122)
            };
            Append(_root);
            Refresh();
        }

        public void Refresh()
        {
            ModCards.EnsureLoaded();
            FatGoatsPlayer fg = Main.LocalPlayer?.GetModPlayer<FatGoatsPlayer>();
            if (fg == null) return;

            _filtered = ModCards.All.Where(c => _filter switch
            {
                FilterMode.Unlocked => fg.IsUnlocked(c.Id),
                FilterMode.Missing => !fg.IsUnlocked(c.Id),
                FilterMode.Foil => fg.IsFoil(c.Id),
                FilterMode.Squad => fg.Squad.Contains(c.Id),
                _ => true
            }).ToList();

            int maxPage = Math.Max(0, (_filtered.Count - 1) / PerPage);
            _page = Math.Clamp(_page, 0, maxPage);
            if (_selected == null || !_filtered.Contains(_selected))
                _selected = _filtered.FirstOrDefault() ?? ModCards.All.FirstOrDefault();
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            Main.LocalPlayer.mouseInterface = true;

            bool click = Main.mouseLeft && _prevMouseDown == 0;
            _prevMouseDown = Main.mouseLeft ? 1 : 0;
            if (!click) return;

            Point mp = Main.MouseScreen.ToPoint();
            foreach (var (rect, card) in _cardSlots)
            {
                if (rect.Contains(mp))
                {
                    _selected = card;
                    SoundEngine.PlaySound(SoundID.MenuTick);
                    return;
                }
            }

            FatGoatsPlayer fg = Main.LocalPlayer.GetModPlayer<FatGoatsPlayer>();
            foreach (var kv in _buttons)
            {
                if (!kv.Value.Contains(mp)) continue;
                SoundEngine.PlaySound(SoundID.MenuTick);
                switch (kv.Key)
                {
                    case "close": FatGoatsUISystem.Instance?.CloseAll(); return;
                    case "prev": _page = Math.Max(0, _page - 1); return;
                    case "next": _page = Math.Min(Math.Max(0, (_filtered.Count - 1) / PerPage), _page + 1); return;
                    case "f_all": _filter = FilterMode.All; _page = 0; Refresh(); return;
                    case "f_unlocked": _filter = FilterMode.Unlocked; _page = 0; Refresh(); return;
                    case "f_missing": _filter = FilterMode.Missing; _page = 0; Refresh(); return;
                    case "f_foil": _filter = FilterMode.Foil; _page = 0; Refresh(); return;
                    case "f_squad": _filter = FilterMode.Squad; _page = 0; Refresh(); return;
                    case "squad":
                        if (_selected != null && fg.IsUnlocked(_selected.Id))
                        {
                            fg.ToggleSquad(_selected.Id);
                            Refresh();
                        }
                        return;
                    case "companion":
                        if (_selected != null && fg.IsUnlocked(_selected.Id))
                        {
                            fg.ToggleCompanion(_selected, fg.IsFoil(_selected.Id));
                        }
                        return;
                    case "craft":
                        if (_selected != null)
                        {
                            int cost = _selected.Rarity.CraftShards();
                            if (fg.Shards < cost) { Main.NewText($"Need {cost}◆ Shards to forge {_selected.Name}!", Color.OrangeRed); return; }
                            fg.AddShards(-cost);
                            fg.Unlock(_selected.Id);
                            CardHelper.GiveCardOrDrop(Main.LocalPlayer, _selected, false, 0);
                            SoundEngine.PlaySound(SoundID.Item4);
                            Main.NewText($"✦ Forged {_selected.Name} for {cost}◆ Shards!", _selected.Rarity.ToColor());
                            Refresh();
                        }
                        return;
                }
            }
        }

        protected override void DrawSelf(SpriteBatch sb)
        {
            base.DrawSelf(sb);
            if (_root == null) return;

            CalculatedStyle dims = _root.GetDimensions();
            _panelRect = new((int)dims.X, (int)dims.Y, (int)dims.Width, (int)dims.Height);
            _cardSlots.Clear();
            _buttons.Clear();

            Texture2D px = Terraria.GameContent.TextureAssets.MagicPixel.Value;
            var font = Terraria.GameContent.FontAssets.MouseText.Value;
            FatGoatsPlayer fg = Main.LocalPlayer.GetModPlayer<FatGoatsPlayer>();

            // Header
            DrawText(sb, font, "COLLECTOR'S VAULT BINDER", new Vector2(_panelRect.X + 20, _panelRect.Y + 14), new Color(245, 208, 122), 1.1f);
            DrawText(sb, font, $"{fg.Unlocked.Count}/{ModCards.All.Count} Collected  ·  {fg.Shards}◆ Shards  ·  W/L {fg.DuelsWon}/{fg.DuelsLost}",
                new Vector2(_panelRect.X + 335, _panelRect.Y + 18), Color.Aqua, 0.85f);

            Rectangle closeRect = new(_panelRect.Right - 46, _panelRect.Y + 12, 34, 28);
            DrawBtn(sb, px, font, closeRect, "X", new Color(90, 28, 36), new Color(240, 106, 106), Color.White);
            _buttons["close"] = closeRect;

            // Filter tabs
            (string key, string label, FilterMode mode)[] tabs =
            {
                ("f_all", "ALL", FilterMode.All),
                ("f_unlocked", "OWNED", FilterMode.Unlocked),
                ("f_missing", "MISSING", FilterMode.Missing),
                ("f_foil", "FOIL", FilterMode.Foil),
                ("f_squad", $"SQUAD ({fg.Squad.Count}/3)", FilterMode.Squad)
            };
            int tx = _panelRect.X + 20;
            foreach (var (key, label, mode) in tabs)
            {
                Rectangle r = new(tx, _panelRect.Y + 48, mode == FilterMode.Squad ? 112 : 84, 26);
                bool active = _filter == mode;
                DrawBtn(sb, px, font, r, label, active ? new Color(56, 46, 20) : new Color(24, 28, 44),
                    active ? new Color(245, 208, 122) : new Color(70, 78, 108), active ? Color.Gold : Color.LightGray, 0.72f);
                _buttons[key] = r;
                tx += r.Width + 8;
            }

            // Card Grid (4 x 3) on the left
            int gx0 = _panelRect.X + 20;
            int gy0 = _panelRect.Y + 86;
            int cw = 108;
            int ch = 138;
            int gap = 10;

            int start = _page * PerPage;
            for (int i = 0; i < PerPage && start + i < _filtered.Count; i++)
            {
                CardDefinition c = _filtered[start + i];
                int col = i % 4;
                int row = i / 4;
                Rectangle rect = new(gx0 + col * (cw + gap), gy0 + row * (ch + gap), cw, ch);
                bool unlocked = fg.IsUnlocked(c.Id);
                bool selected = _selected?.Id == c.Id;

                sb.Draw(px, new Rectangle(rect.X - 2, rect.Y - 2, rect.Width + 4, rect.Height + 4),
                    selected ? Color.Gold : (unlocked ? c.Rarity.ToColor() : new Color(55, 58, 72)));

                Texture2D tex = ModContent.Request<Texture2D>(unlocked ? c.FrontTexturePath : CardDefinition.BackTexturePath, AssetRequestMode.ImmediateLoad).Value;
                sb.Draw(tex, rect, unlocked ? Color.White : new Color(110, 110, 130, 190));

                if (unlocked && fg.IsFoil(c.Id))
                {
                    Color sheen = Main.hslToRgb((Main.GlobalTimeWrappedHourly * 0.7f + c.Index * 0.1f) % 1f, 0.9f, 0.72f);
                    sb.Draw(px, rect, sheen * 0.2f);
                    DrawText(sb, font, "✦", new Vector2(rect.Right - 18, rect.Y + 4), Color.Magenta, 0.8f);
                }
                if (fg.Squad.Contains(c.Id))
                {
                    sb.Draw(px, new Rectangle(rect.X, rect.Bottom - 16, rect.Width, 16), new Color(16, 20, 32, 220));
                    DrawText(sb, font, "SQUAD", new Vector2(rect.X + 32, rect.Bottom - 15), Color.Gold, 0.62f);
                }
                _cardSlots.Add((rect, c));
            }

            // Pagination
            int maxPage = Math.Max(0, (_filtered.Count - 1) / PerPage);
            Rectangle prevR = new(_panelRect.X + 20, _panelRect.Bottom - 40, 80, 26);
            Rectangle nextR = new(_panelRect.X + 394, _panelRect.Bottom - 40, 80, 26);
            DrawBtn(sb, px, font, prevR, "< PREV", new Color(24, 28, 44), new Color(98, 214, 245), Color.White, 0.72f);
            DrawBtn(sb, px, font, nextR, "NEXT >", new Color(24, 28, 44), new Color(98, 214, 245), Color.White, 0.72f);
            DrawText(sb, font, $"Page {_page + 1}/{maxPage + 1}", new Vector2(_panelRect.X + 215, _panelRect.Bottom - 36), Color.Silver, 0.8f);
            _buttons["prev"] = prevR;
            _buttons["next"] = nextR;

            // Right Inspector Panel
            int ix = _panelRect.X + 506;
            int iy = _panelRect.Y + 86;
            int iw = _panelRect.Right - ix - 20;
            sb.Draw(px, new Rectangle(ix, iy, iw, _panelRect.Bottom - iy - 16), new Color(20, 23, 36, 235));
            DrawBorder(sb, px, new Rectangle(ix, iy, iw, _panelRect.Bottom - iy - 16), _selected?.Rarity.ToColor() ?? Color.Gold, 2);

            if (_selected == null) return;
            bool isOwned = fg.IsUnlocked(_selected.Id);
            Texture2D selTex = ModContent.Request<Texture2D>(isOwned ? _selected.FrontTexturePath : CardDefinition.BackTexturePath, AssetRequestMode.ImmediateLoad).Value;
            Rectangle artRect = new(ix + 14, iy + 14, 152, 203);
            sb.Draw(px, new Rectangle(artRect.X - 3, artRect.Y - 3, artRect.Width + 6, artRect.Height + 6), _selected.Rarity.ToColor());
            sb.Draw(selTex, artRect, isOwned ? Color.White : new Color(130, 130, 150));

            int infoX = ix + 180;
            DrawText(sb, font, _selected.Name, new Vector2(infoX, iy + 16), _selected.Rarity.ToColor(), 0.92f);
            DrawText(sb, font, $"{_selected.Rarity.Label()} · {_selected.Element.Label()}", new Vector2(infoX, iy + 40), _selected.Element.ToColor(), 0.78f);
            DrawText(sb, font, $"HP:  {_selected.Hp}", new Vector2(infoX, iy + 72), Color.LightGreen, 0.8f);
            DrawText(sb, font, $"ATK: {_selected.Atk}", new Vector2(infoX, iy + 94), new Color(255, 130, 96), 0.8f);
            DrawText(sb, font, $"DEF: {_selected.Def}", new Vector2(infoX, iy + 116), Color.LightSkyBlue, 0.8f);
            DrawText(sb, font, $"SPD: {_selected.Spd}", new Vector2(infoX, iy + 138), Color.Gold, 0.8f);
            DrawText(sb, font, $"Tag: {_selected.Character}", new Vector2(infoX, iy + 166), Color.Silver, 0.74f);
            var skill = DuelRules.SkillFor(_selected.Element);
            DrawText(sb, font, $"Skill: {skill.Name}", new Vector2(infoX, iy + 188), skill.Color, 0.74f);

            int textY = iy + 230;
            DrawText(sb, font, $"\"{_selected.Quote}\"", new Vector2(ix + 14, textY), Color.LightGoldenrodYellow, 0.74f);
            DrawText(sb, font, WrapLine(_selected.Ability, 48), new Vector2(ix + 14, textY + 26), Color.Aqua, 0.70f);
            DrawText(sb, font, $"Unlock Quest: {_selected.QuestDesc}", new Vector2(ix + 14, textY + 72), new Color(245, 208, 122), 0.72f);
            DrawText(sb, font, WrapLine(_selected.QuestHint, 50), new Vector2(ix + 14, textY + 94), Color.LightGray, 0.68f);

            // Action Buttons
            int by = _panelRect.Bottom - 62;
            if (isOwned)
            {
                bool inSq = fg.Squad.Contains(_selected.Id);
                Rectangle sqR = new(ix + 14, by, 120, 32);
                Rectangle compR = new(ix + 144, by, 132, 32);
                DrawBtn(sb, px, font, sqR, inSq ? "REMOVE SQUAD" : "ADD TO SQUAD", new Color(36, 46, 68), Color.Gold, Color.White, 0.66f);
                DrawBtn(sb, px, font, compR, fg.ActiveCompanionCardId == _selected.Id ? "RECALL" : "SUMMON PET", new Color(46, 26, 66), new Color(200, 124, 255), Color.White, 0.66f);
                _buttons["squad"] = sqR;
                _buttons["companion"] = compR;
            }
            int craftCost = _selected.Rarity.CraftShards();
            Rectangle crR = new(ix + iw - 122, by, 108, 32);
            DrawBtn(sb, px, font, crR, $"FORGE {craftCost}◆", fg.Shards >= craftCost ? new Color(28, 56, 42) : new Color(36, 28, 30),
                fg.Shards >= craftCost ? Color.LightGreen : Color.Gray, Color.White, 0.68f);
            _buttons["craft"] = crR;
        }

        private static string WrapLine(string s, int max)
        {
            if (string.IsNullOrEmpty(s) || s.Length <= max) return s ?? "";
            int idx = s.LastIndexOf(' ', Math.Min(max, s.Length - 1));
            if (idx <= 0) idx = max;
            return s[..idx] + "\n" + s[idx..].TrimStart();
        }

        private static void DrawText(SpriteBatch sb, ReLogic.Graphics.DynamicSpriteFont font, string text, Vector2 pos, Color color, float scale = 1f)
            => ChatManager.DrawColorCodedStringWithShadow(sb, font, text, pos, color, 0f, Vector2.Zero, Vector2.One * scale);

        private static void DrawBtn(SpriteBatch sb, Texture2D px, ReLogic.Graphics.DynamicSpriteFont font, Rectangle rect, string label, Color bg, Color border, Color fg, float scale = 0.8f)
        {
            sb.Draw(px, rect, bg);
            DrawBorder(sb, px, rect, border, 2);
            Vector2 sz = font.MeasureString(label) * scale;
            DrawText(sb, font, label, new Vector2(rect.X + (rect.Width - sz.X) * 0.5f, rect.Y + (rect.Height - sz.Y) * 0.5f + 2), fg, scale);
        }

        private static void DrawBorder(SpriteBatch sb, Texture2D px, Rectangle r, Color c, int t)
        {
            sb.Draw(px, new Rectangle(r.X, r.Y, r.Width, t), c);
            sb.Draw(px, new Rectangle(r.X, r.Bottom - t, r.Width, t), c);
            sb.Draw(px, new Rectangle(r.X, r.Y, t, r.Height), c);
            sb.Draw(px, new Rectangle(r.Right - t, r.Y, t, r.Height), c);
        }
    }
}
