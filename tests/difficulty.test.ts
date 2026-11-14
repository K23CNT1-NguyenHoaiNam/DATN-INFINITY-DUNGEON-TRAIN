import { describe, it, expect } from 'vitest';
import { getDifficultyForCarriage, xpForLevel } from '../src/data/balancing';

describe('Difficulty Scaling', () => {
  it('carriage 1 should have base multipliers', () => {
    const params = getDifficultyForCarriage(1);
    expect(params.enemyHpMultiplier).toBe(1);
    expect(params.enemyDamageMultiplier).toBe(1);
    expect(params.enemySpeedMultiplier).toBe(1);
    expect(params.enemyCountMultiplier).toBe(1);
    expect(params.eliteChance).toBe(0);
  });

  it('difficulty should increase with carriage number', () => {
    const params5 = getDifficultyForCarriage(5);
    const params10 = getDifficultyForCarriage(10);

    expect(params10.enemyHpMultiplier).toBeGreaterThan(params5.enemyHpMultiplier);
    expect(params10.enemyDamageMultiplier).toBeGreaterThan(params5.enemyDamageMultiplier);
    expect(params10.eliteChance).toBeGreaterThan(params5.eliteChance);
  });

  it('enemy speed should be capped at 2.0x', () => {
    const params = getDifficultyForCarriage(200);
    expect(params.enemySpeedMultiplier).toBeLessThanOrEqual(2.0);
  });

  it('elite chance should be capped at 50%', () => {
    const params = getDifficultyForCarriage(200);
    expect(params.eliteChance).toBeLessThanOrEqual(0.5);
  });
});

describe('XP Level Formula', () => {
  it('level 1 should require 20 XP', () => {
    expect(xpForLevel(1)).toBe(20);
  });

  it('XP requirement should increase with level', () => {
    expect(xpForLevel(2)).toBeGreaterThan(xpForLevel(1));
    expect(xpForLevel(5)).toBeGreaterThan(xpForLevel(3));
  });

  it('XP values should be integers', () => {
    for (let i = 1; i <= 20; i++) {
      expect(Number.isInteger(xpForLevel(i))).toBe(true);
    }
  });
});
