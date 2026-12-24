using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace FatGoatsTCG.Common.UI
{
    /// <summary>
    /// Custom tModLoader main menu style showcasing the FatGoats TCG emblem as the title logo.
    /// Players can cycle to it via the bottom-right menu Style switcher.
    /// </summary>
    public class FatGoatsModMenu : ModMenu
    {
        public override string DisplayName => "FatGoats TCG";

        public override Asset<Texture2D> Logo =>
            ModContent.Request<Texture2D>("FatGoatsTCG/Assets/Menu/FatGoatsLogo", AssetRequestMode.ImmediateLoad);

        public override bool PreDrawLogo(SpriteBatch spriteBatch, ref Vector2 logoDrawCenter, ref float logoRotation, ref float logoScale, ref Color drawColor)
        {
            Texture2D tex = Logo.Value;
            float time = Main.GlobalTimeWrappedHourly;
            float bob = MathF.Sin(time * 1.8f) * 6f;
            float pulseScale = 0.78f + MathF.Sin(time * 1.2f) * 0.02f;
            Vector2 pos = new Vector2(logoDrawCenter.X, Math.Max(148f, logoDrawCenter.Y + 26f) + bob);
            Vector2 origin = tex.Size() * 0.5f;

            // Subtle warm golden backing glow
            spriteBatch.Draw(tex, pos, null, new Color(255, 224, 130, 55), logoRotation * 0.15f, origin, pulseScale * 1.045f, SpriteEffects.None, 0f);
            spriteBatch.Draw(tex, pos, null, Color.White, logoRotation * 0.15f, origin, pulseScale, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>
    /// Also displays the FatGoats TCG emblem directly on the default title screen (Main.menuMode == 0)
    /// so it's immediately visible the moment the mod is installed & enabled.
    /// </summary>
    public class FatGoatsMenuOverlaySystem : ModSystem
    {
        private static Asset<Texture2D> _logo;

        public override void Load()
        {
            if (Main.dedServ) return;
            _logo = ModContent.Request<Texture2D>("FatGoatsTCG/Assets/Menu/FatGoatsLogo", AssetRequestMode.ImmediateLoad);
            On_Main.DrawMenu += DrawMenuOverlay;
        }

        public override void Unload()
        {
            if (!Main.dedServ)
            {
                On_Main.DrawMenu -= DrawMenuOverlay;
            }
            _logo = null;
        }

        private static void DrawMenuOverlay(On_Main.orig_DrawMenu orig, Main self, GameTime gameTime)
        {
            orig(self, gameTime);

            // Show badge on the root title screen unless FatGoatsModMenu is already displaying it full-size
            if (!Main.gameMenu || Main.menuMode != 0 || _logo == null || !_logo.IsLoaded) return;
            if (MenuLoader.CurrentMenu is FatGoatsModMenu) return;

            Texture2D tex = _logo.Value;
            float bob = MathF.Sin(Main.GlobalTimeWrappedHourly * 1.8f) * 4f;
            float size = 188f;
            float scale = size / Math.Max(tex.Width, tex.Height);
            Vector2 pos = new Vector2(28f + size * 0.5f, 24f + size * 0.5f + bob);
            Vector2 origin = tex.Size() * 0.5f;

            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.UIScaleMatrix);
            Main.spriteBatch.Draw(tex, pos, null, new Color(255, 224, 130, 50), 0f, origin, scale * 1.05f, SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(tex, pos, null, Color.White, 0f, origin, scale, SpriteEffects.None, 0f);
            Main.spriteBatch.End();
        }
    }
}
