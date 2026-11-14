# Architecture

## Overview

Infinite Dungeon Rail follows a **scene-based architecture** powered by Phaser 4.

```
BootScene → PreloadScene → MenuScene → RunScene ⇄ UpgradeScene
                                          ↓
                                     GameOverScene → MenuScene
```

## Scene Responsibilities

| Scene | Purpose |
|-------|---------|
| **BootScene** | Sets rendering defaults (nearest-neighbor), transitions immediately |
| **PreloadScene** | Loads/generates all assets, shows loading bar |
| **MenuScene** | Main menu UI (Start, How To Play, Credits) |
| **RunScene** | Core gameplay loop (movement, combat, rooms, XP) |
| **UpgradeScene** | Level-up overlay (3 upgrade choices) |
| **GameOverScene** | Run results, save best score, restart options |

## Data Flow

### RunState (Temporary)
All gameplay data lives in `RunState`. It is created fresh every run and discarded on death.
**Nothing from RunState is written to localStorage.**

### PersistentData (localStorage)
Only `bestScore`, `bestCarriage`, and `settings` persist.

## Key Systems

### Combat
- Player auto-attacks when stationary
- Projectiles use Phaser physics overlap detection
- Damage, crit, knockback, piercing are data-driven

### Difficulty
- All scaling formulas live in `src/data/balancing.ts`
- Enemy HP, damage, speed, and count scale per carriage
- Elite and boss encounters are interval-based

### Upgrades
- Weighted random selection respecting rarity
- Stack limits per upgrade
- Effects modify `RunState.playerStats` multiplicatively or additively

### Room Generation
- Hand-authored templates in `src/data/rooms.ts`
- Template selected based on carriage number and RNG
- Walls, floor, decorations, enemy slots, entry/exit points

## Seeded Randomness

Each run has a deterministic seed (Mulberry32 PRNG).
Same seed → same room sequence, enemy composition, upgrade choices.
