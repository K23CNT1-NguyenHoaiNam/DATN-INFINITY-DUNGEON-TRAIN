import type {
  RunStateData,
  PlayerStats,
  WeaponStats,
  ActiveUpgrade,
  EquipmentConfig,
  WeaponItem,
  InventoryItem,
  BagItem,
  PetItem,
  RuneItem,
} from '../types/GameTypes';
import { EquipmentSlot } from '../types/GameTypes';
import { FISTS, getMaxRuneSockets } from '../data/weapons';

/** Starting backpack size (3x3). Can be raised later by upgrades. */
export const INVENTORY_BASE_CAPACITY = 9;
import { PLAYER_BASE_HP, PLAYER_BASE_SPEED } from '../game/GameConstants';
import { xpForLevel } from '../data/balancing';
import { generateRunSeed } from '../utils/Random';

/**
 * RunState holds ALL temporary gameplay data for a single run.
 * It dynamically computes playerStats based on baseStats + upgrades + equipment.
 */
export class RunState {
  public data: RunStateData;

  constructor(seed?: number) {
    this.data = RunState.createFresh(seed);
    this.recalculateStats();
  }

  get equippedPets(): (PetItem | null)[] {
    return this.data.equippedPets || [null, null, null];
  }

  static createFresh(seed?: number): RunStateData {
    const baseStats = RunState.getBasePlayerStats();
    return {
      seed: seed ?? generateRunSeed(),
      currentCarriage: 1,
      score: 0,
      level: 1,
      xp: 0,
      xpToNextLevel: xpForLevel(1),
      basePlayerStats: baseStats,
      playerStats: { ...baseStats }, // Will be overwritten by recalculateStats
      hpLost: 0,
      activeUpgrades: [],
      weaponStats: { ...FISTS },
      equippedWeapon: null,
      equippedGear: {},
      equippedBag: null,
      equippedPet: null,
      equippedPets: [null, null, null],
      inventory: new Array(INVENTORY_BASE_CAPACITY).fill(null),
      inventoryCapacity: INVENTORY_BASE_CAPACITY,
      carriagesCleared: 0,
    };
  }

  static getBasePlayerStats(): PlayerStats {
    return {
      maxHp: PLAYER_BASE_HP,
      currentHp: PLAYER_BASE_HP,
      speed: PLAYER_BASE_SPEED,
      damage: 1.0,
      attackSpeed: 1.0,
      critChance: 0.05,
      critMultiplier: 1.5,
      projectileCount: 1,
      projectileSpeed: 1.0,
      piercingCount: 0,
      knockback: 1.0,
      lifeSteal: 0,
    };
  }

  private applyRuneStats(stats: PlayerStats, rune: RuneItem): void {
    switch (rune.statType) {
      case 'damage': stats.damage += rune.value; break;
      case 'speed': stats.speed += rune.value; break;
      case 'maxHp': stats.maxHp += rune.value; break;
      case 'crit': stats.critChance += rune.value; break;
      case 'lifesteal': stats.lifeSteal += rune.value; break;
      case 'durability': stats.damage += 0.1; break;
    }
  }

  /** Fully recalculates playerStats based on base, upgrades, and gear */
  public recalculateStats(): void {
    // 1. Start with fresh copy of base stats
    const stats: PlayerStats = { ...this.data.basePlayerStats };

    // 2. Apply passive upgrades
    for (const upgrade of this.data.activeUpgrades) {
      const effectValue = upgrade.effectValue * upgrade.stacks;
      switch (upgrade.effectType) {
        case 'damage': stats.damage *= (1 + effectValue); break;
        case 'attackSpeed': stats.attackSpeed *= (1 + effectValue); break;
        case 'speed': stats.speed *= (1 + effectValue); break;
        case 'projectileCount': stats.projectileCount += effectValue; break;
        case 'projectileSpeed': stats.projectileSpeed *= (1 + effectValue); break;
        case 'critChance': stats.critChance += effectValue; break;
        case 'piercingCount': stats.piercingCount += effectValue; break;
        case 'maxHp': stats.maxHp += Math.floor(this.data.basePlayerStats.maxHp * effectValue); break;
        case 'knockback': stats.knockback *= (1 + effectValue); break;
        case 'flatMaxHp': stats.maxHp += effectValue; break;
        case 'shotgun': stats.projectileCount += effectValue; break;
        case 'cooldown': stats.attackSpeed *= (1 / (1 + effectValue)); break;
        case 'lifeSteal': stats.lifeSteal += effectValue; break;
      }
    }

    // 3. Apply equipment stats and socketed runes
    for (const slot of Object.values(EquipmentSlot)) {
      if (slot === EquipmentSlot.WEAPON || slot === EquipmentSlot.BAG || slot === EquipmentSlot.PET) continue;
      const gear = this.data.equippedGear[slot];
      if (gear) {
        if (gear.modMaxHp) stats.maxHp += gear.modMaxHp;
        if (gear.modSpeed) stats.speed += gear.modSpeed;
        if (gear.modDamage) stats.damage += gear.modDamage;
        if (gear.modAttackSpeed) stats.attackSpeed *= (1 + gear.modAttackSpeed);
        if (gear.modCritChance) stats.critChance += gear.modCritChance;
        if (gear.modLifeSteal) stats.lifeSteal += gear.modLifeSteal;
        
        const runes = gear.socketedRunes ?? (gear.socketedRune ? [gear.socketedRune] : []);
        for (const r of runes) {
          this.applyRuneStats(stats, r);
        }
      }
    }

    // Apply weapon socketed runes
    if (this.data.equippedWeapon) {
      const runes = this.data.equippedWeapon.socketedRunes ??
        (this.data.equippedWeapon.socketedRune ? [this.data.equippedWeapon.socketedRune] : []);
      for (const r of runes) {
        this.applyRuneStats(stats, r);
      }
    }

    // Apply equipped Bag stats
    if (this.data.equippedBag) {
      const bag = this.data.equippedBag;
      if (bag.modMaxHp) stats.maxHp += bag.modMaxHp;
      if (bag.modSpeed) stats.speed += bag.modSpeed;
      if (bag.modDamage) stats.damage += bag.modDamage;
      if (bag.modAttackSpeed) stats.attackSpeed *= (1 + bag.modAttackSpeed);
    }

    // 4. Resolve HP based on hpLost
    stats.currentHp = Math.max(0, stats.maxHp - this.data.hpLost);

    this.data.playerStats = stats;
  }

  /** Equip a new piece of gear, returning the old one (if any) */
  equipGear(gear: EquipmentConfig): EquipmentConfig | null {
    const oldGear = this.data.equippedGear[gear.slot] || null;
    this.data.equippedGear[gear.slot] = gear;
    this.recalculateStats();
    return oldGear;
  }

  /** Equip a bag, expanding inventory capacity */
  equipBag(bag: BagItem): BagItem | null {
    const oldBag = this.data.equippedBag;
    this.data.equippedBag = bag;
    this.data.inventoryCapacity = bag.capacity;

    if (this.data.inventory.length < bag.capacity) {
      const needed = bag.capacity - this.data.inventory.length;
      for (let i = 0; i < needed; i++) {
        this.data.inventory.push(null);
      }
    }
    this.recalculateStats();
    return oldBag;
  }

  /** Unequip bag if possible */
  unequipBag(): boolean {
    const b = this.data.equippedBag;
    if (!b) return false;
    if (!this.addToInventory({ kind: 'bag', bag: b })) return false;
    this.data.equippedBag = null;
    this.data.inventoryCapacity = INVENTORY_BASE_CAPACITY;
    this.recalculateStats();
    return true;
  }

  /** Equip a pet companion into one of the 3 pet slots. Supports duplicate pets simultaneously. */
  equipPet(pet: PetItem, slotIndex?: number): PetItem | null {
    if (!this.data.equippedPets) {
      this.data.equippedPets = [this.data.equippedPet, null, null];
    }

    // Rejects equipping the exact same item instance (same uid)
    const alreadyEquippedInstance = this.data.equippedPets.some(
      (p, idx) => p && p.uid === pet.uid && (slotIndex === undefined || idx !== slotIndex)
    );
    if (alreadyEquippedInstance) {
      return null;
    }

    let targetIdx = slotIndex;
    if (targetIdx === undefined || targetIdx < 0 || targetIdx >= 3) {
      // Find first empty slot among the 3
      targetIdx = this.data.equippedPets.findIndex(p => p === null);
      if (targetIdx === -1) targetIdx = 0; // if all full, replace slot 0
    }

    const oldPet = this.data.equippedPets[targetIdx];
    this.data.equippedPets[targetIdx] = pet;
    this.data.equippedPet = this.data.equippedPets[0]; // backward compatibility
    return oldPet;
  }

  /** Unequip pet companion from a specific slot (0, 1, or 2) */
  unequipPet(slotIndex: number = 0): boolean {
    if (!this.data.equippedPets) {
      this.data.equippedPets = [this.data.equippedPet, null, null];
    }
    const p = this.data.equippedPets[slotIndex];
    if (!p) return false;
    if (!this.addToInventory({ kind: 'pet', pet: p })) return false;
    this.data.equippedPets[slotIndex] = null;
    this.data.equippedPet = this.data.equippedPets[0];
    return true;
  }

  /** Check if a weapon has available rune sockets */
  canSocketRuneToWeapon(weapon: WeaponItem): boolean {
    const max = getMaxRuneSockets(weapon.rarity);
    const runes = weapon.socketedRunes ?? (weapon.socketedRune ? [weapon.socketedRune] : []);
    return runes.length < max;
  }

  /** Socket a rune into a specific weapon instance */
  socketRuneToWeaponInstance(weapon: WeaponItem, rune: RuneItem): boolean {
    if (!weapon.socketedRunes) {
      weapon.socketedRunes = weapon.socketedRune ? [weapon.socketedRune] : [];
    }
    const max = getMaxRuneSockets(weapon.rarity);
    if (weapon.socketedRunes.length >= max) return false;

    weapon.socketedRunes.push(rune);
    weapon.socketedRune = weapon.socketedRunes[0]; // backward compatibility
    if (rune.statType === 'durability') {
      weapon.maxDurability += rune.value;
      weapon.durability += rune.value;
    }
    this.recalculateStats();
    return true;
  }

  /** Unsocket a rune from a specific weapon instance and return it to backpack */
  unsocketRuneFromWeaponInstance(weapon: WeaponItem, index: number): boolean {
    if (!weapon.socketedRunes) {
      weapon.socketedRunes = weapon.socketedRune ? [weapon.socketedRune] : [];
    }
    if (index < 0 || index >= weapon.socketedRunes.length) return false;
    if (this.findFreeInventorySlot() === -1) return false;

    const [removedRune] = weapon.socketedRunes.splice(index, 1);
    weapon.socketedRune = weapon.socketedRunes[0] || null;

    if (removedRune.statType === 'durability') {
      weapon.maxDurability = Math.max(1, weapon.maxDurability - removedRune.value);
      weapon.durability = Math.min(weapon.durability, weapon.maxDurability);
    }

    this.addToInventory({ kind: 'rune', rune: removedRune });
    this.recalculateStats();
    return true;
  }

  /** Socket a rune into the equipped weapon */
  socketRuneToWeapon(rune: RuneItem): RuneItem | null {
    if (!this.data.equippedWeapon) return null;
    const ok = this.socketRuneToWeaponInstance(this.data.equippedWeapon, rune);
    return ok ? null : rune;
  }

  /** Check if a gear piece has available rune sockets (except pets) */
  canSocketRuneToGear(gear: EquipmentConfig): boolean {
    if (gear.slot === EquipmentSlot.PET) return false;
    const max = getMaxRuneSockets(gear.rarity ?? 'COMMON');
    const runes = gear.socketedRunes ?? (gear.socketedRune ? [gear.socketedRune] : []);
    return runes.length < max;
  }

  /** Socket a rune into a specific gear instance */
  socketRuneToGearInstance(gear: EquipmentConfig, rune: RuneItem): boolean {
    if (gear.slot === EquipmentSlot.PET) return false;
    if (!gear.socketedRunes) {
      gear.socketedRunes = gear.socketedRune ? [gear.socketedRune] : [];
    }
    const max = getMaxRuneSockets(gear.rarity ?? 'COMMON');
    if (gear.socketedRunes.length >= max) return false;

    gear.socketedRunes.push(rune);
    gear.socketedRune = gear.socketedRunes[0];
    if (rune.statType === 'durability' && gear.durability !== undefined && gear.maxDurability !== undefined) {
      gear.maxDurability += rune.value;
      gear.durability += rune.value;
    }
    this.recalculateStats();
    return true;
  }

  /** Unsocket a rune from a specific gear instance and return it to backpack */
  unsocketRuneFromGearInstance(gear: EquipmentConfig, index: number): boolean {
    if (!gear.socketedRunes) {
      gear.socketedRunes = gear.socketedRune ? [gear.socketedRune] : [];
    }
    if (index < 0 || index >= gear.socketedRunes.length) return false;
    if (this.findFreeInventorySlot() === -1) return false;

    const [removedRune] = gear.socketedRunes.splice(index, 1);
    gear.socketedRune = gear.socketedRunes[0] || null;

    if (removedRune.statType === 'durability' && gear.durability !== undefined && gear.maxDurability !== undefined) {
      gear.maxDurability = Math.max(1, gear.maxDurability - removedRune.value);
      gear.durability = Math.min(gear.durability, gear.maxDurability);
    }

    this.addToInventory({ kind: 'rune', rune: removedRune });
    this.recalculateStats();
    return true;
  }

  /** Socket a rune into an equipped gear slot */
  socketRuneToGear(slot: EquipmentSlot, rune: RuneItem): RuneItem | null {
    const gear = this.data.equippedGear[slot];
    if (!gear) return null;
    const ok = this.socketRuneToGearInstance(gear, rune);
    return ok ? null : rune;
  }

  // ============================================================
  //  Weapons & inventory
  // ============================================================

  /** Wield a weapon directly (used for the starter pick). Returns the previously wielded weapon. */
  setWeapon(weapon: WeaponItem | null): WeaponItem | null {
    const old = this.data.equippedWeapon;
    this.data.equippedWeapon = weapon;
    this.data.weaponStats = weapon ? { ...weapon.stats } : { ...FISTS };
    return old;
  }

  /**
   * Spend one unit of durability for an attack.
   * Returns the weapon that just broke (and removes it), or null if it is still usable.
   */
  useWeaponDurability(): WeaponItem | null {
    const w = this.data.equippedWeapon;
    if (!w) return null;
    w.durability = Math.max(0, w.durability - 1);
    if (w.durability <= 0) {
      // Preserve socketed runes back to backpack so player never loses gems on weapon break
      const runes = w.socketedRunes ?? (w.socketedRune ? [w.socketedRune] : []);
      for (const r of runes) {
        this.addToInventory({ kind: 'rune', rune: r });
      }
      this.setWeapon(null);
      return w;
    }
    return null;
  }

  findFreeInventorySlot(): number {
    return this.data.inventory.findIndex(s => s === null);
  }

  /** Put an item into the first free backpack slot. Returns false if the backpack is full. */
  addToInventory(item: InventoryItem): boolean {
    // If pet food, attempt to stack with existing stack (max 10)
    if (item.kind === 'petFood') {
      const existing = this.data.inventory.find(
        s => s && s.kind === 'petFood' && s.food.id === item.food.id && s.count < 10
      );
      if (existing && existing.kind === 'petFood') {
        const canAdd = Math.min(item.count, 10 - existing.count);
        existing.count += canAdd;
        item.count -= canAdd;
        if (item.count <= 0) return true;
      }
    }

    // If rune, attempt to stack with existing identical rune stack (max 10)
    if (item.kind === 'rune') {
      const runeCount = item.count ?? 1;
      const existing = this.data.inventory.find(
        s => s && s.kind === 'rune' && s.rune.id === item.rune.id && s.rune.rarity === item.rune.rarity && (s.count ?? 1) < 10
      );
      if (existing && existing.kind === 'rune') {
        const currentCount = existing.count ?? 1;
        const canAdd = Math.min(runeCount, 10 - currentCount);
        existing.count = currentCount + canAdd;
        const remainder = runeCount - canAdd;
        if (remainder <= 0) return true;
        return this.addToInventory({ kind: 'rune', rune: item.rune, count: remainder });
      } else {
        item.count = runeCount;
      }
    }

    const idx = this.findFreeInventorySlot();
    if (idx === -1) return false;
    this.data.inventory[idx] = item;
    return true;
  }

  /** Equip the item in a backpack slot. The previously equipped item takes its place (swap). */
  equipFromInventory(index: number): void {
    const item = this.data.inventory[index];
    if (!item) return;

    if (item.kind === 'weapon') {
      const old = this.setWeapon(item.weapon);
      this.data.inventory[index] = old ? { kind: 'weapon', weapon: old } : null;
    } else if (item.kind === 'gear') {
      const old = this.equipGear(item.gear);
      this.data.inventory[index] = old ? { kind: 'gear', gear: old } : null;
    } else if (item.kind === 'bag') {
      const old = this.equipBag(item.bag);
      this.data.inventory[index] = old ? { kind: 'bag', bag: old } : null;
    } else if (item.kind === 'pet') {
      const emptySlot = (this.data.equippedPets || []).findIndex(p => p === null);
      if (emptySlot !== -1) {
        this.equipPet(item.pet, emptySlot);
        this.data.inventory[index] = null;
      } else {
        const old = this.equipPet(item.pet, 0);
        this.data.inventory[index] = old ? { kind: 'pet', pet: old } : null;
      }
    } else if (item.kind === 'rune') {
      if (this.data.equippedWeapon && this.canSocketRuneToWeapon(this.data.equippedWeapon)) {
        if (this.socketRuneToWeaponInstance(this.data.equippedWeapon, item.rune)) {
          const currentCount = item.count ?? 1;
          if (currentCount > 1) {
            item.count = currentCount - 1;
          } else {
            this.data.inventory[index] = null;
          }
        }
      }
    }
    this.recalculateStats();
  }

  /** Move the wielded weapon to the backpack. Returns false if the backpack is full. */
  unequipWeapon(): boolean {
    const w = this.data.equippedWeapon;
    if (!w) return false;
    if (!this.addToInventory({ kind: 'weapon', weapon: w })) return false;
    this.setWeapon(null);
    return true;
  }

  /** Move a worn piece of gear to the backpack. Returns false if the backpack is full. */
  unequipGear(slot: EquipmentSlot): boolean {
    const gear = this.data.equippedGear[slot];
    if (!gear) return false;
    if (!this.addToInventory({ kind: 'gear', gear })) return false;
    delete this.data.equippedGear[slot];
    this.recalculateStats();
    return true;
  }

  discardFromInventory(index: number): void {
    this.data.inventory[index] = null;
  }

  /** Check if a specific upgrade or milestone buff is currently active */
  hasUpgrade(upgradeId: string): boolean {
    return this.data.activeUpgrades.some(u => u.upgradeId === upgradeId);
  }

  /** Add XP and check for level up. Uses while loop for multiple levels. */
  addXp(amount: number): boolean {
    if (typeof amount !== 'number' || isNaN(amount) || !isFinite(amount) || amount <= 0) {
      return false;
    }
    this.data.xp += amount;
    let leveledUp = false;
    let safety = 0;
    while (this.data.xp >= this.data.xpToNextLevel && safety < 100) {
      safety++;
      if (this.data.xpToNextLevel <= 0) {
        this.data.xpToNextLevel = xpForLevel(this.data.level) || 10;
      }
      this.data.xp -= this.data.xpToNextLevel;
      this.data.level++;
      this.data.xpToNextLevel = xpForLevel(this.data.level);
      leveledUp = true;
    }
    return leveledUp;
  }

  /** Apply an upgrade */
  applyUpgrade(upgradeId: string, effectType: string, effectValue: number): void {
    const existing = this.data.activeUpgrades.find(u => u.upgradeId === upgradeId);
    if (existing) {
      existing.stacks++;
    } else {
      this.data.activeUpgrades.push({ upgradeId, effectType, effectValue, stacks: 1 });
    }
    if (upgradeId === 'sk_fungus') {
      this.heal(50);
    }
    this.recalculateStats();
  }

  advanceCarriage(): void {
    this.data.currentCarriage++;
    this.data.carriagesCleared++;
  }

  addScore(points: number): void {
    if (typeof points === 'number' && !isNaN(points) && isFinite(points) && points > 0) {
      this.data.score += points;
    }
  }

  /** Take damage. Returns true if player died. Also reduces worn gear durability. */
  takeDamage(amount: number): boolean {
    this.data.hpLost += amount;

    if (amount > 0) {
      const gearSlots: EquipmentSlot[] = [
        EquipmentSlot.HEAD,
        EquipmentSlot.CHEST,
        EquipmentSlot.BOOTS,
        EquipmentSlot.ACCESSORY,
      ];
      for (const slot of gearSlots) {
        const gear = this.data.equippedGear[slot];
        if (gear && gear.durability !== undefined) {
          gear.durability = Math.max(0, gear.durability - 1);
          if (gear.durability <= 0) {
            // Gear broken! Preserve socketed runes back to backpack so player never loses gems
            const runes = gear.socketedRunes ?? (gear.socketedRune ? [gear.socketedRune] : []);
            for (const r of runes) {
              this.addToInventory({ kind: 'rune', rune: r });
            }
            delete this.data.equippedGear[slot];
          }
        }
      }
    }

    this.recalculateStats(); // Updates currentHp
    return this.data.playerStats.currentHp <= 0;
  }

  /** Heal the player (capped at maxHp). All healing sources reduced by 50% for balance */
  heal(amount: number): number {
    const effectiveAmount = Math.max(1, Math.round(amount * 0.5));
    this.data.hpLost = Math.max(0, this.data.hpLost - effectiveAmount);
    this.recalculateStats();
    return effectiveAmount;
  }

  isBossCarriage(): boolean {
    return this.data.currentCarriage % 10 === 0;
  }
}
