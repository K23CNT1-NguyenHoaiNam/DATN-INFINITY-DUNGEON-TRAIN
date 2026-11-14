/**
 * Game-wide constants. Central source of truth for magic numbers.
 */

// === Display ===
export const GAME_WIDTH = 960;
export const GAME_HEIGHT = 540;

// === Player ===
export const PLAYER_BASE_HP = 100;
export const PLAYER_BASE_SPEED = 120;
export const PLAYER_SPRITE_SIZE = 24;
export const PLAYER_HITBOX_SIZE = 16;

// === Combat ===
export const DEFAULT_CRIT_CHANCE = 0.05;
export const DEFAULT_CRIT_MULTIPLIER = 1.5;
export const INVULNERABILITY_DURATION = 500; // ms

// === XP ===
export const BASE_XP_TO_LEVEL = 20;
export const XP_LEVEL_SCALING = 1.25;

// === Room ===
export const ROOM_TILE_SIZE = 16;
export const ROOM_MIN_WIDTH = 15; // in tiles
export const ROOM_MIN_HEIGHT = 10;

// === Difficulty ===
export const BOSS_INTERVAL = 10; // every N carriages
export const ELITE_START_CARRIAGE = 5;

// === Upgrades ===
export const UPGRADES_PER_LEVEL = 3;

// === Debug ===
export const DEBUG_MODE: boolean = import.meta.env.DEV;
