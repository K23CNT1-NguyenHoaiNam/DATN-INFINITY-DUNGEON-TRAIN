import { describe, it, expect } from 'vitest';
import { RunState } from '../src/systems/RunState';
import { createWeaponItem, getMaxRuneSockets } from '../src/data/weapons';
import { createRuneItem, createPetItem, PET_CONFIGS } from '../src/data/equipment';
import { ENEMY_CONFIGS } from '../src/data/enemies';
import { BOSS_TYPES, EnemyType, EquipmentConfig } from '../src/types/GameTypes';

describe('RunState Score & XP NaN Protection', () => {
  it('addScore rejects NaN, undefined, and non-positive numbers', () => {
    const run = new RunState(12345);
    const initialScore = run.data.score;

    run.addScore(NaN);
    expect(run.data.score).toBe(initialScore);

    run.addScore(undefined as unknown as number);
    expect(run.data.score).toBe(initialScore);

    run.addScore(-10);
    expect(run.data.score).toBe(initialScore);

    run.addScore(100);
    expect(run.data.score).toBe(initialScore + 100);
  });

  it('addXp rejects NaN, undefined, and non-positive numbers', () => {
    const run = new RunState(12345);
    const initialXp = run.data.xp;

    expect(run.addXp(NaN)).toBe(false);
    expect(run.data.xp).toBe(initialXp);

    expect(run.addXp(undefined as unknown as number)).toBe(false);
    expect(run.data.xp).toBe(initialXp);

    expect(run.addXp(-5)).toBe(false);
    expect(run.data.xp).toBe(initialXp);

    expect(run.addXp(10)).toBe(false); // 10 < xpToNextLevel
    expect(run.data.xp).toBe(initialXp + 10);
  });
});

describe('Weapon Rune Sockets & Unsocketing System', () => {
  it('max rune sockets matches rarity requirements', () => {
    expect(getMaxRuneSockets('COMMON')).toBe(1);
    expect(getMaxRuneSockets('UNCOMMON')).toBe(2);
    expect(getMaxRuneSockets('RARE')).toBe(3);
    expect(getMaxRuneSockets('EPIC')).toBe(4);
    expect(getMaxRuneSockets('LEGENDARY')).toBe(5);
  });

  it('can socket runes up to weapon rarity limit', () => {
    const run = new RunState(12345);
    const weapon = createWeaponItem('iron_sword', 'UNCOMMON'); // Capacity: 2
    run.setWeapon(weapon);

    const rune1 = createRuneItem('rune_ruby'); // damage +0.15
    const rune2 = createRuneItem('rune_sapphire'); // crit +0.10
    const rune3 = createRuneItem('rune_emerald'); // speed +20

    expect(run.canSocketRuneToWeapon(weapon)).toBe(true);
    expect(run.socketRuneToWeaponInstance(weapon, rune1)).toBe(true);
    expect(weapon.socketedRunes?.length).toBe(1);

    expect(run.canSocketRuneToWeapon(weapon)).toBe(true);
    expect(run.socketRuneToWeaponInstance(weapon, rune2)).toBe(true);
    expect(weapon.socketedRunes?.length).toBe(2);

    // Reached limit (2)
    expect(run.canSocketRuneToWeapon(weapon)).toBe(false);
    expect(run.socketRuneToWeaponInstance(weapon, rune3)).toBe(false);
    expect(weapon.socketedRunes?.length).toBe(2);
  });

  it('recalculates player stats based on all socketed runes', () => {
    const run = new RunState(12345);
    const baseDamage = run.data.playerStats.damage;
    const weapon = createWeaponItem('iron_sword', 'RARE'); // Capacity: 3
    run.setWeapon(weapon);

    const runeRuby = createRuneItem('rune_ruby'); // damage +0.20
    run.socketRuneToWeaponInstance(weapon, runeRuby);

    // Stats updated
    expect(run.data.playerStats.damage).toBeCloseTo(baseDamage + runeRuby.value, 2);
  });

  it('unsockets rune, returns to backpack, and restores durability', () => {
    const run = new RunState(12345);
    const weapon = createWeaponItem('iron_sword', 'COMMON');
    const initialMaxDurability = weapon.maxDurability;
    run.setWeapon(weapon);

    const runeDiamond = createRuneItem('rune_diamond'); // durability +60
    run.socketRuneToWeaponInstance(weapon, runeDiamond);
    expect(weapon.maxDurability).toBe(initialMaxDurability + 60);

    // Unsocket
    const freeSlotBefore = run.findFreeInventorySlot();
    const unsocketSuccess = run.unsocketRuneFromWeaponInstance(weapon, 0);
    expect(unsocketSuccess).toBe(true);
    expect(weapon.socketedRunes?.length).toBe(0);
    expect(weapon.maxDurability).toBe(initialMaxDurability);

    // Rune is now in backpack
    const itemInSlot = run.data.inventory[freeSlotBefore];
    expect(itemInSlot?.kind).toBe('rune');
    if (itemInSlot?.kind === 'rune') {
      expect(itemInSlot.rune.id).toBe(runeDiamond.id);
    }
  });
});

describe('Enemy and Pet Roles Configuration', () => {
  it('every non-boss enemy has an assigned role', () => {
    for (const [key, config] of Object.entries(ENEMY_CONFIGS)) {
      if (BOSS_TYPES.includes(config.type)) continue;
      expect(config.role).toBeDefined();
      expect(['MELEE', 'RANGED', 'MAGE', 'SUMMONER', 'TANK', 'SUPPORT']).toContain(config.role);
    }
  });

  it('all pet templates have assigned roles', () => {
    for (const [, petTpl] of Object.entries(PET_CONFIGS)) {
      expect(petTpl.role).toBeDefined();
      expect(['BUFF', 'DEBUFF', 'RANGED', 'BRAWLER']).toContain(petTpl.role);

      const petItem = createPetItem(petTpl.id);
      expect(petItem.role).toBe(petTpl.role);
    }
  });
});

describe('Gear Rune Socketing & Equipment System', () => {
  it('allows socketing runes into gear pieces according to rarity', () => {
    const run = new RunState(12345);
    const headGear: EquipmentConfig = {
      id: 'iron_helm',
      name: 'Iron Helm',
      description: '+20 HP',
      slot: 'HEAD' as any,
      spriteKey: 'equip_iron_helm',
      rarity: 'UNCOMMON' as const, // 2 sockets
    };
    run.equipGear(headGear);

    const rune1 = createRuneItem('rune_ruby');
    const rune2 = createRuneItem('rune_sapphire');
    const rune3 = createRuneItem('rune_emerald');

    expect(run.canSocketRuneToGear(headGear)).toBe(true);
    expect(run.socketRuneToGearInstance(headGear, rune1)).toBe(true);
    expect(headGear.socketedRunes?.length).toBe(1);

    expect(run.canSocketRuneToGear(headGear)).toBe(true);
    expect(run.socketRuneToGearInstance(headGear, rune2)).toBe(true);
    expect(headGear.socketedRunes?.length).toBe(2);

    // Reached capacity of 2
    expect(run.canSocketRuneToGear(headGear)).toBe(false);
    expect(run.socketRuneToGearInstance(headGear, rune3)).toBe(false);

    // Recalculated stats include gear runes
    expect(run.data.playerStats.damage).toBeGreaterThan(run.data.basePlayerStats.damage);

    // Unsocketing gear rune
    const freeSlot = run.findFreeInventorySlot();
    expect(run.unsocketRuneFromGearInstance(headGear, 0)).toBe(true);
    expect(headGear.socketedRunes?.length).toBe(1);
    expect(run.data.inventory[freeSlot]?.kind).toBe('rune');
  });

  it('prohibits socketing runes into pet slots', () => {
    const run = new RunState(12345);
    const pet = createPetItem('baby_dragon');
    const petGear: EquipmentConfig = {
      id: pet.id,
      name: pet.name,
      description: pet.description,
      slot: 'PET' as any,
      spriteKey: pet.spriteKey,
      rarity: pet.rarity,
    };
    const rune = createRuneItem('rune_ruby');
    expect(run.canSocketRuneToGear(petGear)).toBe(false);
    expect(run.socketRuneToGearInstance(petGear, rune)).toBe(false);
  });
});

describe('Legendary Weapon Active Skill & Soul Knight Buffs', () => {
  it('legendary weapon has activeSkill and no passiveSkill', () => {
    const sword = createWeaponItem('iron_sword', 'LEGENDARY');
    expect(sword.activeSkill).toBeDefined();
    expect(sword.activeSkill?.name).toContain('Vòng Xoáy Kiếm Khí');
    expect(sword.activeSkill?.cooldown).toBe(5000);
    expect(sword.passiveSkill).toBeUndefined();

    const bow = createWeaponItem('hunters_bow', 'LEGENDARY');
    expect(bow.activeSkill).toBeDefined();
    expect(bow.activeSkill?.name).toContain('Mưa Tên Thần Tốc');

    const staff = createWeaponItem('apprentice_staff', 'LEGENDARY');
    expect(staff.activeSkill).toBeDefined();
    expect(staff.activeSkill?.name).toContain('Thiên Thạch Rơi');
  });

  it('selectMilestoneBuffs selects 3 unique Soul Knight buffs every 5 levels', async () => {
    const { UpgradeSystem } = await import('../src/systems/UpgradeSystem');
    const { SeededRandom } = await import('../src/utils/Random');
    const run = new RunState(99999);
    const rng = new SeededRandom(99999);

    const buffs = UpgradeSystem.selectMilestoneBuffs(rng, run, 3);
    expect(buffs.length).toBe(3);
    expect(new Set(buffs.map(b => b.id)).size).toBe(3);

    // Apply one buff
    run.applyUpgrade(buffs[0].id, buffs[0].effectType, buffs[0].effectValue);
    expect(run.hasUpgrade(buffs[0].id)).toBe(true);

    // Next milestone selection should not offer the already acquired buff
    const nextBuffs = UpgradeSystem.selectMilestoneBuffs(rng, run, 3);
    expect(nextBuffs.some(b => b.id === buffs[0].id)).toBe(false);
  });

  it('preserves socketed runes to backpack when weapon durability breaks', () => {
    const run = new RunState(12345);
    const weapon = createWeaponItem('iron_sword', 'COMMON');
    weapon.durability = 1;
    run.setWeapon(weapon);

    const runeRuby = createRuneItem('rune_ruby');
    run.socketRuneToWeaponInstance(weapon, runeRuby);
    expect(weapon.socketedRunes?.length).toBe(1);

    const freeSlotsBefore = run.data.inventory.filter(s => s === null).length;
    // Weapon used once and breaks
    const broken = run.useWeaponDurability();
    expect(broken).not.toBeNull();
    expect(run.data.equippedWeapon).toBeNull();

    // Rune is preserved in inventory!
    const runeInInv = run.data.inventory.find(item => item?.kind === 'rune' && item.rune.id === runeRuby.id);
    expect(runeInInv).toBeDefined();
    expect(run.data.inventory.filter(s => s === null).length).toBe(freeSlotsBefore - 1);
  });

  it('equipFromInventory only consumes rune if weapon has available socket', () => {
    const run = new RunState(12345);
    const weapon = createWeaponItem('iron_sword', 'COMMON'); // Max 1 socket
    run.setWeapon(weapon);

    const rune1 = createRuneItem('rune_ruby');
    const rune2 = createRuneItem('rune_sapphire');

    run.addToInventory({ kind: 'rune', rune: rune1 });
    run.addToInventory({ kind: 'rune', rune: rune2 });

    // First rune sockets into weapon
    run.equipFromInventory(0);
    expect(run.data.inventory[0]).toBeNull();
    expect(weapon.socketedRunes?.length).toBe(1);

    // Second rune: weapon already full (1/1), so rune remains in backpack!
    run.equipFromInventory(1);
    expect(run.data.inventory[1]).not.toBeNull();
    expect(run.data.inventory[1]?.kind).toBe('rune');
    expect(weapon.socketedRunes?.length).toBe(1);
  });
});

