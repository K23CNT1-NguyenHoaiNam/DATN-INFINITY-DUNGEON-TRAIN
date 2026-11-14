# Infinite Dungeon Rail

A browser-based 2D pixel-art **Endless Run + RPG + Roguelite** combat game built with **Phaser 4** and **TypeScript**.

## Concept

Board an impossible train where every carriage is a dungeon. Survive as many carriages as possible, defeat enemies, level up with temporary upgrades, and face increasingly surreal challenges. All progress is lost on death — only your skill persists.

## Technology

| Component | Version |
|-----------|---------|
| Phaser | 4.2.1 |
| TypeScript | 5.6+ |
| Vite | 6.x |
| Vitest | 3.x |
| Node.js | 24.x |

## Getting Started

### Install
```bash
npm install
```

### Development Server
```bash
npm run dev
```
Opens at [http://localhost:3000](http://localhost:3000).

### Type Check
```bash
npm run typecheck
```

### Run Tests
```bash
npm test
```

### Production Build
```bash
npm run build
```

### Preview Production Build
```bash
npm run preview
```

## Controls

| Key | Action |
|-----|--------|
| WASD / Arrow Keys | Move |
| Stop moving | Auto-attack nearest enemy |
| ESC | Pause / Resume |

## Game Rules

- **Survive** as many train carriages as possible
- Each carriage is a combat arena — defeat all enemies to unlock the exit
- **Level up** by collecting XP — choose 1 of 3 temporary upgrades
- **Death is permanent** — all upgrades, XP, weapons, and items are lost
- Only **best score** and **best carriage** persist between runs
- No permanent stat upgrades exist

## Architecture

```
src/
├── main.ts              # Phaser 4 game initialization
├── game/                # Config and constants
├── scenes/              # Boot, Preload, Menu, Run, Upgrade, GameOver
├── systems/             # RunState, Difficulty, Upgrades
├── data/                # Enemies, weapons, upgrades, rooms, balancing
├── types/               # TypeScript type definitions
└── utils/               # Random, Math, Storage, ObjectPool
```

See [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) for detailed architecture documentation.

## Asset Credits

All placeholder art is generated programmatically at runtime.
See [docs/ASSETS.md](docs/ASSETS.md) for external asset documentation.

## License

This is a student project. All original code, art, and design are proprietary.
Do not redistribute without permission.
