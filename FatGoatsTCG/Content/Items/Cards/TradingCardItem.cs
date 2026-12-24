using System;
using System.Collections.Generic;
using System.IO;
using FatGoatsTCG.Common.Data;
using FatGoatsTCG.Common.Players;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FatGoatsTCG.Content.Items.Cards
{
    /// <summary>
    /// Dynamically registered ModItem for each of the 48 unique FatGoats Trading Cards.
    /// Supports real 512x684 artwork in inventory/world, animated Foil sheen, PSA 1-10 Grade,
    /// Card Sleeves, Prismatic ★1-★3 Prestige, Card Flipping, and World Companion summoning!
    /// </summary>
    [Autoload(false)]
    public class TradingCardItem : ModItem
    {
        public readonly CardDefinition Def;

        public bool Foil;
        public int Grade;     // 0 = raw, 1..10 = PSA slab
        public int Sleeve;    // 0..4
        public int Prestige;  // 0..3 (Prismatic ★1-★3)
        public bool Flipped;
        public string TrophyOwner = "";
        public string TrophyDate = "";

        public TradingCardItem()
        {
            Def = ModCards.All.Count > 0 ? ModCards.All[0] : null;
        }

        public TradingCardItem(CardDefinition def)
        {
            Def = def;
        }

        protected override bool CloneNewInstances => true;
        public override string Name => Def?.ItemName ?? "Card_unknown";
        public override string Texture => "FatGoatsTCG/Assets/Items/card_item_default";

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 34;
            Item.maxStack = 99;
            Item.useTime = 18;
            Item.useAnimation = 18;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.value = Item.sellPrice(silver: (Def?.Rarity.SalvageShards() ?? 15) * 2);
            Item.rare = Def?.Rarity switch
            {
                CardRarity.SecretRare => ItemRarityID.Purple,
                CardRarity.MythicRare => ItemRarityID.Red,
                CardRarity.Legendary => ItemRarityID.Yellow,
                CardRarity.UltraRare => ItemRarityID.LightPurple,
                _ => ItemRarityID.Cyan
            };
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool? UseItem(Player player)
        {
            if (Main.myPlayer != player.whoAmI) return true;
            if (player.altFunctionUse == 2)
            {
                // Right-click: if holding Shift, summon/recall world companion! Otherwise flip card.
                if (Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.LeftShift)
                    || Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.RightShift))
                {
                    player.GetModPlayer<FatGoatsPlayer>().ToggleCompanion(Def, Foil);
                }
                else
                {
                    Flipped = !Flipped;
                    SoundEngine.PlaySound(SoundID.Item1, player.position);
                }
                return true;
            }
            return true;
        }

        public override bool CanStack(Item source)
        {
            if (source.ModItem is not TradingCardItem other) return false;
            return Def.Id == other.Def.Id
                && Foil == other.Foil
                && Grade == other.Grade
                && Sleeve == other.Sleeve
                && Prestige == other.Prestige
                && TrophyOwner == other.TrophyOwner;
        }

        public override ModItem Clone(Item newEntity)
        {
            TradingCardItem clone = (TradingCardItem)base.Clone(newEntity);
            clone.Foil = Foil;
            clone.Grade = Grade;
            clone.Sleeve = Sleeve;
            clone.Prestige = Prestige;
            clone.Flipped = Flipped;
            clone.TrophyOwner = TrophyOwner;
            clone.TrophyDate = TrophyDate;
            return clone;
        }

        public override void SaveData(TagCompound tag)
        {
            if (Foil) tag["Foil"] = true;
            if (Grade > 0) tag["Grade"] = Grade;
            if (Sleeve > 0) tag["Sleeve"] = Sleeve;
            if (Prestige > 0) tag["Prestige"] = Prestige;
            if (Flipped) tag["Flipped"] = true;
            if (!string.IsNullOrEmpty(TrophyOwner)) tag["TrophyOwner"] = TrophyOwner;
            if (!string.IsNullOrEmpty(TrophyDate)) tag["TrophyDate"] = TrophyDate;
        }

        public override void LoadData(TagCompound tag)
        {
            Foil = tag.GetBool("Foil");
            Grade = tag.GetInt("Grade");
            Sleeve = tag.GetInt("Sleeve");
            Prestige = tag.GetInt("Prestige");
            Flipped = tag.GetBool("Flipped");
            TrophyOwner = tag.GetString("TrophyOwner") ?? "";
            TrophyDate = tag.GetString("TrophyDate") ?? "";
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(Foil);
            writer.Write((byte)Grade);
            writer.Write((byte)Sleeve);
            writer.Write((byte)Prestige);
            writer.Write(Flipped);
            writer.Write(TrophyOwner ?? "");
            writer.Write(TrophyDate ?? "");
        }

        public override void NetReceive(BinaryReader reader)
        {
            Foil = reader.ReadBoolean();
            Grade = reader.ReadByte();
            Sleeve = reader.ReadByte();
            Prestige = reader.ReadByte();
            Flipped = reader.ReadBoolean();
            TrophyOwner = reader.ReadString();
            TrophyDate = reader.ReadString();
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (Def == null) return;

            string nameText = Def.Name;
            if (Prestige > 0) nameText = $"★{Prestige} {nameText}";
            if (Foil) nameText = $"✦ {nameText}";
            tooltips[0].Text = nameText;
            tooltips[0].OverrideColor = Prestige > 0 ? new Color(240, 140, 255) : Def.Rarity.ToColor();

            tooltips.Add(new TooltipLine(Mod, "Meta", $"{Def.Rarity.Label()} · {Def.Element.Label()} · {Def.Type}")
            {
                OverrideColor = Def.Element.ToColor()
            });

            if (Grade > 0)
            {
                tooltips.Add(new TooltipLine(Mod, "Grade", $"PSA {Grade} — {CardHelper.GradeLabel(Grade)} ({CardHelper.ConditionName(Grade)})")
                {
                    OverrideColor = CardHelper.GradeColor(Grade)
                });
            }
            if (Sleeve > 0)
            {
                tooltips.Add(new TooltipLine(Mod, "Sleeve", $"Protected: {CardHelper.SleeveName(Sleeve)}")
                {
                    OverrideColor = CardHelper.SleeveColor(Sleeve)
                });
            }
            if (!string.IsNullOrEmpty(TrophyOwner))
            {
                tooltips.Add(new TooltipLine(Mod, "Trophy", $"▣ Trophy Photo · {TrophyOwner} ({TrophyDate})")
                {
                    OverrideColor = new Color(255, 217, 102)
                });
            }

            tooltips.Add(new TooltipLine(Mod, "Stats", $"HP {Def.Hp}  |  ATK {Def.Atk}  |  DEF {Def.Def}  |  SPD {Def.Spd}")
            {
                OverrideColor = new Color(235, 240, 255)
            });

            bool shift = Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.LeftShift)
                      || Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.RightShift);
            if (shift)
            {
                tooltips.Add(new TooltipLine(Mod, "Quote", $"\"{Def.Quote}\"") { OverrideColor = Color.LightGoldenrodYellow });
                tooltips.Add(new TooltipLine(Mod, "Ability", Def.Ability) { OverrideColor = Color.Aqua });
                tooltips.Add(new TooltipLine(Mod, "Squad", $"Squad Tag: {Def.Character}  ·  Skill: {DuelRules.SkillFor(Def.Element).Name}") { OverrideColor = new Color(180, 200, 235) });
                tooltips.Add(new TooltipLine(Mod, "Controls", "RMB/R: Flip  ·  Shift+RMB / G: Summon Companion  ·  Socket into Relic Staff for powers!") { OverrideColor = Color.Gray });
            }
            else
            {
                tooltips.Add(new TooltipLine(Mod, "ShiftHint", "[Hold Shift for lore, quote & controls]") { OverrideColor = Color.Gray });
            }
        }

        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            if (Def == null) return true;
            DrawCardThumb(spriteBatch, position, 26f * scale * Main.inventoryScale, 35f * scale * Main.inventoryScale, 1f);
            return false;
        }

        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            if (Def == null) return true;
            Vector2 pos = Item.Center - Main.screenPosition;
            DrawCardThumb(spriteBatch, pos, 24f * scale, 32f * scale, 1f, lightColor);
            return false;
        }

        private void DrawCardThumb(SpriteBatch sb, Vector2 center, float w, float h, float alpha, Color? tint = null)
        {
            string texPath = Flipped ? CardDefinition.BackTexturePath : Def.FrontTexturePath;
            Texture2D tex = ModContent.Request<Texture2D>(texPath, AssetRequestMode.ImmediateLoad).Value;
            Texture2D px = Terraria.GameContent.TextureAssets.MagicPixel.Value;
            Rectangle rect = new((int)(center.X - w * 0.5f), (int)(center.Y - h * 0.5f), Math.Max(4, (int)w), Math.Max(4, (int)h));

            // Optional sleeve / slab border
            if (Grade > 0)
            {
                Rectangle slab = new(rect.X - 2, rect.Y - 3, rect.Width + 4, rect.Height + 5);
                sb.Draw(px, slab, CardHelper.GradeColor(Grade) * (0.9f * alpha));
            }
            else if (Sleeve > 0)
            {
                Rectangle slv = new(rect.X - 2, rect.Y - 2, rect.Width + 4, rect.Height + 4);
                sb.Draw(px, slv, CardHelper.SleeveColor(Sleeve) * (0.85f * alpha));
            }

            sb.Draw(tex, rect, (tint ?? Color.White) * alpha);

            if (Foil)
            {
                Color sheen = Main.hslToRgb((Main.GlobalTimeWrappedHourly * 0.7f + Def.Index * 0.1f) % 1f, 0.9f, 0.7f);
                sb.Draw(px, rect, sheen * (0.24f * alpha));
            }
            if (Prestige > 0)
            {
                Rectangle bar = new(rect.X, rect.Y, rect.Width, 3);
                Color pCol = Main.hslToRgb((Main.GlobalTimeWrappedHourly * 1.1f) % 1f, 0.95f, 0.72f);
                sb.Draw(px, bar, pCol * alpha);
            }
        }
    }
}
