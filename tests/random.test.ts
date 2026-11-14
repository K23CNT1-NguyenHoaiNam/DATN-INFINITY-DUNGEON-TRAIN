import { describe, it, expect } from 'vitest';
import { SeededRandom, generateRunSeed } from '../src/utils/Random';

describe('SeededRandom', () => {
  it('same seed should produce same sequence', () => {
    const rng1 = new SeededRandom(42);
    const rng2 = new SeededRandom(42);

    const seq1 = Array.from({ length: 10 }, () => rng1.next());
    const seq2 = Array.from({ length: 10 }, () => rng2.next());

    expect(seq1).toEqual(seq2);
  });

  it('different seeds should produce different sequences', () => {
    const rng1 = new SeededRandom(42);
    const rng2 = new SeededRandom(99);

    const val1 = rng1.next();
    const val2 = rng2.next();

    expect(val1).not.toBe(val2);
  });

  it('nextInt should return values in range [min, max]', () => {
    const rng = new SeededRandom(123);
    for (let i = 0; i < 100; i++) {
      const val = rng.nextInt(1, 6);
      expect(val).toBeGreaterThanOrEqual(1);
      expect(val).toBeLessThanOrEqual(6);
    }
  });

  it('nextFloat should return values in range [min, max)', () => {
    const rng = new SeededRandom(456);
    for (let i = 0; i < 100; i++) {
      const val = rng.nextFloat(0, 1);
      expect(val).toBeGreaterThanOrEqual(0);
      expect(val).toBeLessThan(1);
    }
  });

  it('pick should return elements from the array', () => {
    const rng = new SeededRandom(789);
    const arr = ['a', 'b', 'c'];
    for (let i = 0; i < 20; i++) {
      const val = rng.pick(arr);
      expect(arr).toContain(val);
    }
  });

  it('pick should throw on empty array', () => {
    const rng = new SeededRandom(1);
    expect(() => rng.pick([])).toThrow();
  });

  it('shuffle should preserve all elements', () => {
    const rng = new SeededRandom(321);
    const arr = [1, 2, 3, 4, 5];
    const shuffled = rng.shuffle([...arr]);
    expect(shuffled.sort()).toEqual(arr.sort());
  });

  it('chance(1) should always return true', () => {
    const rng = new SeededRandom(111);
    for (let i = 0; i < 20; i++) {
      expect(rng.chance(1)).toBe(true);
    }
  });

  it('chance(0) should always return false', () => {
    const rng = new SeededRandom(222);
    for (let i = 0; i < 20; i++) {
      expect(rng.chance(0)).toBe(false);
    }
  });
});

describe('generateRunSeed', () => {
  it('should return a positive integer', () => {
    const seed = generateRunSeed();
    expect(seed).toBeGreaterThan(0);
    expect(Number.isInteger(seed)).toBe(true);
  });
});
