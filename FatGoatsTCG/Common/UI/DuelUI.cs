using System;
using System.Collections.Generic;
using System.Linq;
using FatGoatsTCG.Common.Data;
using FatGoatsTCG.Common.Players;
using FatGoatsTCG.Common.Systems;
using FatGoatsTCG.Content.Items.Packs;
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
    /// <summary>
    /// Complete interactive Duel Rules 2.0 Arena UI!
    /// Lobby -> Rival Selection -> Live Tabletop Duel with Weather, Energy, 13 Elemental Skills,
    /// 7 Status Effects, Squad Tag Synergy, Speed Crits, Quick Dodge, Overtime, Relay & Rewards!
    /// </summary>
    public class DuelUI : UIState
    {
        private enum Screen { Lobby, Playing, Picker, Victory, Defeat }

        private sealed class FighterState
        {
            public CardDefinition Card;
            public int Hp;
            public int Lp = DuelRules.StartingLp;
            public int Energy = DuelRules.StartEnergy;
            public int SkillCd;
            public int Ult;
            public int Kos;
            public int Shield;
            public int Burn;
            public int Regen;
            public int Curse;
            public int Haste;
            public bool Stun;
            public bool Thorns;
            public bool Guard;
            public bool DefStance;
            public bool RelayUsed;
            public string LastTag = "";
            public bool Synergy;
        }

        private Screen _screen = Screen.Lobby;
        private int _npcDiff;
        private bool _showRules;
        private bool _pickerIsRelay;
        private int _round = 1;
        private int _hype;
        private bool _playerTurn = true;
        private int _aiDelayTicks;
        private FighterState _p = new();
        private FighterState _e = new();
        private readonly List<CardDefinition> _npcDeck = new();
        private readonly List<string> _log = new();
        private readonly Dictionary<string, Rectangle> _buttons = new();
        private readonly List<(Rectangle Rect, CardDefinition Card)> _pickerCards = new();
        private int _prevMouseDown;

        private UIPanel _root;
        private static readonly string[] NpcNames = { "Rookie Goat", "Champion Goat", "Mythic Boss" };
        private static readonly int[] NpcShards = { 65, 130, 260 };

        public override void OnInitialize()
        {
            _root = new UIPanel
            {
                Width = new StyleDimension(920, 0),
                Height = new StyleDimension(570, 0),
                HAlign = 0.5f,
                VAlign = 0.5f,
                BackgroundColor = new Color(11, 13, 22, 248),
                BorderColor = new Color(245, 208, 122)
            };
            Append(_root);
        }

        public void OpenLobby()
        {
            _screen = Screen.Lobby;
            _showRules = false;
            Main.LocalPlayer.GetModPlayer<FatGoatsPlayer>().InTableDuel = false;
        }

        public void ToggleRulesOverlay() => _showRules = !_showRules;

        private void StartMatch(int diff)
        {
            FatGoatsPlayer fg = Main.LocalPlayer.GetModPlayer<FatGoatsPlayer>();
            var roster = fg.GetDuelRoster();
            if (roster.Count == 0)
            {
                Main.NewText("You need at least 1 unlocked or carried card to duel!", Color.OrangeRed);
                return;
            }

            _npcDiff = Math.Clamp(diff, 0, 2);
            _p = new FighterState();
            _e = new FighterState();
            _round = 1;
            _hype = 0;
            _playerTurn = true;
            _aiDelayTicks = 0;
            _showRules = false;
            _log.Clear();
            _npcDeck.Clear();
            for (int i = 0; i < 4; i++)
                _npcDeck.Add(_npcDiff >= 1 ? ModCards.RandomWeighted(Main.rand) : ModCards.Random(Main.rand));

            fg.InTableDuel = true;
            PushLog($"Duel started vs {NpcNames[_npcDiff]}! Summon your first card!");
            NpcSummon();
            _pickerIsRelay = false;
            _screen = Screen.Picker;
        }

        private void PushLog(string msg)
        {
            _log.Insert(0, msg);
            if (_log.Count > 5) _log.RemoveAt(_log.Count - 1);
        }

        private void NpcSummon()
        {
            if (_npcDeck.Count == 0) _npcDeck.Add(ModCards.RandomWeighted(Main.rand));
            CardDefinition pick = _npcDeck[Main.rand.Next(_npcDeck.Count)];
            _e.Synergy = DuelRules.HasSynergy(_e.LastTag, pick);
            _e.LastTag = pick.Character;
            _e.Card = pick;
            _e.Hp = pick.Hp;
            _e.Guard = false;
            _e.DefStance = false;
            PushLog($"{NpcNames[_npcDiff]} summoned {pick.Name}!");
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            Main.LocalPlayer.mouseInterface = true;

            if (_screen == Screen.Playing && !_playerTurn)
            {
                _aiDelayTicks++;
                if (_aiDelayTicks >= 38)
                {
                    _aiDelayTicks = 0;
                    RunNpcTurn();
                }
            }

            bool click = Main.mouseLeft && _prevMouseDown == 0;
            _prevMouseDown = Main.mouseLeft ? 1 : 0;
            if (!click) return;

            Point mp = Main.MouseScreen.ToPoint();
            if (_screen == Screen.Picker)
            {
                FatGoatsPlayer fg = Main.LocalPlayer.GetModPlayer<FatGoatsPlayer>();
                var roster = fg.GetDuelRoster();
                foreach (var (rect, card) in _pickerCards)
                {
                    if (!rect.Contains(mp)) continue;
                    int cost = DuelRules.EffectiveSummonCost(card, roster, _p.Energy);
                    if (_p.Energy < cost) { Main.NewText($"Need {cost} Energy to summon {card.Name}!", Color.OrangeRed); return; }
                    if (_pickerIsRelay)
                    {
                        if (_p.Ult < 50 || _p.RelayUsed) return;
                        _p.Ult -= 50;
                        _p.RelayUsed = true;
                    }
                    _p.Energy -= cost;
                    _p.Synergy = DuelRules.HasSynergy(_p.LastTag, card);
                    if (_p.Synergy) _p.Energy = Math.Min(DuelRules.MaxEnergy, _p.Energy + 15);
                    _p.LastTag = card.Character;
                    _p.Card = card;
                    _p.Hp = card.Hp;
                    _p.Guard = false;
                    _p.DefStance = false;
                    SoundEngine.PlaySound(SoundID.Item29);
                    PushLog(_p.Synergy ? $"SYNERGY! {card.Name} enters (+15% ATK, +15E)!" : $"You summoned {card.Name}!");
                    _screen = Screen.Playing;
                    if (_pickerIsRelay) EndPlayerTurn();
                    return;
                }
            }

            foreach (var kv in _buttons)
            {
                if (!kv.Value.Contains(mp)) continue;
                SoundEngine.PlaySound(SoundID.MenuTick);
                HandleButton(kv.Key);
                return;
            }
        }

        private void HandleButton(string key)
        {
            switch (key)
            {
                case "close": FatGoatsUISystem.Instance?.CloseAll(); return;
                case "rules": _showRules = !_showRules; return;
                case "npc0": StartMatch(0); return;
                case "npc1": StartMatch(1); return;
                case "npc2": StartMatch(2); return;
                case "lobby": OpenLobby(); return;
                case "forfeit": FinishDuel(false); return;
                case "cancel_pick": if (_p.Card != null) _screen = Screen.Playing; return;
            }

            if (_screen != Screen.Playing || !_playerTurn || _p.Card == null) return;
            if (_p.Stun)
            {
                _p.Stun = false;
                PushLog("You were STUNNED and skipped your turn!");
                EndPlayerTurn();
                return;
            }

            switch (key)
            {
                case "strike": DoAttack(_p, _e, true, false, false); EndPlayerTurn(); break;
                case "skill":
                    if (_p.Energy < DuelRules.SkillCost || _p.SkillCd > 0) return;
                    DoSkill(_p, _e, true);
                    EndPlayerTurn();
                    break;
                case "guard":
                    _p.Guard = true;
                    _p.Energy = Math.Min(DuelRules.MaxEnergy, _p.Energy + DuelRules.GuardEnergyBonus);
                    PushLog("You raised GUARD! (+20 Energy)");
                    EndPlayerTurn();
                    break;
                case "stance":
                    _p.DefStance = !_p.DefStance;
                    PushLog(_p.DefStance ? "Switched to DEFENSE Stance (-38% dmg)." : "Switched to ATTACK Stance.");
                    EndPlayerTurn();
                    break;
                case "ult":
                    if (_p.Ult < 100) return;
                    _p.Ult = 0;
                    DoAttack(_p, _e, true, true, false);
                    EndPlayerTurn();
                    break;
                case "relay":
                    if (_p.Ult < 50 || _p.RelayUsed) return;
                    _pickerIsRelay = true;
                    _screen = Screen.Picker;
                    break;
                case "summon":
                    _pickerIsRelay = false;
                    _screen = Screen.Picker;
                    break;
            }
        }

        private void DoAttack(FighterState atk, FighterState def, bool atkIsPlayer, bool isUlt, bool pierce)
        {
            if (atk.Card == null || def.Card == null) return;
            DuelRules.Weather w = DuelRules.WeatherForRound(_round);
            if (!isUlt && Main.rand.NextFloat() < DuelRules.DodgeChance(atk.Card, def.Card, def.Haste > 0))
            {
                PushLog($"{def.Card.Name} Quick-Dodged the attack!");
                return;
            }
            bool hypeCrit = _hype >= 80 && Main.rand.NextBool(3);
            bool spdCrit = DuelRules.IsSpeedCrit(atk.Card, def.Card);
            int dmg = DuelRules.ComputeDamage(atk.Card, def.Card, w, atk.Synergy, atk.Haste > 0, atk.Curse > 0,
                def.Guard, def.DefStance, isUlt, hypeCrit, spdCrit, pierce, _round, Main.rand.NextFloat());

            ApplyDamage(atk, def, dmg, atkIsPlayer, isUlt ? "ULTIMATE" : (spdCrit ? "SPEED CRIT" : "STRIKE"));
            atk.Ult = Math.Min(100, atk.Ult + (isUlt ? 0 : 28));
            def.Ult = Math.Min(100, def.Ult + 18);
            _hype = Math.Min(100, _hype + (isUlt ? 30 : 14));
            def.Guard = false;
        }

        private void DoSkill(FighterState atk, FighterState def, bool atkIsPlayer)
        {
            atk.Energy -= DuelRules.SkillCost;
            atk.SkillCd = DuelRules.SkillCooldown;
            CardElement el = atk.Card.Element;
            var spec = DuelRules.SkillFor(el);

            switch (el)
            {
                case CardElement.Fire:
                    DoAttack(atk, def, atkIsPlayer, false, false);
                    def.Burn = 3;
                    break;
                case CardElement.Water:
                    atk.Hp = Math.Min(atk.Card.Hp, atk.Hp + 520);
                    atk.Burn = 0; atk.Curse = 0; atk.Stun = false;
                    PushLog($"{atk.Card.Name} cast {spec.Name}: +520 HP & cleansed!");
                    break;
                case CardElement.Earth:
                    atk.Shield += 600;
                    atk.DefStance = true;
                    PushLog($"{atk.Card.Name} cast {spec.Name}: SHIELD 600!");
                    break;
                case CardElement.Wind:
                    DoAttack(atk, def, atkIsPlayer, false, true);
                    atk.Haste = 2;
                    break;
                case CardElement.Lightning:
                    DoAttack(atk, def, atkIsPlayer, false, false);
                    if (Main.rand.NextFloat() < 0.35f) { def.Stun = true; PushLog($"{def.Card.Name} is STUNNED!"); }
                    break;
                case CardElement.Nature:
                    atk.Lp = Math.Min(DuelRules.StartingLp, atk.Lp + 350);
                    atk.Regen = 3;
                    PushLog($"{atk.Card.Name} cast {spec.Name}: +350 LP & REGEN!");
                    break;
                case CardElement.Dark:
                case CardElement.Shadow:
                    DoAttack(atk, def, atkIsPlayer, false, false);
                    atk.Hp = Math.Min(atk.Card.Hp, atk.Hp + 220);
                    def.Curse = 2;
                    break;
                case CardElement.Arcane:
                    DoAttack(atk, def, atkIsPlayer, false, false);
                    atk.Ult = Math.Min(100, atk.Ult + 40);
                    _hype = Math.Min(100, _hype + 25);
                    break;
                case CardElement.Divine:
                case CardElement.Celestial:
                    atk.Burn = 0; atk.Curse = 0; atk.Stun = false;
                    atk.Shield += 450;
                    atk.Lp = Math.Min(DuelRules.StartingLp, atk.Lp + 300);
                    PushLog($"{atk.Card.Name} cast {spec.Name}: SHIELD 450 + 300 LP!");
                    break;
                case CardElement.Chaos:
                    int roll = Main.rand.Next(3);
                    if (roll == 0) { DoAttack(atk, def, atkIsPlayer, false, true); PushLog("Wild Dice: Heavy piercing strike!"); }
                    else if (roll == 1) { int stolen = Math.Min(30, def.Energy); def.Energy -= stolen; atk.Energy = Math.Min(100, atk.Energy + stolen); PushLog($"Wild Dice: Stole {stolen} Energy!"); }
                    else { def.Burn = 2; def.Curse = 2; PushLog("Wild Dice: Inflicted BURN & CURSE!"); }
                    break;
                case CardElement.Steel:
                    atk.Thorns = true;
                    atk.Shield += 350;
                    PushLog($"{atk.Card.Name} cast {spec.Name}: THORNS + SHIELD 350!");
                    break;
            }
            SoundEngine.PlaySound(SoundID.Item29);
        }

        private void ApplyDamage(FighterState atk, FighterState def, int dmg, bool atkIsPlayer, string tag)
        {
            if (def.Shield > 0)
            {
                int absorbed = Math.Min(def.Shield, dmg);
                def.Shield -= absorbed;
                dmg -= absorbed;
            }
            def.Hp = Math.Max(0, def.Hp - dmg);
            int lpDmg = dmg / 2;
            def.Lp = Math.Max(0, def.Lp - lpDmg);

            if (def.Thorns && dmg > 0)
            {
                int refl = Math.Max(60, (int)(dmg * 0.4f));
                atk.Hp = Math.Max(0, atk.Hp - refl);
                def.Thorns = false;
                PushLog($"THORNS reflected {refl} DMG!");
            }

            SoundEngine.PlaySound(SoundID.Item14);
            PushLog($"{tag}: {atk.Card.Name} dealt {dmg} DMG (-{lpDmg} LP)!");

            if (def.Hp <= 0)
            {
                atk.Kos++;
                PushLog($"KO! {def.Card.Name} defeated! ({atk.Kos}/{DuelRules.MaxKos} KOs)");
                if (def.Lp <= 0 || atk.Kos >= DuelRules.MaxKos)
                {
                    FinishDuel(atkIsPlayer);
                    return;
                }
                if (atkIsPlayer) NpcSummon();
                else { _p.Card = null; _pickerIsRelay = false; _screen = Screen.Picker; }
            }
            else if (def.Lp <= 0)
            {
                FinishDuel(atkIsPlayer);
            }
        }

        private void EndPlayerTurn()
        {
            if (_screen is Screen.Victory or Screen.Defeat) return;
            TickStatuses(_e, true);
            if (_screen is Screen.Victory or Screen.Defeat) return;
            _e.Energy = Math.Min(DuelRules.MaxEnergy, _e.Energy + DuelRules.EnergyPerTurn);
            if (_e.SkillCd > 0) _e.SkillCd--;
            _playerTurn = false;
            _aiDelayTicks = 0;
        }

        private void RunNpcTurn()
        {
            if (_e.Card == null) NpcSummon();
            if (_e.Stun)
            {
                _e.Stun = false;
                PushLog($"{NpcNames[_npcDiff]} was STUNNED!");
            }
            else if (_e.Ult >= 100)
            {
                _e.Ult = 0;
                DoAttack(_e, _p, false, true, false);
            }
            else if (_e.Energy >= DuelRules.SkillCost && _e.SkillCd == 0 && Main.rand.NextBool(2))
            {
                DoSkill(_e, _p, false);
            }
            else if (_e.Hp < _e.Card.Hp * 0.30f && Main.rand.NextBool(3))
            {
                _e.Guard = true;
                _e.Energy = Math.Min(DuelRules.MaxEnergy, _e.Energy + DuelRules.GuardEnergyBonus);
                PushLog($"{NpcNames[_npcDiff]} raised GUARD!");
            }
            else
            {
                DoAttack(_e, _p, false, false, false);
            }

            if (_screen is Screen.Victory or Screen.Defeat) return;
            _round++;
            TickStatuses(_p, false);
            _p.Energy = Math.Min(DuelRules.MaxEnergy, _p.Energy + DuelRules.EnergyPerTurn + DuelRules.WeatherForRound(_round).BonusEnergy(_p.Card?.Element ?? CardElement.Arcane));
            if (_p.SkillCd > 0) _p.SkillCd--;
            _playerTurn = true;
        }

        private void TickStatuses(FighterState st, bool isEnemy)
        {
            DuelRules.Weather w = DuelRules.WeatherForRound(_round);
            if (st.Card != null)
            {
                int wRegen = w.BonusRegen(st.Card.Element);
                if (wRegen > 0) st.Hp = Math.Min(st.Card.Hp, st.Hp + wRegen);
            }
            if (st.Burn > 0) { st.Burn--; st.Hp = Math.Max(1, st.Hp - 180); }
            if (st.Regen > 0 && st.Card != null) { st.Regen--; st.Hp = Math.Min(st.Card.Hp, st.Hp + 220); }
            if (st.Curse > 0) st.Curse--;
            if (st.Haste > 0) st.Haste--;
        }

        private void FinishDuel(bool playerWon)
        {
            Player player = Main.LocalPlayer;
            FatGoatsPlayer fg = player.GetModPlayer<FatGoatsPlayer>();
            fg.InTableDuel = false;
            if (playerWon)
            {
                fg.AddDuelWin();
                int reward = NpcShards[_npcDiff];
                fg.AddShards(reward);
                if (_npcDiff == 2) player.QuickSpawnItem(player.GetSource_GiftOrReward(), ModContent.ItemType<GodPackItem>());
                else player.QuickSpawnItem(player.GetSource_GiftOrReward(), ModContent.ItemType<BoosterPackItem>());
                SoundEngine.PlaySound(SoundID.Item4);
                _screen = Screen.Victory;
            }
            else
            {
                fg.AddDuelLoss();
                fg.AddShards(15);
                SoundEngine.PlaySound(SoundID.Item16);
                _screen = Screen.Defeat;
            }
        }

        protected override void DrawSelf(SpriteBatch sb)
        {
            base.DrawSelf(sb);
            if (_root == null) return;
            _buttons.Clear();
            _pickerCards.Clear();

            CalculatedStyle d = _root.GetDimensions();
            Rectangle r = new((int)d.X, (int)d.Y, (int)d.Width, (int)d.Height);
            Texture2D px = Terraria.GameContent.TextureAssets.MagicPixel.Value;
            var font = Terraria.GameContent.FontAssets.MouseText.Value;
            FatGoatsPlayer fg = Main.LocalPlayer.GetModPlayer<FatGoatsPlayer>();

            Rectangle closeR = new(r.Right - 46, r.Y + 10, 34, 28);
            DrawBtn(sb, px, font, closeR, "X", new Color(90, 28, 36), new Color(240, 106, 106), Color.White);
            _buttons["close"] = closeR;

            if (_screen == Screen.Lobby)
            {
                DrawText(sb, font, "✦ ECLIPSE DUEL ARENA · RULES 2.0 ✦", new Vector2(r.X + 240, r.Y + 34), Color.Gold, 1.25f);
                DrawText(sb, font, $"Record: {fg.DuelsWon}W - {fg.DuelsLost}L  ·  Streak: {fg.WinStreak} (Best {fg.BestStreak})  ·  Eligible Cards: {fg.GetDuelRoster().Count}",
                    new Vector2(r.X + 210, r.Y + 80), Color.Aqua, 0.85f);

                (string key, string name, string reward, Color col)[] tiers =
                {
                    ("npc0", "ROOKIE GOAT", "Reward: 65◆ + Booster Pack", new Color(98, 214, 245)),
                    ("npc1", "CHAMPION GOAT", "Reward: 130◆ + Booster Pack", new Color(245, 208, 122)),
                    ("npc2", "MYTHIC BOSS", "Reward: 260◆ + GOD PACK!", new Color(240, 140, 232))
                };
                for (int i = 0; i < tiers.Length; i++)
                {
                    Rectangle btn = new(r.X + 70 + i * 265, r.Y + 165, 240, 180);
                    sb.Draw(px, btn, new Color(22, 26, 44));
                    DrawBorder(sb, px, btn, tiers[i].col, 3);
                    DrawText(sb, font, tiers[i].name, new Vector2(btn.X + 46, btn.Y + 52), tiers[i].col, 0.95f);
                    DrawText(sb, font, tiers[i].reward, new Vector2(btn.X + 20, btn.Y + 98), Color.White, 0.72f);
                    DrawText(sb, font, "CLICK TO DUEL", new Vector2(btn.X + 58, btn.Y + 136), Color.LightGreen, 0.78f);
                    _buttons[tiers[i].key] = btn;
                }
                DrawText(sb, font, "Duel Rules 2.0: Energy · 13 Elemental Skills · 7 Status Effects · 5 Weathers · Squad Synergy · Overtime!",
                    new Vector2(r.X + 100, r.Bottom - 62), Color.LightGray, 0.78f);
                return;
            }

            if (_screen is Screen.Victory or Screen.Defeat)
            {
                bool win = _screen == Screen.Victory;
                DrawText(sb, font, win ? "★ VICTORY! ★" : "DEFEAT...", new Vector2(r.X + 350, r.Y + 170), win ? Color.Gold : Color.Crimson, 1.8f);
                DrawText(sb, font, win ? $"Earned +{NpcShards[_npcDiff]}◆ Shards & a Pack! (+15s Gold Winner Aura)" : "Earned +15◆ participation Shards.",
                    new Vector2(r.X + 240, r.Y + 250), Color.White, 0.95f);
                Rectangle lobbyR = new(r.X + 350, r.Y + 320, 220, 44);
                DrawBtn(sb, px, font, lobbyR, "BACK TO LOBBY", new Color(28, 38, 60), Color.Gold, Color.White, 0.85f);
                _buttons["lobby"] = lobbyR;
                return;
            }

            // Header bar with Weather & Round & Overtime
            DuelRules.Weather weather = DuelRules.WeatherForRound(_round);
            var wInfo = weather.Info();
            DrawText(sb, font, $"ROUND {_round}", new Vector2(r.X + 20, r.Y + 14), Color.Gold, 0.95f);
            Rectangle wPill = new(r.X + 130, r.Y + 12, 340, 26);
            sb.Draw(px, wPill, new Color(24, 28, 44));
            DrawBorder(sb, px, wPill, wInfo.Color, 2);
            DrawText(sb, font, $"{wInfo.Code} · {wInfo.Label}", new Vector2(wPill.X + 10, wPill.Y + 5), wInfo.Color, 0.76f);

            if (_round >= DuelRules.OvertimeRound)
                DrawText(sb, font, "OVERTIME +35% DMG!", new Vector2(r.X + 490, r.Y + 16), Color.OrangeRed, 0.82f);

            Rectangle rulesR = new(r.Right - 170, r.Y + 10, 114, 28);
            DrawBtn(sb, px, font, rulesR, "RULES [R]", new Color(30, 36, 56), Color.Aqua, Color.White, 0.72f);
            _buttons["rules"] = rulesR;

            // Draw both fighters
            DrawFighter(sb, px, font, new Rectangle(r.X + 20, r.Y + 56, 420, 310), _p, "YOU", true);
            DrawFighter(sb, px, font, new Rectangle(r.Right - 440, r.Y + 56, 420, 310), _e, NpcNames[_npcDiff], false);

            // Battle Log
            sb.Draw(px, new Rectangle(r.X + 20, r.Y + 378, r.Width - 40, 92), new Color(16, 18, 30, 230));
            DrawBorder(sb, px, new Rectangle(r.X + 20, r.Y + 378, r.Width - 40, 92), new Color(72, 82, 116), 1);
            for (int i = 0; i < _log.Count; i++)
                DrawText(sb, font, _log[i], new Vector2(r.X + 32, r.Y + 386 + i * 16), i == 0 ? Color.Gold : Color.Silver, 0.72f);

            // 7-Button Action Bar
            string[] keys = { "strike", "skill", "guard", "stance", "ult", "relay", "summon" };
            string[] labels =
            {
                "STRIKE",
                _p.Card != null ? $"SKILL ({DuelRules.SkillCost}E)" : "SKILL",
                "GUARD (+20E)",
                _p.DefStance ? "STANCE: DEF" : "STANCE: ATK",
                $"ULT ({_p.Ult}%)",
                _p.RelayUsed ? "RELAY (USED)" : "RELAY (50U)",
                "SUMMON"
            };
            int bx = r.X + 20;
            int bw = 114;
            for (int i = 0; i < keys.Length; i++)
            {
                Rectangle br = new(bx + i * (bw + 8), r.Bottom - 62, bw, 42);
                bool enabled = _playerTurn && _p.Card != null;
                if (keys[i] == "skill") enabled &= _p.Energy >= DuelRules.SkillCost && _p.SkillCd == 0;
                if (keys[i] == "ult") enabled &= _p.Ult >= 100;
                if (keys[i] == "relay") enabled &= _p.Ult >= 50 && !_p.RelayUsed;
                DrawBtn(sb, px, font, br, labels[i], enabled ? new Color(28, 38, 66) : new Color(24, 24, 30),
                    enabled ? new Color(245, 208, 122) : Color.DarkGray, enabled ? Color.White : Color.Gray, 0.65f);
                _buttons[keys[i]] = br;
            }

            Rectangle ffR = new(r.Right - 96, r.Bottom - 62, 76, 42);
            DrawBtn(sb, px, font, ffR, "FORFEIT", new Color(76, 22, 28), Color.Crimson, Color.White, 0.64f);
            _buttons["forfeit"] = ffR;

            // Picker Overlay
            if (_screen == Screen.Picker)
            {
                sb.Draw(px, r, new Color(6, 8, 14, 232));
                DrawText(sb, font, _pickerIsRelay ? "SELECT RELAY CARD (50% ULT)" : "SUMMON A CARD TO THE FIELD",
                    new Vector2(r.X + 280, r.Y + 26), Color.Gold, 1.1f);
                var roster = fg.GetDuelRoster();
                for (int i = 0; i < Math.Min(10, roster.Count); i++)
                {
                    CardDefinition c = roster[i];
                    int col = i % 5;
                    int row = i / 5;
                    Rectangle cr = new(r.X + 36 + col * 172, r.Y + 76 + row * 214, 156, 202);
                    int cost = DuelRules.EffectiveSummonCost(c, roster, _p.Energy);
                    bool canAfford = _p.Energy >= cost;
                    sb.Draw(px, new Rectangle(cr.X - 2, cr.Y - 2, cr.Width + 4, cr.Height + 4), canAfford ? c.Rarity.ToColor() : Color.DarkGray);
                    Texture2D tex = ModContent.Request<Texture2D>(c.FrontTexturePath, AssetRequestMode.ImmediateLoad).Value;
                    sb.Draw(tex, new Rectangle(cr.X, cr.Y, cr.Width, 166), canAfford ? Color.White : new Color(110, 110, 120));
                    sb.Draw(px, new Rectangle(cr.X, cr.Y + 166, cr.Width, 36), new Color(18, 22, 36));
                    DrawText(sb, font, $"{cost}E · {c.Element.Code()}", new Vector2(cr.X + 8, cr.Y + 174), canAfford ? Color.Aqua : Color.Red, 0.72f);
                    if (DuelRules.HasSynergy(_p.LastTag, c))
                        DrawText(sb, font, "SYN!", new Vector2(cr.Right - 42, cr.Y + 174), Color.Gold, 0.72f);
                    _pickerCards.Add((cr, c));
                }
                if (_p.Card != null)
                {
                    Rectangle cancelR = new(r.X + 390, r.Bottom - 54, 140, 34);
                    DrawBtn(sb, px, font, cancelR, "CANCEL", new Color(60, 26, 30), Color.Crimson, Color.White, 0.76f);
                    _buttons["cancel_pick"] = cancelR;
                }
            }

            // Rules Cheat-Sheet Overlay
            if (_showRules)
            {
                Rectangle ov = new(r.X + 120, r.Y + 70, r.Width - 240, r.Height - 140);
                sb.Draw(px, ov, new Color(10, 12, 22, 248));
                DrawBorder(sb, px, ov, Color.Gold, 2);
                DrawText(sb, font, "DUEL RULES 2.0 CHEAT SHEET  ([R] to close)", new Vector2(ov.X + 20, ov.Y + 16), Color.Gold, 0.95f);
                DrawText(sb, font, "• Summon Costs: Rare 0E · Ultra 15E · Legend 25E · Mythic 40E · Secret 55E", new Vector2(ov.X + 20, ov.Y + 56), Color.White, 0.75f);
                DrawText(sb, font, "• Energy: Start 50 · Max 100 · +25/turn · Guard +20E · Skill 30E (2t CD)", new Vector2(ov.X + 20, ov.Y + 84), Color.Aqua, 0.75f);
                DrawText(sb, font, "• Stats: DEF mitigates up to 34% · SPD grants Quick-Dodge & +20% Speed Crits", new Vector2(ov.X + 20, ov.Y + 112), Color.LightGreen, 0.75f);
                DrawText(sb, font, "• Squad Synergy: Matching Character tag grants +15% ATK & +15 Energy!", new Vector2(ov.X + 20, ov.Y + 140), Color.Gold, 0.75f);
                DrawText(sb, font, "• Weather shifts every 4 rounds: CLR / SOL / MON / ECL / BLM", new Vector2(ov.X + 20, ov.Y + 168), Color.LightSkyBlue, 0.75f);
                DrawText(sb, font, "• Statuses: BURN · REGEN · CURSE · HASTE · STUN · SHIELD · THORNS", new Vector2(ov.X + 20, ov.Y + 196), new Color(240, 140, 232), 0.75f);
                DrawText(sb, font, "• Win Condition: First to 3 KOs OR 0 LP! Round 12+ = Overtime (+35% DMG)!", new Vector2(ov.X + 20, ov.Y + 224), Color.OrangeRed, 0.75f);
                if (_p.Card != null)
                {
                    var sk = DuelRules.SkillFor(_p.Card.Element);
                    DrawText(sb, font, $"Your Skill [{sk.Name}]: {sk.Desc}", new Vector2(ov.X + 20, ov.Y + 270), sk.Color, 0.80f);
                }
            }
        }

        private static void DrawFighter(SpriteBatch sb, Texture2D px, ReLogic.Graphics.DynamicSpriteFont font, Rectangle box, FighterState st, string owner, bool left)
        {
            sb.Draw(px, box, new Color(20, 24, 38, 235));
            DrawBorder(sb, px, box, st.Card?.Rarity.ToColor() ?? Color.Gray, 2);

            DrawText(sb, font, $"{owner}  ·  KO {st.Kos}/{DuelRules.MaxKos}", new Vector2(box.X + 12, box.Y + 10), Color.Gold, 0.80f);
            DrawBar(sb, px, new Rectangle(box.X + 12, box.Y + 34, box.Width - 24, 16), st.Lp / (float)DuelRules.StartingLp, new Color(98, 214, 245));
            DrawText(sb, font, $"LP {st.Lp}/{DuelRules.StartingLp}", new Vector2(box.X + 18, box.Y + 33), Color.Black, 0.65f);

            if (st.Card != null)
            {
                Texture2D tex = ModContent.Request<Texture2D>(st.Card.FrontTexturePath, AssetRequestMode.ImmediateLoad).Value;
                Rectangle art = new(box.X + 12, box.Y + 60, 128, 170);
                sb.Draw(tex, art, Color.White);

                int sx = box.X + 152;
                DrawText(sb, font, st.Card.Name, new Vector2(sx, box.Y + 62), st.Card.Rarity.ToColor(), 0.78f);
                DrawText(sb, font, $"{st.Card.Element.Label()} · ATK {st.Card.Atk} · SPD {st.Card.Spd}", new Vector2(sx, box.Y + 86), st.Card.Element.ToColor(), 0.68f);

                DrawBar(sb, px, new Rectangle(sx, box.Y + 114, 250, 16), st.Hp / (float)st.Card.Hp, Color.LimeGreen);
                DrawText(sb, font, $"HP {st.Hp}/{st.Card.Hp}", new Vector2(sx + 6, box.Y + 113), Color.Black, 0.62f);

                DrawBar(sb, px, new Rectangle(sx, box.Y + 138, 250, 14), st.Energy / (float)DuelRules.MaxEnergy, Color.Gold);
                DrawText(sb, font, $"EN {st.Energy}/{DuelRules.MaxEnergy}", new Vector2(sx + 6, box.Y + 136), Color.Black, 0.58f);

                DrawBar(sb, px, new Rectangle(sx, box.Y + 160, 250, 14), st.Ult / 100f, new Color(240, 140, 232));
                DrawText(sb, font, $"ULT {st.Ult}%", new Vector2(sx + 6, box.Y + 158), Color.Black, 0.58f);

                // Live status tags
                List<string> tags = new();
                if (st.Shield > 0) tags.Add($"SHD:{st.Shield}");
                if (st.Burn > 0) tags.Add($"BRN:{st.Burn}");
                if (st.Regen > 0) tags.Add($"REG:{st.Regen}");
                if (st.Curse > 0) tags.Add($"CRS:{st.Curse}");
                if (st.Haste > 0) tags.Add($"HST:{st.Haste}");
                if (st.Stun) tags.Add("STUN");
                if (st.Thorns) tags.Add("THRNS");
                if (st.Guard) tags.Add("GRD");
                if (st.Synergy) tags.Add("SYN");
                DrawText(sb, font, string.Join(" ", tags), new Vector2(sx, box.Y + 190), Color.Yellow, 0.68f);
            }
        }

        private static void DrawBar(SpriteBatch sb, Texture2D px, Rectangle r, float pct, Color fill)
        {
            sb.Draw(px, r, new Color(28, 30, 42));
            int fw = (int)(r.Width * Math.Clamp(pct, 0f, 1f));
            if (fw > 0) sb.Draw(px, new Rectangle(r.X, r.Y, fw, r.Height), fill);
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
