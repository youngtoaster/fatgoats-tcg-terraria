using System;
using FatGoatsTCG.Common.Data;
using FatGoatsTCG.Common.Players;
using FatGoatsTCG.Common.Systems;
using FatGoatsTCG.Content.Items.Packs;
using FatGoatsTCG.Content.Items.Tools;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FatGoatsTCG.Content.Projectiles
{
    public class RelicBlastProjectile : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 75;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.extraUpdates = 1;
        }

        private CardElement Element => (CardElement)Math.Clamp((int)Projectile.ai[0], 0, 12);

        public override void AI()
        {
            Color col = Element.ToColor();
            Lighting.AddLight(Projectile.Center, col.ToVector3() * 0.8f);
            int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.RainbowMk2, 0f, 0f, 80, col, 1.25f);
            Main.dust[d].noGravity = true;
            Main.dust[d].velocity *= 0.2f;
            Projectile.rotation += 0.3f;
        }

        public override Color? GetAlpha(Color lightColor) => Element.ToColor();

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            CardElement el = Element;
            switch (el)
            {
                case CardElement.Fire: target.AddBuff(BuffID.OnFire3, 240); break;
                case CardElement.Dark:
                case CardElement.Shadow: target.AddBuff(BuffID.ShadowFlame, 240); break;
                case CardElement.Earth:
                case CardElement.Nature: target.AddBuff(BuffID.Venom, 180); break;
                case CardElement.Lightning: target.AddBuff(BuffID.Electrified, 180); break;
                case CardElement.Chaos: target.AddBuff(BuffID.Confused, 240); break;
            }
        }

        public override void OnKill(int timeLeft)
        {
            Color col = Element.ToColor();
            SoundEngine.PlaySound(SoundID.Item10, Projectile.position);
            for (int i = 0; i < 12; i++)
            {
                Vector2 v = Main.rand.NextVector2CircularEdge(3f, 3f);
                int d = Dust.NewDust(Projectile.Center, 4, 4, DustID.RainbowMk2, v.X, v.Y, 60, col, 1.15f);
                Main.dust[d].noGravity = true;
            }
        }
    }

    public class WorldCompanionProjectile : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 36;
            Projectile.height = 48;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 60;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead) { Projectile.Kill(); return; }
            FatGoatsPlayer fg = owner.GetModPlayer<FatGoatsPlayer>();
            if (string.IsNullOrEmpty(fg.ActiveCompanionCardId) || fg.InTableDuel) { Projectile.Kill(); return; }

            Projectile.timeLeft = 60;
            float bob = MathF.Sin(Main.GlobalTimeWrappedHourly * 3.5f) * 8f;
            Vector2 target = owner.Center + new Vector2(-owner.direction * 52f, -38f + bob);
            Projectile.Center = Vector2.Lerp(Projectile.Center, target, 0.12f);

            CardDefinition def = ModCards.Get(fg.ActiveCompanionCardId);
            if (def != null)
            {
                Color c = def.Element.ToColor();
                Lighting.AddLight(Projectile.Center, c.ToVector3() * 0.45f);
                if (Main.rand.NextBool(8))
                {
                    int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.PurpleTorch, 0f, -0.5f, 120, c, 0.8f);
                    Main.dust[d].noGravity = true;
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player owner = Main.player[Projectile.owner];
            FatGoatsPlayer fg = owner.GetModPlayer<FatGoatsPlayer>();
            CardDefinition def = ModCards.Get(fg.ActiveCompanionCardId);
            if (def == null) return false;

            Texture2D tex = ModContent.Request<Texture2D>(def.FrontTexturePath, AssetRequestMode.ImmediateLoad).Value;
            Texture2D px = Terraria.GameContent.TextureAssets.MagicPixel.Value;
            Vector2 pos = Projectile.Center - Main.screenPosition;
            int w = 38;
            int h = 50;
            Rectangle rect = new((int)(pos.X - w * 0.5f), (int)(pos.Y - h * 0.5f), w, h);
            Rectangle glow = new(rect.X - 3, rect.Y - 3, rect.Width + 6, rect.Height + 6);
            Main.spriteBatch.Draw(px, glow, def.Element.ToColor() * 0.72f);
            Main.spriteBatch.Draw(tex, rect, Color.White);
            if (fg.CompanionFoil)
            {
                Color sheen = Main.hslToRgb((Main.GlobalTimeWrappedHourly * 0.7f) % 1f, 0.9f, 0.72f);
                Main.spriteBatch.Draw(px, rect, sheen * 0.25f);
            }
            return false;
        }
    }

    public class CardDroneProjectile : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 60;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead) { Projectile.Kill(); return; }
            FatGoatsPlayer fg = owner.GetModPlayer<FatGoatsPlayer>();
            if (!fg.HoloDroneActive) { Projectile.Kill(); return; }

            Projectile.timeLeft = 60;
            float ang = Main.GlobalTimeWrappedHourly * 2.4f;
            Vector2 target = owner.Center + new Vector2(MathF.Cos(ang) * 62f, -48f + MathF.Sin(ang * 2f) * 10f);
            Projectile.Center = Vector2.Lerp(Projectile.Center, target, 0.18f);
            Lighting.AddLight(Projectile.Center, 0.2f, 0.7f, 0.85f);

            // Real magnetic pickup radius for dropped items!
            foreach (Item item in Main.item)
            {
                if (item != null && item.active && item.noGrabDelay == 0)
                {
                    float dist = Vector2.Distance(item.Center, owner.Center);
                    if (dist > 16f && dist < 190f)
                    {
                        Vector2 pull = (owner.Center - item.Center).SafeNormalize(Vector2.Zero) * 0.7f;
                        item.velocity += pull;
                    }
                }
            }
        }
    }

    public class AirdropCrateProjectile : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 600;
        }

        public override void AI()
        {
            Projectile.velocity.Y = 3.6f;
            Lighting.AddLight(Projectile.Center, 0.9f, 0.75f, 0.25f);
            if (Main.rand.NextBool(4))
            {
                int d = Dust.NewDust(Projectile.Bottom, 8, 4, DustID.GoldCoin, 0f, 1f, 80, Color.Gold, 1.1f);
                Main.dust[d].noGravity = true;
            }
            if (Projectile.Center.Y >= Projectile.ai[0])
            {
                Projectile.Kill();
            }
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
            Player owner = Main.player[Projectile.owner];
            if (Main.myPlayer == Projectile.owner)
            {
                owner.QuickSpawnItem(Projectile.GetSource_DropAsItem(), ModContent.ItemType<BoosterPackItem>(), 2);
                owner.QuickSpawnItem(Projectile.GetSource_DropAsItem(), ModContent.ItemType<ChaosPackItem>(), 1);
                if (Main.rand.NextDouble() < 0.35)
                    owner.QuickSpawnItem(Projectile.GetSource_DropAsItem(), ModContent.ItemType<GodPackItem>(), 1);
                if (Main.rand.NextBool(2))
                    owner.QuickSpawnItem(Projectile.GetSource_DropAsItem(), ModContent.ItemType<FoilSprayItem>(), 1);
                owner.GetModPlayer<FatGoatsPlayer>().AddShards(120);
                Main.NewText("✦ SUPPLY CRATE TOUCHDOWN! +120◆ & Supply Packs!", Color.Gold);
            }
            for (int i = 0; i < 30; i++)
            {
                Vector2 v = Main.rand.NextVector2CircularEdge(4f, 4f);
                int d = Dust.NewDust(Projectile.Center, 12, 12, DustID.GoldCoin, v.X, v.Y, 60, Color.Gold, 1.4f);
                Main.dust[d].noGravity = true;
            }
        }
    }

    public class CardMeteorProjectile : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 600;
        }

        public override void AI()
        {
            Projectile.rotation += 0.18f;
            Lighting.AddLight(Projectile.Center, 1.0f, 0.55f, 0.2f);
            for (int i = 0; i < 2; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.SolarFlare, -Projectile.velocity.X * 0.2f, -Projectile.velocity.Y * 0.2f, 80, Color.OrangeRed, 1.6f);
                Main.dust[d].noGravity = true;
            }
            if (Projectile.Center.Y >= Projectile.ai[0])
                Projectile.Kill();
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
            Player owner = Main.player[Projectile.owner];
            if (Main.myPlayer == Projectile.owner)
            {
                FatGoatsPlayer fg = owner.GetModPlayer<FatGoatsPlayer>();
                CardRarity r = Main.rand.NextDouble() < 0.35 ? CardRarity.SecretRare : CardRarity.MythicRare;
                CardDefinition def = ModCards.RandomWeighted(Main.rand, r);
                fg.Unlock(def.Id);
                fg.SetFoil(def.Id);
                fg.AddShards(150);
                CardHelper.GiveCardOrDrop(owner, def, true, 0);
                SkyShowSystem.StartBoosterShow(owner, "★ COSMIC METEOR IMPACT ★", new[] { def }, new[] { true }, new[] { true }, new Color(255, 150, 84));
                Main.NewText($"✦ METEOR CORE: FOIL {def.Name} + 150◆!", Color.Gold);
            }
            for (int i = 0; i < 40; i++)
            {
                Vector2 v = Main.rand.NextVector2CircularEdge(6f, 6f);
                int d = Dust.NewDust(Projectile.Center, 12, 12, DustID.SolarFlare, v.X, v.Y, 60, Color.Orange, 1.8f);
                Main.dust[d].noGravity = true;
            }
        }
    }
}
