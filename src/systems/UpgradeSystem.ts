import type { UpgradeConfig } from '../types/GameTypes';
import { UpgradeRarity } from '../types/GameTypes';
import { ALL_UPGRADES, RARITY_WEIGHTS, SOUL_KNIGHT_BUFFS } from '../data/upgrades';
import { UPGRADES_PER_LEVEL } from '../game/GameConstants';
import { SeededRandom } from '../utils/Random';
import type { RunState } from './RunState';

/**
 * Selects random upgrades for level-up choices,
 * respecting rarity weights and stack limits.
 */
export class UpgradeSystem {

  /** Select N random upgrades using the run's seeded RNG */
  static selectUpgrades(
    rng: SeededRandom,
    runState: RunState,
    count: number = UPGRADES_PER_LEVEL
  ): UpgradeConfig[] {
    // Filter out maxed upgrades
    const available = ALL_UPGRADES.filter(upgrade => {
      const active = runState.data.activeUpgrades.find(
        u => u.upgradeId === upgrade.id
      );
      return !active || active.stacks < upgrade.maxStacks;
    });

    if (available.length === 0) return [];
    if (available.length <= count) return [...available];

    // Weighted random selection
    const selected: UpgradeConfig[] = [];
    const pool = [...available];

    for (let i = 0; i < count && pool.length > 0; i++) {
      const totalWeight = pool.reduce(
        (sum, u) => sum + (RARITY_WEIGHTS[u.rarity] || 1),
        0
      );

      let roll = rng.nextFloat(0, totalWeight);
      let chosen: UpgradeConfig | null = null;
      let chosenIndex = 0;

      for (let j = 0; j < pool.length; j++) {
        roll -= (RARITY_WEIGHTS[pool[j].rarity] || 1);
        if (roll <= 0) {
          chosen = pool[j];
          chosenIndex = j;
          break;
        }
      }

      if (!chosen) {
        chosen = pool[pool.length - 1];
        chosenIndex = pool.length - 1;
      }

      selected.push(chosen);
      pool.splice(chosenIndex, 1);
    }

    return selected;
  }

  /**
   * Selects 3 Soul Knight Milestone Buffs (offered every 5 levels)
   */
  static selectMilestoneBuffs(
    rng: SeededRandom,
    runState: RunState,
    count: number = 3
  ): UpgradeConfig[] {
    const available = SOUL_KNIGHT_BUFFS.filter(buff => !runState.hasUpgrade(buff.id));
    if (available.length === 0) {
      // If player somehow acquired all milestone buffs, fallback to normal upgrades
      return this.selectUpgrades(rng, runState, count);
    }
    if (available.length <= count) return [...available];

    const pool = [...available];
    const selected: UpgradeConfig[] = [];
    for (let i = 0; i < count && pool.length > 0; i++) {
      const idx = rng.nextInt(0, pool.length - 1);
      selected.push(pool[idx]);
      pool.splice(idx, 1);
    }
    return selected;
  }
}
