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

## Download & Installers ([Latest Release](https://github.com/youngtoaster/fatgoats-tcg-terraria/releases/latest))

| Installer | Who It's For | What It Does |
| :--- | :--- | :--- |
| **`FatGoatsTCG-ModInstaller.exe`** (or `Install-ModOnly.bat`) | **Already have tModLoader 1.4.4** | Downloads the latest pre-built `FatGoatsTCG.tmod` into `Mods\`, auto-enables it in `enabled.json`, and offers optional `ModSources` copy. |
| **`FatGoatsTCG-FullSetup.exe`** (or `Install-FatGoatsTCG.bat`) | **First-time / Everything setup** | Detects Terraria (Steam/GOG), installs **.NET 8.0 SDK**, finds/installs **tModLoader 1.4.4** (Steam or GitHub), downloads & enables `FatGoatsTCG.tmod`, and falls back to compiling from source if needed. |
| **`FatGoatsTCG.tmod`** | **Manual install** | Drop directly into `Documents\My Games\Terraria\tModLoader\Mods\`. |

**PowerShell one-liners (no clone needed):**
- **Mod Only:**
  ```powershell
  iwr https://raw.githubusercontent.com/youngtoaster/fatgoats-tcg-terraria/main/installer/Install-FatGoatsTCG-ModOnly.ps1 -OutFile "$env:TEMP\Install-FatGoatsTCG-ModOnly.ps1"; & "$env:TEMP\Install-FatGoatsTCG-ModOnly.ps1" -Gui
  ```
- **Everything (Full Setup):**
  ```powershell
  iwr https://raw.githubusercontent.com/youngtoaster/fatgoats-tcg-terraria/main/installer/Install-FatGoatsTCG.ps1 -OutFile "$env:TEMP\Install-FatGoatsTCG.ps1"; & "$env:TEMP\Install-FatGoatsTCG.ps1" -Gui
  ```

**Flags:** `-Gui` (windowed), `-Cli` (terminal), `-DryRun` (preview only), `-IncludeSource` (Mod-Only), `-UseGitHubTML` (Full Setup), `-Silent`, `-SkipLaunch`.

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
