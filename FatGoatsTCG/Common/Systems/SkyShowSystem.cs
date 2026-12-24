using System;
using System.Collections.Generic;
using FatGoatsTCG.Common.Data;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace FatGoatsTCG.Common.Systems
{
    /// <summary>
    /// Renders world-space Sky Showcases:
    ///  - Booster / God / Chaos Pack sky explosions revealing 3 cards overhead
    ///  - Quest Unlock floating orbiting card halo
    ///  - Ultimate Relic Finisher sky banners & elemental beams
    /// </summary>
    public class SkyShowSystem : ModSystem
    {
        private sealed class ActiveShow
        {
            public int Kind; // 0 = Booster, 1 = Quest Unlock, 2 = Ultimate Finisher
            public Vector2 WorldPos;
            public string Title;
            public Color Accent;
            public int Timer;
            public int Duration;
            public CardDefinition[] Cards;
            public bool[] Foils;
            public bool[] IsNew;
        }

        private static readonly List<ActiveShow> Shows = new();

        public static void StartBoosterShow(Player player, string title, CardDefinition[] cards, bool[] foils, bool[] isNew, Color accent)
        {
            if (Main.dedServ) return;
            Shows.Add(new ActiveShow
            {
                Kind = 0,
                WorldPos = player.Center + new Vector2(0, -145f),
                Title = title,
                Accent = accent,
                Timer = 0,
                Duration = 220,
                Cards = cards,
                Foils = foils,
                IsNew = isNew
            });
            SoundEngine.PlaySound(SoundID.Item14, player.position);
            SoundEngine.PlaySound(SoundID.Item29, player.position);
            for (int i = 0; i < 36; i++)
            {
                Vector2 v = Main.rand.NextVector2CircularEdge(5f, 5f);
                int d = Dust.NewDust(player.Center + new Vector2(0, -135f), 8, 8, DustID.GoldCoin, v.X, v.Y, 60, accent, 1.4f);
                Main.dust[d].noGravity = true;
            }
        }

        public static void StartQuestUnlock(Player player, CardDefinition def)
        {
            if (Main.dedServ || def == null) return;
            Shows.Add(new ActiveShow
            {
                Kind = 1,
                WorldPos = player.Center + new Vector2(0, -120f),
                Title = $"UNLOCKED: {def.Name}",
                Accent = def.Rarity.ToColor(),
                Timer = 0,
                Duration = 190,
                Cards = new[] { def },
                Foils = new[] { false },
                IsNew = new[] { true }
            });
        }

        public static void StartFinisherShow(Vector2 worldPos, string title, CardDefinition def, Color accent)
        {
            if (Main.dedServ || def == null) return;
            Shows.Add(new ActiveShow
            {
                Kind = 2,
                WorldPos = worldPos + new Vector2(0, -100f),
                Title = $"★ {title} ★",
                Accent = accent,
                Timer = 0,
                Duration = 110,
                Cards = new[] { def },
                Foils = new[] { true },
                IsNew = new[] { false }
            });
        }

        public override void PostUpdateEverything()
        {
            for (int i = Shows.Count - 1; i >= 0; i--)
            {
                Shows[i].Timer++;
                if (Shows[i].Timer >= Shows[i].Duration)
                    Shows.RemoveAt(i);
            }
        }

        public override void PostDrawInterface(SpriteBatch spriteBatch)
        {
            if (Shows.Count == 0 || Main.gameMenu) return;

            foreach (ActiveShow show in Shows)
            {
                float t = show.Timer / (float)show.Duration;
                float alpha = t < 0.12f ? t / 0.12f : (t > 0.82f ? (1f - t) / 0.18f : 1f);
                alpha = Math.Clamp(alpha, 0f, 1f);
                Vector2 screenPos = show.WorldPos - Main.screenPosition;

                if (show.Kind == 0 && show.Cards != null)
                {
                    // 3-card fan overhead
                    float spread = 112f * MathHelper.SmoothStep(0f, 1f, Math.Min(1f, t * 4f));
                    for (int i = 0; i < show.Cards.Length; i++)
                    {
                        CardDefinition card = show.Cards[i];
                        if (card == null) continue;
                        float offX = (i - 1) * spread;
                        float bob = MathF.Sin(show.Timer * 0.1f + i * 1.1f) * 6f;
                        Vector2 pos = screenPos + new Vector2(offX, bob);
                        DrawCardSprite(spriteBatch, card, pos, 96, 128, show.Foils[i], alpha);

                        if (show.IsNew[i])
                        {
                            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, Terraria.GameContent.FontAssets.MouseText.Value,
                                "NEW!", pos + new Vector2(-18, -82), Color.Gold * alpha, 0f, Vector2.Zero, Vector2.One * 0.85f);
                        }
                        if (show.Foils[i])
                        {
                            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, Terraria.GameContent.FontAssets.MouseText.Value,
                                "FOIL", pos + new Vector2(-16, 66), new Color(240, 140, 232) * alpha, 0f, Vector2.Zero, Vector2.One * 0.78f);
                        }
                    }
                    Vector2 titleSize = Terraria.GameContent.FontAssets.MouseText.Value.MeasureString(show.Title);
                    ChatManager.DrawColorCodedStringWithShadow(spriteBatch, Terraria.GameContent.FontAssets.MouseText.Value,
                        show.Title, screenPos + new Vector2(-titleSize.X * 0.5f, -108f), show.Accent * alpha, 0f, Vector2.Zero, Vector2.One * 1.1f);
                }
                else if (show.Cards != null && show.Cards.Length > 0)
                {
                    float scale = show.Kind == 2 ? (1.0f + MathF.Sin(t * MathF.PI) * 0.25f) : 1.0f;
                    int w = (int)(92 * scale);
                    int h = (int)(122 * scale);
                    float bob = MathF.Sin(show.Timer * 0.12f) * 8f;
                    Vector2 pos = screenPos + new Vector2(0, bob);
                    DrawCardSprite(spriteBatch, show.Cards[0], pos, w, h, show.Foils[0], alpha);

                    Vector2 titleSize = Terraria.GameContent.FontAssets.MouseText.Value.MeasureString(show.Title);
                    ChatManager.DrawColorCodedStringWithShadow(spriteBatch, Terraria.GameContent.FontAssets.MouseText.Value,
                        show.Title, pos + new Vector2(-titleSize.X * 0.5f, -h * 0.5f - 26f), show.Accent * alpha, 0f, Vector2.Zero, Vector2.One * 1.05f);
                }
            }
        }

        private static void DrawCardSprite(SpriteBatch sb, CardDefinition card, Vector2 center, int w, int h, bool foil, float alpha)
        {
            Texture2D tex = ModContent.Request<Texture2D>(card.FrontTexturePath, AssetRequestMode.ImmediateLoad).Value;
            Rectangle rect = new((int)(center.X - w * 0.5f), (int)(center.Y - h * 0.5f), w, h);

            // Outer rarity glow frame
            Texture2D px = Terraria.GameContent.TextureAssets.MagicPixel.Value;
            Rectangle glow = new(rect.X - 4, rect.Y - 4, rect.Width + 8, rect.Height + 8);
            sb.Draw(px, glow, card.Rarity.ToColor() * (0.75f * alpha));
            sb.Draw(tex, rect, Color.White * alpha);

            if (foil)
            {
                Texture2D foilTex = ModContent.Request<Texture2D>(CardDefinition.FoilTexturePath, AssetRequestMode.ImmediateLoad).Value;
                Color sheen = Main.hslToRgb((Main.GlobalTimeWrappedHourly * 0.6f) % 1f, 0.85f, 0.72f);
                sb.Draw(foilTex, rect, sheen * (0.35f * alpha));
            }
        }
    }
}
