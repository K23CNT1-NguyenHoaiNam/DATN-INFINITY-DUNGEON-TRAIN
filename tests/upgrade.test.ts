import { describe, it, expect } from 'vitest';
import { RunState } from '../src/systems/RunState';
import { PLAYER_BASE_HP, PLAYER_BASE_SPEED } from '../src/game/GameConstants';

describe('RunState', () => {
  it('should create fresh state with base stats', () => {
    const run = new RunState(42);
    const stats = run.data.playerStats;

    expect(stats.maxHp).toBe(PLAYER_BASE_HP);
    expect(stats.currentHp).toBe(PLAYER_BASE_HP);
    expect(stats.speed).toBe(PLAYER_BASE_SPEED);
    expect(run.data.level).toBe(1);
    expect(run.data.xp).toBe(0);
    expect(run.data.currentCarriage).toBe(1);
    expect(run.data.score).toBe(0);
    expect(run.data.activeUpgrades).toHaveLength(0);
  });

  it('death -> new RunState should restore base stats', () => {
    const run1 = new RunState(42);

    // Simulate progression
    run1.applyUpgrade('damage_up', 'damage', 0.15);
    run1.applyUpgrade('move_speed_up', 'speed', 0.12);
    run1.addXp(50);
    run1.addScore(500);
    run1.data.currentCarriage = 15;

    // Verify modified
    expect(run1.data.playerStats.damage).not.toBe(1.0);
    expect(run1.data.score).toBe(500);

    // "Death" — create entirely new RunState
    const run2 = new RunState(99);

    // Verify fresh
    expect(run2.data.playerStats.maxHp).toBe(PLAYER_BASE_HP);
    expect(run2.data.playerStats.currentHp).toBe(PLAYER_BASE_HP);
    expect(run2.data.playerStats.speed).toBe(PLAYER_BASE_SPEED);
    expect(run2.data.playerStats.damage).toBe(1.0);
    expect(run2.data.level).toBe(1);
    expect(run2.data.xp).toBe(0);
    expect(run2.data.currentCarriage).toBe(1);
    expect(run2.data.score).toBe(0);
    expect(run2.data.activeUpgrades).toHaveLength(0);
  });

  it('addXp should return true on level up', () => {
    const run = new RunState(42);
    const xpNeeded = run.data.xpToNextLevel;

    const leveledUp = run.addXp(xpNeeded);
    expect(leveledUp).toBe(true);
    expect(run.data.level).toBe(2);
  });

  it('addXp should not level up on insufficient XP', () => {
    const run = new RunState(42);

    const leveledUp = run.addXp(5);
    expect(leveledUp).toBe(false);
    expect(run.data.level).toBe(1);
  });

  it('takeDamage should reduce HP and return true on death', () => {
    const run = new RunState(42);
    
    const died = run.takeDamage(50);
    expect(died).toBe(false);
    expect(run.data.playerStats.currentHp).toBe(50);

    const died2 = run.takeDamage(50);
    expect(died2).toBe(true);
    expect(run.data.playerStats.currentHp).toBe(0);
  });

  it('heal should cap at maxHp', () => {
    const run = new RunState(42);
    run.takeDamage(30);
    run.heal(100);

    expect(run.data.playerStats.currentHp).toBe(PLAYER_BASE_HP);
  });

  it('advanceCarriage should increment counters', () => {
    const run = new RunState(42);
    run.advanceCarriage();

    expect(run.data.currentCarriage).toBe(2);
    expect(run.data.carriagesCleared).toBe(1);
  });

  it('isBossCarriage should return true every 10 carriages', () => {
    const run = new RunState(42);
    expect(run.isBossCarriage()).toBe(false);

    run.data.currentCarriage = 10;
    expect(run.isBossCarriage()).toBe(true);

    run.data.currentCarriage = 20;
    expect(run.isBossCarriage()).toBe(true);

    run.data.currentCarriage = 15;
    expect(run.isBossCarriage()).toBe(false);
  });
});
