import { describe, it, expect } from 'vitest';
import { RunState } from '../src/systems/RunState';
import { createWeaponItem, canFuseWeapons, fuseWeapons, getNextRarity, rollWeaponDrop } from '../src/data/weapons';
import {
  createRuneItem,
  createPetItem,
  createPetFoodItem,
  PET_CONFIGS,
  canFusePets,
  fusePets,
  createEquipmentItem,
  rollEquipmentDrop,
  GEAR_BASE_DURABILITY,
  EQUIPMENT_CONFIGS,
} from '../src/data/equipment';
import { WeaponItem, PetItem, EquipmentSlot } from '../src/types/GameTypes';
import { SeededRandom } from '../src/utils/Random';

describe('Step 4 Features - Weapon Fusion System', () => {
  it('correctly determines next rarity tier', () => {
    expect(getNextRarity('COMMON')).toBe('UNCOMMON');
    expect(getNextRarity('UNCOMMON')).toBe('RARE');
    expect(getNextRarity('RARE')).toBe('EPIC');
    expect(getNextRarity('EPIC')).toBe('LEGENDARY');
    expect(getNextRarity('LEGENDARY')).toBe(null);
  });

  it('canFuseWeapons requires matching templateId and matching rarity, and rejects legendary', () => {
    const swordCommon1 = createWeaponItem('iron_sword', 'COMMON');
    const swordCommon2 = createWeaponItem('iron_sword', 'COMMON');
    const swordRare = createWeaponItem('iron_sword', 'RARE');
    const bowCommon = createWeaponItem('hunters_bow', 'COMMON');
    const swordLeg1 = createWeaponItem('iron_sword', 'LEGENDARY');
    const swordLeg2 = createWeaponItem('iron_sword', 'LEGENDARY');

    expect(canFuseWeapons(swordCommon1, swordCommon2)).toBe(true);
    expect(canFuseWeapons(swordCommon1, swordRare)).toBe(false); // different rarity
    expect(canFuseWeapons(swordCommon1, bowCommon)).toBe(false); // different template
    expect(canFuseWeapons(swordCommon1, swordCommon1)).toBe(false); // same instance
    expect(canFuseWeapons(swordLeg1, swordLeg2)).toBe(false); // legendary cannot fuse
  });

  it('fuses two weapons into the next tier and preserves socketed runes', () => {
    const run = new RunState(12345);
    const w1 = createWeaponItem('iron_sword', 'COMMON'); // 1 socket max
    const w2 = createWeaponItem('iron_sword', 'COMMON'); // 1 socket max

    const rune1 = createRuneItem('rune_ruby');
    const rune2 = createRuneItem('rune_sapphire');

    run.socketRuneToWeaponInstance(w1, rune1);
    run.socketRuneToWeaponInstance(w2, rune2);

    expect(w1.socketedRunes?.length).toBe(1);
    expect(w2.socketedRunes?.length).toBe(1);

    const fusion = fuseWeapons(w1, w2);
    expect(fusion).not.toBeNull();
    if (!fusion) return;

    expect(fusion.newWeapon.rarity).toBe('UNCOMMON'); // COMMON -> UNCOMMON (capacity: 2)
    expect(fusion.newWeapon.socketedRunes?.length).toBe(2);
    expect(fusion.leftoverRunes.length).toBe(0);
  });

  it('handles rune overflow when combined runes exceed new weapon socket limit', () => {
    const run = new RunState(12345);
    // Let's create two RARE weapons (RARE max sockets = 3 each)
    const w1 = createWeaponItem('crystal_staff', 'RARE');
    const w2 = createWeaponItem('crystal_staff', 'RARE');

    // Socket 3 runes in w1 and 3 runes in w2 = 6 total runes
    for (let i = 0; i < 3; i++) {
      run.socketRuneToWeaponInstance(w1, createRuneItem('rune_ruby'));
      run.socketRuneToWeaponInstance(w2, createRuneItem('rune_sapphire'));
    }

    expect(w1.socketedRunes?.length).toBe(3);
    expect(w2.socketedRunes?.length).toBe(3);

    // Fuse RARE + RARE -> EPIC (EPIC max sockets = 4)
    const fusion = fuseWeapons(w1, w2);
    expect(fusion).not.toBeNull();
    if (!fusion) return;

    expect(fusion.newWeapon.rarity).toBe('EPIC');
    expect(fusion.newWeapon.socketedRunes?.length).toBe(4); // Capped at 4 sockets
    expect(fusion.leftoverRunes.length).toBe(2); // 6 - 4 = 2 leftover runes preserved!
  });
});

describe('Step 4 Features - Multi-Pet Equipping (Up to 3 distinct pets)', () => {
  it('allows equipping up to 3 different pets in slots 0, 1, 2', () => {
    const run = new RunState(12345);
    const dragon = createPetItem('pet_baby_dragon');
    const wisp = createPetItem('pet_ghost_wisp');
    const hound = createPetItem('pet_skeleton_hound');

    expect(run.equipPet(dragon, 0)).toBeNull();
    expect(run.equipPet(wisp, 1)).toBeNull();
    expect(run.equipPet(hound, 2)).toBeNull();

    expect(run.equippedPets[0]?.id).toBe('pet_baby_dragon');
    expect(run.equippedPets[1]?.id).toBe('pet_ghost_wisp');
    expect(run.equippedPets[2]?.id).toBe('pet_skeleton_hound');
  });

  it('allows equipping duplicate pets of same type/id simultaneously', () => {
    const run = new RunState(12345);
    const dragon1 = createPetItem('pet_baby_dragon');
    const dragon2 = createPetItem('pet_baby_dragon');

    run.equipPet(dragon1, 0);
    // Equipping second dragon of same type is now allowed!
    run.equipPet(dragon2, 1);
    expect(run.equippedPets[0]?.id).toBe('pet_baby_dragon');
    expect(run.equippedPets[1]?.id).toBe('pet_baby_dragon');
    expect(run.equippedPets[0]?.uid).not.toBe(run.equippedPets[1]?.uid);
  });

  it('unequipping a pet returns it to inventory', () => {
    const run = new RunState(12345);
    const dragon = createPetItem('pet_baby_dragon');
    run.equipPet(dragon, 0);

    expect(run.equippedPets[0]).not.toBeNull();
    const ok = run.unequipPet(0);
    expect(ok).toBe(true);
    expect(run.equippedPets[0]).toBeNull();

    const inBackpack = run.data.inventory.find(i => i && i.kind === 'pet' && i.pet.id === 'pet_baby_dragon');
    expect(inBackpack).toBeDefined();
  });
});

describe('Step 4 Features - Pet Food Stacking & Buffing', () => {
  it('pet food stacks up to 10 in a single backpack slot', () => {
    const run = new RunState(12345);
    const meat1 = createPetFoodItem('food_meat'); // count: 1
    const meat2 = createPetFoodItem('food_meat'); // count: 1

    expect(run.addToInventory({ kind: 'petFood', food: meat1, count: 1 })).toBe(true);
    // Adding second meat of same id should stack
    expect(run.addToInventory({ kind: 'petFood', food: meat2, count: 1 })).toBe(true);

    const slot = run.data.inventory[0];
    expect(slot?.kind).toBe('petFood');
    if (slot && slot.kind === 'petFood') {
      expect(slot.count).toBe(2);
    }
  });

  it('pet food creates new slot when stack limit of 10 is reached', () => {
    const run = new RunState(12345);
    const food1 = createPetFoodItem('food_meat');
    const food2 = createPetFoodItem('food_meat');

    // Fill first slot with 10
    run.addToInventory({ kind: 'petFood', food: food1, count: 10 });
    // Add 1 more
    run.addToInventory({ kind: 'petFood', food: food2, count: 1 });

    const slot0 = run.data.inventory[0];
    const slot1 = run.data.inventory[1];

    expect(slot0?.kind).toBe('petFood');
    if (slot0 && slot0.kind === 'petFood') {
      expect(slot0.count).toBe(10);
    }

    expect(slot1?.kind).toBe('petFood');
    if (slot1 && slot1.kind === 'petFood') {
      expect(slot1.count).toBe(1);
    }
  });

  it('feeding pet modifies pet buffs', () => {
    const dragon = createPetItem('pet_baby_dragon');
    expect(dragon.buffs).toBeDefined();
    expect(dragon.buffs?.damageMul).toBe(1.0);

    const meat = createPetFoodItem('food_meat'); // +0.20 damage
    dragon.buffs!.damageMul += meat.effectValue;
    expect(dragon.buffs?.damageMul).toBeCloseTo(1.20, 2);

    const fish = createPetFoodItem('food_fish'); // -0.15 cooldown
    dragon.buffs!.cooldownMul = Math.max(0.3, dragon.buffs!.cooldownMul - fish.effectValue);
    expect(dragon.buffs?.cooldownMul).toBeCloseTo(0.85, 2);
  });
});

describe('Step 4 Features - 50% Healing Reduction', () => {
  it('RunState.heal halves all incoming healing by 50%', () => {
    const run = new RunState(12345);
    // Player starts with full HP (100). Take 50 damage first:
    run.takeDamage(50);
    expect(run.data.playerStats.currentHp).toBe(50);

    // Heal 20 -> should effectively heal 10
    const healed = run.heal(20);
    expect(healed).toBe(10);
    expect(run.data.playerStats.currentHp).toBe(60);

    // Heal 5 -> Math.round(5 * 0.5) = 3
    const healedOdd = run.heal(5);
    expect(healedOdd).toBe(3);
    expect(run.data.playerStats.currentHp).toBe(63);
  });
});

describe('Step 4 Features - Rune Stacking (Up to 10)', () => {
  it('identical runes stack up to 10 in backpack', () => {
    const run = new RunState(12345);
    const rune1 = createRuneItem('rune_ruby');
    const rune2 = createRuneItem('rune_ruby');

    expect(run.addToInventory({ kind: 'rune', rune: rune1, count: 1 })).toBe(true);
    expect(run.addToInventory({ kind: 'rune', rune: rune2, count: 1 })).toBe(true);

    const slot0 = run.data.inventory[0];
    expect(slot0?.kind).toBe('rune');
    if (slot0 && slot0.kind === 'rune') {
      expect(slot0.count).toBe(2);
    }
    // Slot 1 remains empty because it stacked into slot 0
    expect(run.data.inventory[1]).toBeNull();
  });

  it('runes split into new slot when stack limit of 10 is reached', () => {
    const run = new RunState(12345);
    const rune1 = createRuneItem('rune_ruby');
    const rune2 = createRuneItem('rune_ruby');

    expect(run.addToInventory({ kind: 'rune', rune: rune1, count: 9 })).toBe(true);
    expect(run.addToInventory({ kind: 'rune', rune: rune2, count: 3 })).toBe(true);

    const slot0 = run.data.inventory[0];
    const slot1 = run.data.inventory[1];

    expect(slot0?.kind).toBe('rune');
    if (slot0 && slot0.kind === 'rune') {
      expect(slot0.count).toBe(10);
    }

    expect(slot1?.kind).toBe('rune');
    if (slot1 && slot1.kind === 'rune') {
      expect(slot1.count).toBe(2);
    }
  });
});

describe('Step 4 Features - Pet Fusion & Food Buff Transfer', () => {
  it('canFusePets requires matching petType, matching rarity, distinct instances, and not legendary', () => {
    const p1 = createPetItem('pet_baby_dragon');
    p1.rarity = 'COMMON';
    const p2 = createPetItem('pet_baby_dragon');
    p2.rarity = 'COMMON';
    const pRare = createPetItem('pet_baby_dragon');
    pRare.rarity = 'RARE';
    const pGhost = createPetItem('pet_ghost_wisp');
    pGhost.rarity = 'COMMON';
    const pLeg1 = createPetItem('pet_baby_dragon');
    pLeg1.rarity = 'LEGENDARY';
    const pLeg2 = createPetItem('pet_baby_dragon');
    pLeg2.rarity = 'LEGENDARY';

    expect(canFusePets(p1, p2)).toBe(true);
    expect(canFusePets(p1, pRare)).toBe(false); // different rarity
    expect(canFusePets(p1, pGhost)).toBe(false); // different petType
    expect(canFusePets(p1, p1)).toBe(false); // same instance
    expect(canFusePets(pLeg1, pLeg2)).toBe(false); // legendary cannot fuse
  });

  it('fusePets advances rarity and transfers 100% of eaten food buffs', () => {
    const p1 = createPetItem('pet_baby_dragon');
    p1.rarity = 'RARE';
    p1.buffs = { damageMul: 1.25, cooldownMul: 0.85, rangeBonus: 40, critBonus: 10 };

    const p2 = createPetItem('pet_baby_dragon');
    p2.rarity = 'RARE';
    p2.buffs = { damageMul: 1.15, cooldownMul: 0.90, rangeBonus: 20, critBonus: 5 };

    const fused = fusePets(p1, p2);
    expect(fused).not.toBeNull();
    expect(fused?.rarity).toBe('EPIC');
    expect(fused?.petType).toBe(p1.petType);

    // Buffs should be accumulated:
    // damage: 1.0 + 0.25 + 0.15 = 1.40
    // cdr: 1.0 - (0.15 + 0.10) = 0.75
    // range: 40 + 20 = 60
    // crit: 10 + 5 = 15
    expect(fused?.buffs?.damageMul).toBe(1.40);
    expect(fused?.buffs?.cooldownMul).toBe(0.75);
    expect(fused?.buffs?.rangeBonus).toBe(60);
    expect(fused?.buffs?.critBonus).toBe(15);
  });
});

describe('Step 4 Features - Equipment Durability & Independent Clones', () => {
  it('createEquipmentItem creates unique instances with independent runes and durability', () => {
    const helm1 = createEquipmentItem('cloth_hood');
    const helm2 = createEquipmentItem('cloth_hood');

    expect(helm1.uid).toBeDefined();
    expect(helm2.uid).toBeDefined();
    expect(helm1.uid).not.toBe(helm2.uid);
    expect(helm1.socketedRunes).toEqual([]);
    expect(helm2.socketedRunes).toEqual([]);

    expect(helm1.durability).toBe(GEAR_BASE_DURABILITY['COMMON']);
    expect(helm1.maxDurability).toBe(GEAR_BASE_DURABILITY['COMMON']);

    // Socket a rune into helm1
    const run = new RunState(12345);
    const rune = createRuneItem('rune_ruby');
    run.socketRuneToGearInstance(helm1, rune);

    expect(helm1.socketedRunes?.length).toBe(1);
    expect(helm2.socketedRunes?.length).toBe(0); // helm2 remains unaffected!
    expect(EQUIPMENT_CONFIGS['cloth_hood'].socketedRunes).toBeUndefined(); // template remains clean and untouched!
  });

  it('equipment loses durability upon player taking damage and breaks at 0 without losing runes', () => {
    const run = new RunState(12345);
    const chest = createEquipmentItem('leather_vest');
    chest.durability = 2;
    chest.maxDurability = 2;

    const ruby = createRuneItem('rune_ruby');
    run.socketRuneToGearInstance(chest, ruby);
    run.equipGear(chest);

    expect(run.data.equippedGear[EquipmentSlot.CHEST]).toBeDefined();
    expect(run.data.equippedGear[EquipmentSlot.CHEST]?.durability).toBe(2);

    // Player takes damage: durability drops to 1
    run.takeDamage(10);
    expect(run.data.equippedGear[EquipmentSlot.CHEST]?.durability).toBe(1);

    // Player takes damage again: durability drops to 0 -> chest breaks!
    run.takeDamage(10);
    expect(run.data.equippedGear[EquipmentSlot.CHEST]).toBeUndefined();

    // The ruby rune from the broken armor is safely recovered into backpack inventory!
    const recoveredRune = run.data.inventory.find(i => i && i.kind === 'rune' && i.rune.id === 'rune_ruby');
    expect(recoveredRune).toBeDefined();
  });
});

describe('Step 4 Features - Reduced Legendary Drop Rates', () => {
  it('rollWeaponDrop and rollEquipmentDrop make Legendary items rare', () => {
    const rng = new SeededRandom(99999);
    let legendaryWeapons = 0;
    let legendaryGear = 0;
    const N = 1000;

    for (let i = 0; i < N; i++) {
      const w = rollWeaponDrop(rng, 1);
      if (w.rarity === 'LEGENDARY') legendaryWeapons++;

      const g = rollEquipmentDrop(rng, 1);
      if (g.rarity === 'LEGENDARY') legendaryGear++;
    }

    // In carriage 1, legendary drops should be extremely rare (< 3% of drops)
    expect(legendaryWeapons / N).toBeLessThan(0.03);
    expect(legendaryGear / N).toBeLessThan(0.03);
  });
});

