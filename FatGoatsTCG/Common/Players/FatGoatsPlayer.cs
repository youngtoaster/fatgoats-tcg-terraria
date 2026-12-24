using System;
using System.Collections.Generic;
using System.Linq;
using FatGoatsTCG.Common.Data;
using FatGoatsTCG.Common.Systems;
using FatGoatsTCG.Content.Buffs;
using FatGoatsTCG.Content.Items.Cards;
using FatGoatsTCG.Content.Items.Tools;
using FatGoatsTCG.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FatGoatsTCG.Common.Players
{
    public class FatGoatsPlayer : ModPlayer
    {
        public HashSet<string> Unlocked { get; } = new(StringComparer.OrdinalIgnoreCase);
        public HashSet<string> Foil { get; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, int> Stored { get; } = new(StringComparer.OrdinalIgnoreCase);
        public List<string> Squad { get; } = new();
        public HashSet<int> ClaimedMilestones { get; } = new();

        public int Shards;
        public int DuelsWon;
        public int DuelsLost;
        public int WinStreak;
        public int BestStreak;
        public int PacksOpened;
        public int DailyStreak;
        public int LastCheckInDay = -1;
        public bool CrownAwarded;
        public bool StarterBookGiven;
        public string PinnedQuestId = "";

        // Active world companion & holo-drone
        public string ActiveCompanionCardId = "";
        public bool CompanionFoil;
        public bool HoloDroneActive;
        public string HoloDroneCardId = "";

        // Cosmetic duel states
        public int WinnerAuraTicks;
        public int LoserAuraTicks;
        public bool InTableDuel;

        private int _questTick;
        private int _relicTick;

        public bool IsUnlocked(string id) => id != null && Unlocked.Contains(id);
        public void Unlock(string id) { if (!string.IsNullOrEmpty(id)) Unlocked.Add(id); }
        public bool IsFoil(string id) => id != null && Foil.Contains(id);
        public void SetFoil(string id) { if (!string.IsNullOrEmpty(id)) Foil.Add(id); }
        public int GetStoredCount(string id) => id != null && Stored.TryGetValue(id, out int v) ? v : 0;

        public void AddStored(string id, int delta)
        {
            if (string.IsNullOrEmpty(id)) return;
            int next = Math.Max(0, GetStoredCount(id) + delta);
            if (next == 0) Stored.Remove(id);
            else Stored[id] = next;
        }

        public bool ToggleSquad(string id)
        {
            if (string.IsNullOrEmpty(id)) return false;
            if (Squad.Contains(id)) { Squad.Remove(id); return false; }
            if (Squad.Count >= 3) Squad.RemoveAt(0);
            Squad.Add(id);
            return true;
        }

        public void AddShards(int delta) => Shards = Math.Max(0, Shards + delta);

        public void AddDuelWin()
        {
            DuelsWon++;
            WinStreak++;
            if (WinStreak > BestStreak) BestStreak = WinStreak;
            WinnerAuraTicks = 60 * 15;
            LoserAuraTicks = 0;
            Player.AddBuff(ModContent.BuffType<DuelWinnerBuff>(), WinnerAuraTicks);
        }

        public void AddDuelLoss()
        {
            DuelsLost++;
            WinStreak = 0;
            LoserAuraTicks = 60 * 15;
            WinnerAuraTicks = 0;
            Player.AddBuff(ModContent.BuffType<DuelLoserBuff>(), LoserAuraTicks);
        }

        public List<CardDefinition> GetDuelRoster()
        {
            ModCards.EnsureLoaded();
            List<CardDefinition> roster = new();
            HashSet<string> seen = new(StringComparer.OrdinalIgnoreCase);

            // Physical cards in inventory first
            foreach (Item item in Player.inventory)
            {
                if (CardHelper.IsCard(item))
                {
                    CardDefinition def = CardHelper.GetDef(item);
                    if (def != null && seen.Add(def.Id)) roster.Add(def);
                }
            }
            // Squad priority
            foreach (string id in Squad)
            {
                if (IsUnlocked(id) && seen.Add(id))
                {
                    CardDefinition def = ModCards.Get(id);
                    if (def != null) roster.Add(def);
                }
            }
            // All permanently unlocked cards
            foreach (string id in Unlocked)
            {
                if (seen.Add(id))
                {
                    CardDefinition def = ModCards.Get(id);
                    if (def != null) roster.Add(def);
                }
            }
            return roster;
        }

        public void ToggleCompanion(CardDefinition def, bool foil)
        {
            if (def == null)
            {
                ActiveCompanionCardId = "";
                CompanionFoil = false;
                Main.NewText("Companion recalled.", Color.Silver);
                return;
            }
            if (string.Equals(ActiveCompanionCardId, def.Id, StringComparison.OrdinalIgnoreCase))
            {
                ActiveCompanionCardId = "";
                CompanionFoil = false;
                Main.NewText($"Recalled {def.Name}.", Color.Silver);
                SoundEngine.PlaySound(SoundID.Item8, Player.position);
                return;
            }
            ActiveCompanionCardId = def.Id;
            CompanionFoil = foil;
            SoundEngine.PlaySound(SoundID.Item29, Player.position);
            Main.NewText($"✦ Summoned {def.Name}!", def.Element.ToColor());
            int pType = ModContent.ProjectileType<WorldCompanionProjectile>();
            if (Player.ownedProjectileCounts[pType] == 0 && Main.myPlayer == Player.whoAmI)
            {
                Projectile.NewProjectile(Player.GetSource_Misc("FatGoatsCompanion"), Player.Center, Vector2.Zero, pType, 0, 0f, Player.whoAmI);
            }
            for (int i = 0; i < 18; i++)
            {
                Vector2 v = Main.rand.NextVector2CircularEdge(3f, 3f);
                int d = Dust.NewDust(Player.Center, 8, 8, DustID.PurpleTorch, v.X, v.Y, 100, def.Element.ToColor(), 1.3f);
                Main.dust[d].noGravity = true;
            }
        }

        public void UnlockCard(string cardId, bool triggerShow = true)
        {
            CardDefinition def = ModCards.Get(cardId);
            if (def == null || IsUnlocked(cardId)) return;

            Unlock(cardId);
            AddShards(20);
            if (string.Equals(PinnedQuestId, cardId, StringComparison.OrdinalIgnoreCase)) PinnedQuestId = "";

            CardHelper.GiveCardOrDrop(Player, def, false, 0);
            SoundEngine.PlaySound(SoundID.ResearchComplete, Player.position);
            Main.NewText($"✦ Unlocked Card: {def.Name}! (+20◆ Shards)", def.Rarity.ToColor());

            if (triggerShow && Main.myPlayer == Player.whoAmI)
            {
                SkyShowSystem.StartQuestUnlock(Player, def);
            }

            if (!CrownAwarded && Unlocked.Count >= ModCards.All.Count)
            {
                CrownAwarded = true;
                Player.QuickSpawnItem(Player.GetSource_GiftOrReward(), ModContent.ItemType<AstralCrownItem>(), 1);
                SoundEngine.PlaySound(SoundID.Item4, Player.position);
                Main.NewText($"✦ MASTER COLLECTOR! All {ModCards.All.Count} FatGoats cards unlocked! Earned the Astral Crown!", new Color(255, 217, 102));
            }
        }

        public override void OnEnterWorld()
        {
            if (!StarterBookGiven && Main.myPlayer == Player.whoAmI)
            {
                StarterBookGiven = true;
                Player.QuickSpawnItem(Player.GetSource_GiftOrReward(), ModContent.ItemType<TradingCardBookItem>(), 1);
                Player.QuickSpawnItem(Player.GetSource_GiftOrReward(), ModContent.ItemType<Content.Items.Packs.BoosterPackItem>(), 1);
                Main.NewText("✦ Welcome to FatGoats TCG! Press [B] to open your Collector's Vault Binder!", new Color(245, 208, 122));
            }
        }

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (Main.myPlayer != Player.whoAmI) return;

            if (FatGoatsKeybinds.OpenBinderKey.JustPressed)
            {
                FatGoatsUISystem.Instance?.ToggleBinder();
            }
            if (FatGoatsKeybinds.FlipOrRulesKey.JustPressed)
            {
                if (FatGoatsUISystem.Instance?.IsDuelOpen == true)
                {
                    FatGoatsUISystem.Instance.ToggleDuelRules();
                }
                else if (CardHelper.IsCard(Player.HeldItem))
                {
                    TradingCardItem card = CardHelper.AsCard(Player.HeldItem);
                    card.Flipped = !card.Flipped;
                    SoundEngine.PlaySound(SoundID.Item1, Player.position);
                }
            }
            if (FatGoatsKeybinds.ToggleCompanionKey.JustPressed)
            {
                if (CardHelper.IsCard(Player.HeldItem))
                {
                    TradingCardItem card = CardHelper.AsCard(Player.HeldItem);
                    ToggleCompanion(card.Def, card.Foil);
                }
                else if (!string.IsNullOrEmpty(ActiveCompanionCardId))
                {
                    ToggleCompanion(null, false);
                }
            }
        }

        public override void PostUpdate()
        {
            if (WinnerAuraTicks > 0)
            {
                WinnerAuraTicks--;
                if (Main.rand.NextBool(4))
                {
                    int d = Dust.NewDust(Player.position, Player.width, Player.height, DustID.GoldCoin, 0f, -1.2f, 100, Color.Gold, 1.15f);
                    Main.dust[d].noGravity = true;
                }
            }
            if (LoserAuraTicks > 0)
            {
                LoserAuraTicks--;
                if (Main.rand.NextBool(5))
                {
                    int d = Dust.NewDust(Player.position, Player.width, Player.height, DustID.RedTorch, 0f, -0.8f, 120, Color.Crimson, 1.0f);
                    Main.dust[d].noGravity = true;
                }
            }

            // Keep companion projectile alive when active
            if (!string.IsNullOrEmpty(ActiveCompanionCardId) && Main.myPlayer == Player.whoAmI)
            {
                int pType = ModContent.ProjectileType<WorldCompanionProjectile>();
                if (Player.ownedProjectileCounts[pType] == 0)
                {
                    Projectile.NewProjectile(Player.GetSource_Misc("FatGoatsCompanion"), Player.Center, Vector2.Zero, pType, 0, 0f, Player.whoAmI);
                }
                Player.AddBuff(ModContent.BuffType<CompanionBuff>(), 30);
            }

            // Keep Holo-Drone projectile alive & magnetic when active
            if (HoloDroneActive && Main.myPlayer == Player.whoAmI)
            {
                int pType = ModContent.ProjectileType<CardDroneProjectile>();
                if (Player.ownedProjectileCounts[pType] == 0)
                {
                    Projectile.NewProjectile(Player.GetSource_Misc("FatGoatsDrone"), Player.Center, Vector2.Zero, pType, 0, 0f, Player.whoAmI);
                }
                Player.AddBuff(ModContent.BuffType<CardDroneBuff>(), 30);
            }

            // Passive Relic Staff buffs ONLY while holding a socketed Relic Staff
            _relicTick++;
            if (_relicTick >= 15)
            {
                _relicTick = 0;
                if (Player.HeldItem?.ModItem is RelicStaffItem staff && staff.SocketedCardDef != null)
                {
                    CardRelicEffects.Apply(Player, staff.SocketedCardDef);
                }
            }

            // Check unlock quests once per second
            if (Main.myPlayer != Player.whoAmI) return;
            _questTick++;
            if (_questTick >= 60)
            {
                _questTick = 0;
                CheckQuests();
            }
        }

        private void CheckQuests()
        {
            ModCards.EnsureLoaded();
            if (Unlocked.Count >= ModCards.All.Count) return;

            // Sky height unlocks Toaster!
            if (!IsUnlocked("toaster") && Player.ZoneSkyHeight)
            {
                UnlockCard("toaster");
                return;
            }
            // Swiftness buff + running unlocks Stealth!
            if (!IsUnlocked("stealth") && Player.HasBuff(BuffID.Swiftness) && System.Math.Abs(Player.velocity.X) > 4f)
            {
                UnlockCard("stealth");
                return;
            }

            HashSet<int> invIds = new();
            foreach (Item item in Player.inventory)
            {
                if (item != null && !item.IsAir) invIds.Add(item.type);
            }

            foreach (CardDefinition def in ModCards.All)
            {
                if (IsUnlocked(def.Id)) continue;
                foreach (int req in def.QuestItemIds)
                {
                    if (invIds.Contains(req))
                    {
                        UnlockCard(def.Id);
                        return;
                    }
                }
            }
        }

        public override void SaveData(TagCompound tag)
        {
            tag["Unlocked"] = Unlocked.ToList();
            tag["Foil"] = Foil.ToList();
            TagCompound storedTag = new();
            foreach (var kv in Stored)
                if (kv.Value > 0) storedTag[kv.Key] = kv.Value;
            tag["Stored"] = storedTag;
            tag["Squad"] = Squad.ToList();
            tag["Milestones"] = ClaimedMilestones.ToList();
            tag["Shards"] = Shards;
            tag["DuelsWon"] = DuelsWon;
            tag["DuelsLost"] = DuelsLost;
            tag["WinStreak"] = WinStreak;
            tag["BestStreak"] = BestStreak;
            tag["PacksOpened"] = PacksOpened;
            tag["DailyStreak"] = DailyStreak;
            tag["LastCheckInDay"] = LastCheckInDay;
            tag["CrownAwarded"] = CrownAwarded;
            tag["StarterBookGiven"] = StarterBookGiven;
            tag["PinnedQuest"] = PinnedQuestId ?? "";
            tag["HoloDroneActive"] = HoloDroneActive;
            tag["HoloDroneCardId"] = HoloDroneCardId ?? "";
        }

        public override void LoadData(TagCompound tag)
        {
            Unlocked.Clear();
            if (tag.ContainsKey("Unlocked"))
                foreach (string s in tag.GetList<string>("Unlocked")) Unlocked.Add(s);

            Foil.Clear();
            if (tag.ContainsKey("Foil"))
                foreach (string s in tag.GetList<string>("Foil")) Foil.Add(s);

            Stored.Clear();
            if (tag.ContainsKey("Stored"))
            {
                TagCompound storedTag = tag.GetCompound("Stored");
                foreach (var kv in storedTag)
                    if (kv.Value is int iv && iv > 0) Stored[kv.Key] = iv;
            }

            Squad.Clear();
            if (tag.ContainsKey("Squad"))
                Squad.AddRange(tag.GetList<string>("Squad").Take(3));

            ClaimedMilestones.Clear();
            if (tag.ContainsKey("Milestones"))
                foreach (int m in tag.GetList<int>("Milestones")) ClaimedMilestones.Add(m);

            Shards = tag.GetInt("Shards");
            DuelsWon = tag.GetInt("DuelsWon");
            DuelsLost = tag.GetInt("DuelsLost");
            WinStreak = tag.GetInt("WinStreak");
            BestStreak = tag.GetInt("BestStreak");
            PacksOpened = tag.GetInt("PacksOpened");
            DailyStreak = tag.GetInt("DailyStreak");
            LastCheckInDay = tag.ContainsKey("LastCheckInDay") ? tag.GetInt("LastCheckInDay") : -1;
            CrownAwarded = tag.GetBool("CrownAwarded");
            StarterBookGiven = tag.GetBool("StarterBookGiven");
            PinnedQuestId = tag.GetString("PinnedQuest") ?? "";
            HoloDroneActive = tag.GetBool("HoloDroneActive");
            HoloDroneCardId = tag.GetString("HoloDroneCardId") ?? "";
        }
    }
}
