import { describe, it, expect } from 'vitest';

/**
 * Pure damage calculation tests.
 */
describe('Damage Calculation', () => {
  function calculateDamage(
    baseDamage: number,
    damageMultiplier: number,
    isCrit: boolean,
    critMultiplier: number
  ): number {
    const raw = baseDamage * damageMultiplier;
    return Math.floor(isCrit ? raw * critMultiplier : raw);
  }

  it('base damage with no multiplier', () => {
    expect(calculateDamage(12, 1.0, false, 1.5)).toBe(12);
  });

  it('damage with multiplier', () => {
    expect(calculateDamage(12, 1.15, false, 1.5)).toBe(13);
  });

  it('critical hit should multiply damage', () => {
    expect(calculateDamage(12, 1.0, true, 1.5)).toBe(18);
  });

  it('damage should be floored to integer', () => {
    // 12 * 1.15 = 13.8, floor = 13
    expect(calculateDamage(12, 1.15, false, 1.5)).toBe(13);
  });

  it('crit with damage multiplier', () => {
    // 12 * 1.3 * 2.0 = 31.2, floor = 31
    expect(calculateDamage(12, 1.3, true, 2.0)).toBe(31);
  });
});
