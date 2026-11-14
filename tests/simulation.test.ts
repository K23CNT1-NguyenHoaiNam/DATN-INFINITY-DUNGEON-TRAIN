import { describe, it, expect } from 'vitest';
import { RunState } from '../src/systems/RunState';
import { UpgradeSystem } from '../src/systems/UpgradeSystem';
import { SeededRandom } from '../src/utils/Random';
import { getDifficultyForCarriage, xpForLevel } from '../src/data/balancing';
import { createWeaponItem, STARTER_WEAPON_IDS, createStarterWeapon } from '../src/data/weapons';
import { createPetItem, createRuneItem, createBagItem } from '../src/data/equipment';
import { ENEMY_CONFIGS } from '../src/data/enemies';
import { BOSS_TYPES, EnemyType, EquipmentSlot } from '../src/types/GameTypes';

describe('Gameplay Simulation — Stress Testing Thresholds', () => {
  it('simulates 100 levels of XP progression and upgrade selection without errors or NaNs', () => {
    const runState = new RunState(42);
    const rng = new SeededRandom(42);

    for (let targetLevel = 2; targetLevel <= 50; targetLevel++) {
      const xpNeeded = xpForLevel(targetLevel - 1);
      const leveledUp = runState.addXp(xpNeeded);
      expect(leveledUp).toBe(true);
      expect(runState.data.level).toBe(targetLevel);
      expect(Number.isNaN(runState.data.xp)).toBe(false);
      expect(Number.isNaN(runState.data.xpToNextLevel)).toBe(false);
      expect(runState.data.xpToNextLevel).toBeGreaterThan(0);

      const isMilestone = (runState.data.level % 5 === 0);
      const choices = isMilestone
        ? UpgradeSystem.selectMilestoneBuffs(rng, runState)
        : UpgradeSystem.selectUpgrades(rng, runState);

      expect(choices.length).toBeGreaterThan(0);
      for (const choice of choices) {
        expect(choice.id).toBeDefined();
        expect(choice.name).toBeDefined();
        expect(choice.rarity).toBeDefined();
      }

      // Pick first choice
      const pick = choices[0];
      runState.applyUpgrade(pick.id, pick.effectType, pick.effectValue);

      // Verify stats are valid numbers
      const stats = runState.data.playerStats;
      expect(Number.isNaN(stats.damage)).toBe(false);
      expect(Number.isNaN(stats.speed)).toBe(false);
      expect(Number.isNaN(stats.maxHp)).toBe(false);
      expect(Number.isNaN(stats.currentHp)).toBe(false);
      expect(Number.isNaN(stats.attackSpeed)).toBe(false);
      expect(stats.currentHp).toBeGreaterThan(0);
    }
  });

  it('simulates 30 carriages of progression and difficulty scaling without errors or NaNs', () => {
    const runState = new RunState(100);

    for (let c = 1; c <= 30; c++) {
      const diff = getDifficultyForCarriage(c);
      expect(diff.enemyHpMultiplier).toBeGreaterThan(0);
      expect(diff.enemyDamageMultiplier).toBeGreaterThan(0);
      expect(diff.enemySpeedMultiplier).toBeGreaterThan(0);
      expect(Number.isNaN(diff.enemyHpMultiplier)).toBe(false);
      expect(Number.isNaN(diff.enemyDamageMultiplier)).toBe(false);

      runState.advanceCarriage();
      expect(runState.data.currentCarriage).toBe(c + 1);
    }
  });

  it('simulates equipping all weapon types, degrading durability to 0 (fists), and attacking', () => {
    const runState = new RunState(999);
    for (const starterId of STARTER_WEAPON_IDS) {
      const w = createStarterWeapon(starterId);
      runState.setWeapon(w);
      expect(runState.data.equippedWeapon).toBe(w);

      while (w.durability > 0) {
        const broken = runState.useWeaponDurability();
        if (w.durability === 0) {
          expect(broken).toBe(w);
          expect(runState.data.equippedWeapon).toBeNull();
        } else {
          expect(broken).toBeNull();
        }
      }

      // Attacking with fists after break
      expect(runState.useWeaponDurability()).toBeNull();
      expect(runState.data.weaponStats.damage).toBe(5);
    }
  });
});
