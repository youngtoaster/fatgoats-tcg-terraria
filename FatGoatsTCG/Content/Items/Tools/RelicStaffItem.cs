using System;
using System.Collections.Generic;
using System.IO;
using FatGoatsTCG.Common.Data;
using FatGoatsTCG.Common.Systems;
using FatGoatsTCG.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FatGoatsTCG.Content.Items.Tools
{
    /// <summary>
    /// Elemental Relic Staff — the sole way to wield a FatGoats card's passive buffs & active elemental blast!
    ///  - Right-click (or use while empty): open Card Socket Picker to insert/swap any card from your inventory.
    ///  - Holding grants passive Terraria buffs (CardRelicEffects).
    ///  - Left-click fires an elemental Relic Blast scaled by ATK, Foil (x1.25), and Prestige (+20%/★).
    ///  - Mythic & Secret Rare cards trigger a Signature Ultimate Finisher sky show!
    /// </summary>
    public class RelicStaffItem : ModItem
    {
        public string SocketedCardId = "";
        public bool SocketedFoil;
        public int SocketedGrade;
        public int SocketedPrestige;

        public CardDefinition SocketedCardDef => string.IsNullOrEmpty(SocketedCardId) ? null : ModCards.Get(SocketedCardId);

        public override string Texture => "FatGoatsTCG/Assets/Items/relic_staff";
        protected override bool CloneNewInstances => true;

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.damage = 28;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 10;
            Item.useTime = 26;
            Item.useAnimation = 26;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 4.5f;
            Item.shoot = ModContent.ProjectileType<RelicBlastProjectile>();
            Item.shootSpeed = 14f;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 5);
            Item.UseSound = SoundID.Item43;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2 || SocketedCardDef == null)
            {
                if (Main.myPlayer == player.whoAmI)
                {
                    FatGoatsUISystem.Instance?.OpenToolPicker(CardToolMode.StaffSocket, Item);
                }
                return false;
            }
            return true;
        }

        public override void ModifyWeaponDamage(Player player, ref StatModifier damage)
        {
            CardDefinition def = SocketedCardDef;
            if (def == null) return;
            float dmg = 16f + def.Atk / 58f;
            if (SocketedFoil) dmg *= 1.25f;
            if (SocketedPrestige > 0) dmg *= (1f + SocketedPrestige * 0.20f);
            damage.Flat += (dmg - Item.damage);
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            CardDefinition def = SocketedCardDef;
            if (def == null) return false;

            CardElement el = def.Element;
            int proj = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, (int)el, def.Index);
            if (proj >= 0 && proj < Main.maxProjectiles)
            {
                Main.projectile[proj].netUpdate = true;
            }

            // Support element self-synergies
            if (el == CardElement.Wind)
            {
                player.velocity = velocity.SafeNormalize(Vector2.UnitX) * 11f;
            }
            else if (el is CardElement.Divine or CardElement.Celestial)
            {
                player.Heal(12);
            }
            else if (el == CardElement.Water)
            {
                player.Heal(6);
            }
            else if (el == CardElement.Steel)
            {
                player.AddBuff(BuffID.Endurance, 180);
            }

            // Mythic & Secret Rare Signature Ultimate Finisher Sky Show!
            if (def.Rarity >= CardRarity.MythicRare && Main.myPlayer == player.whoAmI)
            {
                SkyShowSystem.StartFinisherShow(player.Center + velocity.SafeNormalize(Vector2.UnitX) * 120f, def.Name.ToUpperInvariant(), def, el.ToColor());
                SoundEngine.PlaySound(SoundID.Item122, player.position);
            }

            return false;
        }

        public void Socket(CardDefinition def, bool foil, int grade, int prestige)
        {
            SocketedCardId = def?.Id ?? "";
            SocketedFoil = foil;
            SocketedGrade = grade;
            SocketedPrestige = prestige;
        }

        public override ModItem Clone(Item newEntity)
        {
            RelicStaffItem clone = (RelicStaffItem)base.Clone(newEntity);
            clone.SocketedCardId = SocketedCardId;
            clone.SocketedFoil = SocketedFoil;
            clone.SocketedGrade = SocketedGrade;
            clone.SocketedPrestige = SocketedPrestige;
            return clone;
        }

        public override void SaveData(TagCompound tag)
        {
            tag["SocketedCard"] = SocketedCardId ?? "";
            tag["SocketedFoil"] = SocketedFoil;
            tag["SocketedGrade"] = SocketedGrade;
            tag["SocketedPrestige"] = SocketedPrestige;
        }

        public override void LoadData(TagCompound tag)
        {
            SocketedCardId = tag.GetString("SocketedCard") ?? "";
            SocketedFoil = tag.GetBool("SocketedFoil");
            SocketedGrade = tag.GetInt("SocketedGrade");
            SocketedPrestige = tag.GetInt("SocketedPrestige");
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(SocketedCardId ?? "");
            writer.Write(SocketedFoil);
            writer.Write((byte)SocketedGrade);
            writer.Write((byte)SocketedPrestige);
        }

        public override void NetReceive(BinaryReader reader)
        {
            SocketedCardId = reader.ReadString();
            SocketedFoil = reader.ReadBoolean();
            SocketedGrade = reader.ReadByte();
            SocketedPrestige = reader.ReadByte();
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            CardDefinition def = SocketedCardDef;
            if (def == null)
            {
                tooltips[0].Text = "Elemental Relic Staff (Empty)";
                tooltips.Add(new TooltipLine(Mod, "Empty", "Right-click to socket a FatGoats Card!") { OverrideColor = Color.Gold });
                tooltips.Add(new TooltipLine(Mod, "Hint", "The sole way to wield a card's passive & active powers!") { OverrideColor = Color.Gray });
            }
            else
            {
                string p = SocketedPrestige > 0 ? $" ★{SocketedPrestige}" : "";
                string f = SocketedFoil ? " ✦FOIL" : "";
                tooltips[0].Text = $"Relic Staff [{def.Name}]{p}{f}";
                tooltips[0].OverrideColor = def.Element.ToColor();
                tooltips.Add(new TooltipLine(Mod, "Info", $"Element: {def.Element.Label()} · Hold for passive buffs · LMB: Elemental Blast!") { OverrideColor = Color.Aqua });
                tooltips.Add(new TooltipLine(Mod, "Swap", "Right-click: Swap socketed card") { OverrideColor = Color.Gold });
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.GoldBar, 10)
                .AddIngredient(ItemID.FallenStar, 5)
                .AddIngredient(ItemID.Diamond, 2)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
