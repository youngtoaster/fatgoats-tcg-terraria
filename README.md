<p align="center">
  <img src="docs/logo.png" alt="FatGoats TCG Logo" width="280" />
</p>

# FatGoats TCG — Terraria (tModLoader 1.4.4) Port

Faithful Terraria port of [`youngtoaster/fatgoats-tcg-forge`](https://github.com/youngtoaster/fatgoats-tcg-forge) **v20.0.0**!

## What's Ported
- **All 48 Unique Trading Cards** with the original `512×684` card artwork, `card_back.png`, animated holographic **Foil** sheen, **PSA 1–10** slab grading, **4 Card Sleeves**, **Prismatic ★1–★3 Prestige**, flipping, and exact stats/quotes/lore/abilities.
- **Duel Rules 2.0 Arena (`DuelUI.cs` & `DuelRules.cs`)**:
  - Energy system (`50` start, `100` max, `+25`/turn, Guard `+20E`), rarity summon costs with anti-softlock
  - All 4 stats active (`DEF` mitigation up to `34%`, `SPD` Quick-Dodge & `+20%` Speed Crits)
  - All **13 elemental `SKILL`s**, **7 status effects** (`BURN`, `REGEN`, `CURSE`, `HASTE`, `STUN`, `SHIELD`, `THORNS`), **5 dynamic Weathers** (`CLR`/`SOL`/`MON`/`ECL`/`BLM`), **Squad Tag Synergy**, **Relay**, **Sudden-Death Overtime (Round 12+)**, and **Rookie Goat / Champion Goat / Mythic Boss** AI rivals!
- **Collector's Vault Binder (`B`)**: Browse all 48 cards with real artwork, filter tabs (`ALL`, `OWNED`, `MISSING`, `FOIL`, `SQUAD`), pagination, lore/quest inspector, Squad management, Companion summon, and Shard crafting.
- **Elemental Relic Staff**: Right-click to socket any card, hold for **48 card-specific Terraria passive buffs**, left-click to fire elemental **Relic Blasts** (with **Ultimate Sky Finishers** on Mythic/Secret Rares!).
- **Booster, God & Chaos Packs** with overhead **Sky Showcase** 3-card explosion reveals.
- **Grading, Tools & Spectacle Items**: Grading Slab, Golden Master Slab, Card Restorer, Foil Spray, Card Sleeve, Card Cracker, Card Duplicator, Shard Pouch, Merchant Summon Bell, Card Magnet, Confetti Cannon, **Supply Airdrop Flare**, **3-Stage Scratch-Off Ticket**, **Cosmic Card Meteor Beacon**, **Orbiting Magnetic Card Holo-Drone**, **Astral Crown**, and **Admin Tome**.
- **Eclipse Coliseum Stadium Kit & 27 Placeable Arena/Arcade Tiles**: Auto-builds a 31×16 physical stadium around a central Eclipse Duel Arena, plus interactive Vending Stand, Gacha Machine, Fusion Anvil, Claw Machine, Wheel of Goats, Foil Infusion Chamber, Dragon Summon Altar, Prismatic Prestige Shrine, Daily Streak Kiosk, and Collector's Hall decor!
- **Wandering Card Merchant Town NPC**: Custom pixel-art spritesheet + Coin Shop + Shard Exchange UI!
- **Quests & Boss Drops**: Holding card-themed Terraria items (or reaching Space height / defeating monsters while crouching) unlocks cards with sky celebrations; Terraria bosses drop Booster Packs, Grading Slabs, chance at God Packs, and `+100◆` Goat Shards!

## Controls
- **`B`** — Open Collector's Vault Binder
- **`R`** — Flip held card / Toggle Duel Rules 2.0 cheat-sheet inside duels
- **`G`** (or **Shift + Right-Click** holding a card) — Summon / Recall floating World Companion

## One-Click All-in-One Installer (Recommended)
Download **`FatGoatsTCG-Setup.exe`** from [Releases](https://github.com/youngtoaster/fatgoats-tcg-terraria/releases/latest) (or run **`Install-FatGoatsTCG.bat`** from the repo) to open the dark gold-trimmed FatGoats TCG Installer GUI — it automatically:
1. Detects your **Terraria** installation across all Steam libraries & GOG (requires a legitimate copy of Terraria; opens Steam if missing).
2. Installs **Microsoft .NET 8.0 SDK** (`winget` or official Microsoft `dotnet-install.ps1` fallback) if missing.
3. Detects **tModLoader 1.4.4** (or installs it via Steam's free `steam://install/1281930`, or optionally downloads the official standalone release from GitHub).
4. Installs `FatGoatsTCG` into `Documents\My Games\Terraria\tModLoader\ModSources\FatGoatsTCG`.
5. Auto-enables `FatGoatsTCG` in `Mods\enabled.json`.
6. Compiles `FatGoatsTCG.tmod` with tModLoader's compiler and offers a one-click **Launch tModLoader** button!

**Or run from PowerShell (no clone needed):**
```powershell
iwr https://raw.githubusercontent.com/youngtoaster/fatgoats-tcg-terraria/main/installer/Install-FatGoatsTCG.ps1 -OutFile "$env:TEMP\Install-FatGoatsTCG.ps1"; & "$env:TEMP\Install-FatGoatsTCG.ps1" -Gui
```

**Installer Flags:** `-Gui` (windowed), `-Cli` (terminal), `-DryRun` (preview only), `-UseGitHubTML` (prefer official GitHub standalone tModLoader), `-Silent`, `-SkipLaunch`.

## Manual Build & Play in Terraria (tModLoader 1.4.4)
1. Install **Terraria** and **tModLoader (1.4.4)** on Steam (and launch tModLoader once so it generates `tModLoader.targets`).
2. Copy the `FatGoatsTCG` folder into:
   ```
   %USERPROFILE%\Documents\My Games\Terraria\tModLoader\ModSources\FatGoatsTCG
   ```
3. In tModLoader, go to **Workshop → Develop Mods → FatGoats TCG → Build + Reload**!
   - Or via CLI from your tModLoader install directory:
     ```powershell
     dotnet tModLoader.dll -build "$env:USERPROFILE\Documents\My Games\Terraria\tModLoader\ModSources\FatGoatsTCG"
     ```
4. Enter a world — you'll automatically receive a starter **Collector's Vault Binder** and **Booster Pack**!
