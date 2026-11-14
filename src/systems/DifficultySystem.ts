import type { DifficultyParams } from '../types/GameTypes';
import { getDifficultyForCarriage } from '../data/balancing';

/**
 * Manages difficulty scaling based on current carriage.
 */
export class DifficultySystem {
  private currentParams: DifficultyParams;

  constructor(carriage: number = 1) {
    this.currentParams = getDifficultyForCarriage(carriage);
  }

  /** Update difficulty for a new carriage */
  updateForCarriage(carriage: number): void {
    this.currentParams = getDifficultyForCarriage(carriage);
  }

  /** Get current difficulty params */
  getParams(): DifficultyParams {
    return { ...this.currentParams };
  }

  /** Scale an enemy's base HP */
  scaleEnemyHp(baseHp: number): number {
    return Math.ceil(baseHp * this.currentParams.enemyHpMultiplier);
  }

  /** Scale an enemy's base damage */
  scaleEnemyDamage(baseDamage: number): number {
    return Math.ceil(baseDamage * this.currentParams.enemyDamageMultiplier);
  }

  /** Scale an enemy's base speed */
  scaleEnemySpeed(baseSpeed: number): number {
    return Math.round(baseSpeed * this.currentParams.enemySpeedMultiplier);
  }

  /** Get base enemy count scaled */
  scaleEnemyCount(baseCount: number): number {
    return Math.ceil(baseCount * this.currentParams.enemyCountMultiplier);
  }

  /** Check if this carriage should have an elite */
  shouldSpawnElite(): boolean {
    return Math.random() < this.currentParams.eliteChance;
  }
}
