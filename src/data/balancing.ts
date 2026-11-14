import type { DifficultyParams } from '../types/GameTypes';

/**
 * Difficulty scaling constants.
 * All tuning values live here — not scattered across game code.
 */

/** HP scaling per carriage (multiplicative) */
export const ENEMY_HP_SCALE_PER_CARRIAGE = 0.14;

/** Damage scaling per carriage */
export const ENEMY_DAMAGE_SCALE_PER_CARRIAGE = 0.12;

/** Speed scaling per carriage (capped) */
export const ENEMY_SPEED_SCALE_PER_CARRIAGE = 0.025;
export const ENEMY_SPEED_SCALE_CAP = 2.0;

/** Enemy count scaling per carriage */
export const ENEMY_COUNT_SCALE_PER_CARRIAGE = 0.10;

/** Elite appearance chance increase per carriage */
export const ELITE_CHANCE_PER_CARRIAGE = 0.03;
export const ELITE_CHANCE_CAP = 0.5;

/** Boss HP multiplier relative to carriage difficulty */
export const BOSS_HP_MULTIPLIER = 8.0;
export const BOSS_DAMAGE_MULTIPLIER = 2.5;

/** XP per level formula: base * (scaling ^ level) */
export const XP_BASE = 20;
export const XP_SCALING = 1.25;

/** Calculate difficulty params for a given carriage number */
export function getDifficultyForCarriage(carriage: number): DifficultyParams {
  const c = Math.max(0, carriage - 1);
  const extraScaling = c > 4 ? Math.pow(c - 4, 1.15) * 0.04 : 0;
  return {
    enemyHpMultiplier: 1 + c * ENEMY_HP_SCALE_PER_CARRIAGE + extraScaling,
    enemyDamageMultiplier: 1 + c * ENEMY_DAMAGE_SCALE_PER_CARRIAGE + extraScaling * 0.8,
    enemySpeedMultiplier: Math.min(
      1 + c * ENEMY_SPEED_SCALE_PER_CARRIAGE,
      ENEMY_SPEED_SCALE_CAP
    ),
    enemyCountMultiplier: 1 + c * ENEMY_COUNT_SCALE_PER_CARRIAGE,
    eliteChance: Math.min(
      c * ELITE_CHANCE_PER_CARRIAGE,
      ELITE_CHANCE_CAP
    ),
  };
}

/** Calculate XP needed for a given level */
export function xpForLevel(level: number): number {
  return Math.floor(XP_BASE * Math.pow(XP_SCALING, level - 1));
}
