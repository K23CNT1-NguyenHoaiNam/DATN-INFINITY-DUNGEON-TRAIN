import type { WeaponStats, WeaponItem, WeaponKind, Rarity, WeaponStatusEffect, ActiveSkillConfig, RuneItem } from '../types/GameTypes';
import type { SeededRandom } from '../utils/Random';

/** Legacy default weapon (kept for compatibility) */
export const PULSE_BLADE: WeaponStats = {
  id: 'pulse_blade',
  name: 'Pulse Blade',
  damage: 12,
  cooldown: 600,        // ms between attacks
  projectileSpeed: 280,
  projectileLifetime: 800, // ms
  range: 180,
  knockback: 40,
  critChance: 0.05,
  critMultiplier: 1.5,
  projectileCount: 1,
  projectileSpread: 0,
  piercingCount: 0,
  kind: 'STAFF',
};

export const ALL_WEAPONS: WeaponStats[] = [
  PULSE_BLADE,
];

/** Used when the player has no weapon (before choosing one, or after the weapon breaks). */
export const FISTS: WeaponStats = {
  id: 'fists',
  name: 'Bare Fists',
  damage: 5,
  cooldown: 700,
  projectileSpeed: 0,
  projectileLifetime: 0,
  range: 40,
  knockback: 50,
  critChance: 0.0,
  critMultiplier: 1.5,
  projectileCount: 1,
  projectileSpread: 0,
  piercingCount: 0,
  kind: 'SWORD',
  arcDegrees: 90,
};

// ============================================================
//  Rarity
// ============================================================

export const RARITY_ORDER: Rarity[] = ['COMMON', 'UNCOMMON', 'RARE', 'EPIC', 'LEGENDARY'];

/** Number of attacks a weapon can perform before it breaks. */
export const RARITY_DURABILITY: Record<Rarity, number> = {
  COMMON: 180,
  UNCOMMON: 260,
  RARE: 360,
  EPIC: 500,
  LEGENDARY: 750,
};

const RARITY_DAMAGE_MULT: Record<Rarity, number> = {
  COMMON: 1.0, UNCOMMON: 1.2, RARE: 1.45, EPIC: 1.75, LEGENDARY: 2.2,
};

const RARITY_COOLDOWN_MULT: Record<Rarity, number> = {
  COMMON: 1.0, UNCOMMON: 0.97, RARE: 0.94, EPIC: 0.9, LEGENDARY: 0.85,
};

export const RARITY_COLOR_HEX: Record<Rarity, number> = {
  COMMON: 0xbbbbbb,
  UNCOMMON: 0x44cc88,
  RARE: 0x4488ff,
  EPIC: 0xcc44ff,
  LEGENDARY: 0xffaa22,
};

export const RARITY_COLOR_CSS: Record<Rarity, string> = {
  COMMON: '#bbbbbb',
  UNCOMMON: '#44cc88',
  RARE: '#4488ff',
  EPIC: '#cc44ff',
  LEGENDARY: '#ffaa22',
};

// ============================================================
//  Weapon templates (original fantasy-flavoured designs)
// ============================================================

interface WeaponTemplate {
  id: string;
  name: string;
  kind: WeaponKind;
  description: string;
  damageMul: number;
  cooldownMul: number;
  rangeMul?: number;
  splashRadius?: number;
  statusEffects?: WeaponStatusEffect[];
  passiveSkill?: string;
}

export const WEAPON_TEMPLATES: WeaponTemplate[] = [
  // --- Swords (melee arc) ---
  { id: 'iron_sword', name: 'Iron Sword', kind: 'SWORD', description: 'A reliable soldier\'s blade.', damageMul: 1.0, cooldownMul: 1.0 },
  { id: 'elven_saber', name: 'Elven Saber', kind: 'SWORD', description: 'Light and swift.', damageMul: 0.9, cooldownMul: 0.8 },
  { id: 'dragonbone_blade', name: 'Dragonbone Blade', kind: 'SWORD', description: 'Heavy, slow, devastating. Roars with dragonfire.', damageMul: 1.35, cooldownMul: 1.15, rangeMul: 1.2, statusEffects: [{ type: 'BURN', chance: 0.4, duration: 3000, power: 8 }], passiveSkill: 'Dragon Flame' },
  
  // --- Bows (fast piercing arrows) ---
  { id: 'hunters_bow', name: "Hunter's Bow", kind: 'BOW', description: 'Simple and accurate.', damageMul: 1.0, cooldownMul: 1.0 },
  { id: 'elven_longbow', name: 'Elven Longbow', kind: 'BOW', description: 'Long reach, hard hitting.', damageMul: 1.2, cooldownMul: 1.1, rangeMul: 1.2 },
  { id: 'shadow_bow', name: 'Shadow Bow', kind: 'BOW', description: 'Fires in rapid whispers. Inflicts deadly poison.', damageMul: 0.85, cooldownMul: 0.75, statusEffects: [{ type: 'POISON', chance: 0.5, duration: 3500, power: 6 }], passiveSkill: 'Shadow Flurry' },

  // --- Staves (magic orb with splash) ---
  { id: 'apprentice_staff', name: 'Apprentice Staff', kind: 'STAFF', description: 'Every wizard starts here.', damageMul: 1.0, cooldownMul: 1.0 },
  { id: 'ember_staff', name: 'Ember Staff', kind: 'STAFF', description: 'Warm to the touch. Burns on impact.', damageMul: 1.2, cooldownMul: 1.1, statusEffects: [{ type: 'BURN', chance: 0.5, duration: 3000, power: 10 }] },
  { id: 'archmage_staff', name: 'Archmage Staff', kind: 'STAFF', description: 'Hums with ancient cosmic power.', damageMul: 1.4, cooldownMul: 1.2, splashRadius: 60, passiveSkill: 'Arcane Singularity' },

  // --- Daggers (Dead Cells style: ultra rapid, high crit, bleed) ---
  { id: 'assassin_dagger', name: "Assassin's Dagger", kind: 'DAGGER', description: 'Deadly fast. Slices arteries for massive bleed.', damageMul: 0.85, cooldownMul: 0.55, statusEffects: [{ type: 'BLEED', chance: 0.45, duration: 3000, power: 12 }], passiveSkill: 'Backstab Rush' },
  { id: 'blood_rondel', name: 'Blood Rondel', kind: 'DAGGER', description: 'Steals the life force of bleeding targets.', damageMul: 0.95, cooldownMul: 0.6, statusEffects: [{ type: 'LIFESTEAL', chance: 0.35, duration: 0, power: 4 }], passiveSkill: 'Crimson Frenzy' },

  // --- Scythes (Grim reaper style: wide reaping arc, soul harvest) ---
  { id: 'death_scythe', name: "Death's Scythe", kind: 'SCYTHE', description: 'Harvests the souls of the doomed.', damageMul: 1.5, cooldownMul: 1.25, rangeMul: 1.3, statusEffects: [{ type: 'LIFESTEAL', chance: 0.4, duration: 0, power: 6 }], passiveSkill: 'Soul Harvest' },
  { id: 'abyssal_reaper', name: 'Abyssal Reaper', kind: 'SCYTHE', description: 'Cleaves through hordes with freezing frostbite.', damageMul: 1.3, cooldownMul: 1.15, statusEffects: [{ type: 'FREEZE', chance: 0.5, duration: 2500, power: 0.5 }], passiveSkill: 'Frost Harvest' },

  // --- Spears (Long linear thrust, armor piercing) ---
  { id: 'silver_spear', name: 'Silver Spear', kind: 'SPEAR', description: 'Disciplined weapon with lethal reach.', damageMul: 1.15, cooldownMul: 0.95, rangeMul: 1.4 },
  { id: 'thunder_pike', name: 'Thunder Pike', kind: 'SPEAR', description: 'Crackles with lightning. Pierces through lines of foes.', damageMul: 1.3, cooldownMul: 1.05, rangeMul: 1.5, statusEffects: [{ type: 'STUN', chance: 0.3, duration: 1200, power: 0 }], passiveSkill: 'Chain Lightning' },

  // --- Hammers (Minecraft Dungeons style: heavy ground slam, shockwave, stun) ---
  { id: 'storm_hammer', name: 'Storm Hammer', kind: 'HAMMER', description: 'Crushes skulls and shatters the ground with shockwaves.', damageMul: 1.6, cooldownMul: 1.35, statusEffects: [{ type: 'STUN', chance: 0.4, duration: 1400, power: 0 }], passiveSkill: 'Thunder Slam' },
  { id: 'titan_mallet', name: "Titan's Mallet", kind: 'HAMMER', description: 'Massive blunt force that knocks enemies across the carriage.', damageMul: 1.75, cooldownMul: 1.45, rangeMul: 1.1, passiveSkill: 'Earthquake' },

  // --- Crossbows (Archero style: high velocity piercing bolts) ---
  { id: 'heavy_crossbow', name: 'Heavy Crossbow', kind: 'CROSSBOW', description: 'Launches steel-tipped bolts with catastrophic velocity.', damageMul: 1.45, cooldownMul: 1.25, rangeMul: 1.3, passiveSkill: 'Sniper Piercing' },
  { id: 'repeater_crossbow', name: 'Repeater Crossbow', kind: 'CROSSBOW', description: 'Fires rapid volley of mechanical bolts.', damageMul: 0.9, cooldownMul: 0.65, passiveSkill: 'Bolt Storm' },

  // --- Magic Tomes (Soul Knight / Dark Fantasy: homing elemental bolts) ---
  { id: 'frost_grimoire', name: 'Frost Grimoire', kind: 'TOME', description: 'Summons seeking icicles that freeze enemies solid.', damageMul: 1.05, cooldownMul: 0.85, statusEffects: [{ type: 'FREEZE', chance: 0.6, duration: 2500, power: 0.5 }], passiveSkill: 'Glacial Bloom' },
  { id: 'void_grimoire', name: 'Grimoire of Souls', kind: 'TOME', description: 'Conjures shrieking void wisps that seek blood.', damageMul: 1.25, cooldownMul: 0.95, statusEffects: [{ type: 'POISON', chance: 0.5, duration: 3000, power: 8 }], passiveSkill: 'Void Vortex' },

  // --- Whips (Castlevania / Dead Cells style: sweeping crack, burning lash) ---
  { id: 'fire_whip', name: 'Fire Whip', kind: 'WHIP', description: 'Braided with hellfire. Cracks with scorching fury.', damageMul: 1.1, cooldownMul: 0.85, rangeMul: 1.25, statusEffects: [{ type: 'BURN', chance: 0.5, duration: 3000, power: 9 }], passiveSkill: 'Flame Lash' },
  { id: 'vampire_thorn', name: 'Vampire Thorn', kind: 'WHIP', description: 'Thorny vine soaked in blood. Rips flesh and restores vitality.', damageMul: 1.05, cooldownMul: 0.8, statusEffects: [{ type: 'LIFESTEAL', chance: 0.35, duration: 0, power: 5 }, { type: 'BLEED', chance: 0.4, duration: 2500, power: 10 }], passiveSkill: 'Blood Harvest' },
];

/** Base stats per weapon kind, before template & rarity scaling. */
function baseStatsFor(kind: WeaponKind): Omit<WeaponStats, 'id' | 'name'> {
  switch (kind) {
    case 'SWORD':
      return {
        damage: 14, cooldown: 520, projectileSpeed: 0, projectileLifetime: 0,
        range: 75, knockback: 110, critChance: 0.05, critMultiplier: 1.5,
        projectileCount: 1, projectileSpread: 0, piercingCount: 0,
        kind, arcDegrees: 120,
      };
    case 'BOW':
      return {
        damage: 11, cooldown: 650, projectileSpeed: 420, projectileLifetime: 1000,
        range: 260, knockback: 40, critChance: 0.1, critMultiplier: 1.6,
        projectileCount: 1, projectileSpread: 0, piercingCount: 1,
        kind,
      };
    case 'STAFF':
      return {
        damage: 9, cooldown: 750, projectileSpeed: 240, projectileLifetime: 1100,
        range: 200, knockback: 30, critChance: 0.05, critMultiplier: 1.5,
        projectileCount: 1, projectileSpread: 0, piercingCount: 0,
        kind: 'STAFF', splashRadius: 45,
      };
    case 'DAGGER':
      return {
        damage: 8, cooldown: 280, projectileSpeed: 0, projectileLifetime: 0,
        range: 50, knockback: 30, critChance: 0.25, critMultiplier: 2.0,
        projectileCount: 1, projectileSpread: 0, piercingCount: 0,
        kind: 'DAGGER', arcDegrees: 70,
      };
    case 'SCYTHE':
      return {
        damage: 18, cooldown: 700, projectileSpeed: 0, projectileLifetime: 0,
        range: 95, knockback: 130, critChance: 0.12, critMultiplier: 1.8,
        projectileCount: 1, projectileSpread: 0, piercingCount: 0,
        kind: 'SCYTHE', arcDegrees: 150,
      };
    case 'SPEAR':
      return {
        damage: 13, cooldown: 500, projectileSpeed: 0, projectileLifetime: 0,
        range: 105, knockback: 90, critChance: 0.08, critMultiplier: 1.6,
        projectileCount: 1, projectileSpread: 0, piercingCount: 2,
        kind: 'SPEAR', arcDegrees: 45,
      };
    case 'HAMMER':
      return {
        damage: 22, cooldown: 850, projectileSpeed: 0, projectileLifetime: 0,
        range: 80, knockback: 180, critChance: 0.05, critMultiplier: 1.7,
        projectileCount: 1, projectileSpread: 0, piercingCount: 0,
        kind: 'HAMMER', arcDegrees: 110, splashRadius: 40,
      };
    case 'CROSSBOW':
      return {
        damage: 16, cooldown: 750, projectileSpeed: 480, projectileLifetime: 1100,
        range: 300, knockback: 65, critChance: 0.15, critMultiplier: 1.75,
        projectileCount: 1, projectileSpread: 0, piercingCount: 2,
        kind: 'CROSSBOW',
      };
    case 'TOME':
      return {
        damage: 10, cooldown: 550, projectileSpeed: 290, projectileLifetime: 1300,
        range: 220, knockback: 35, critChance: 0.1, critMultiplier: 1.5,
        projectileCount: 1, projectileSpread: 0.15, piercingCount: 0,
        kind: 'TOME', splashRadius: 25,
      };
    case 'WHIP':
    default:
      return {
        damage: 12, cooldown: 460, projectileSpeed: 0, projectileLifetime: 0,
        range: 90, knockback: 80, critChance: 0.1, critMultiplier: 1.6,
        projectileCount: 1, projectileSpread: 0, piercingCount: 0,
        kind: 'WHIP', arcDegrees: 135,
      };
  }
}

let weaponUidCounter = 0;

export function getLegendaryWeaponSkill(kind: WeaponKind, _templateId: string): ActiveSkillConfig {
  switch (kind) {
    case 'SWORD':
      return {
        id: 'blade_tempest',
        name: 'Vòng Xoáy Kiếm Khí (Blade Tempest)',
        description: 'Vung kiếm 360 độ cực mạnh gây 300% sát thương và hất văng mọi kẻ địch xung quanh.',
        cooldown: 5000,
      };
    case 'BOW':
      return {
        id: 'arrow_rain',
        name: 'Mưa Tên Thần Tốc (Arrow Storm)',
        description: 'Bắn loạt 12 mũi tên xuyên thấu tỏa rộng về phía trước gây sát thương khủng.',
        cooldown: 4500,
      };
    case 'STAFF':
      return {
        id: 'meteor_strike',
        name: 'Thiên Thạch Rơi (Meteor Strike)',
        description: 'Triệu hồi quả thiên thạch khổng lồ phát nổ tại trỏ chuột làm choáng và thiêu đốt.',
        cooldown: 6000,
      };
    case 'DAGGER':
      return {
        id: 'shadow_strike',
        name: 'Ám Sát Hư Không (Shadow Strike)',
        description: 'Lướt xuyên kẻ địch gây 350% sát thương chí mạng và tăng tốc độ đánh.',
        cooldown: 3500,
      };
    case 'SPEAR':
      return {
        id: 'dragon_thrust',
        name: 'Long Thương Đột Phá (Dragon Thrust)',
        description: 'Đâm mũi thương thần lao vút về phía trước xuyên thủng toàn bộ kẻ thù trên đường đi.',
        cooldown: 4500,
      };
    case 'HAMMER':
      return {
        id: 'earthquake_slam',
        name: 'Địa Chấn Cuồng Nộ (Earthquake Slam)',
        description: 'Nện búa xuống đất tạo sóng chấn động cực mạnh làm choáng toàn bộ kẻ địch xung quanh 2.5s.',
        cooldown: 7000,
      };
    case 'CROSSBOW':
      return {
        id: 'piercing_ballista',
        name: 'Xuyên Tâm Thần Tiễn (Ballista Shot)',
        description: 'Bắn một mũi tên đại bác xuyên thẳng qua toàn bộ kẻ thù và vật cản với 400% sát thương.',
        cooldown: 5500,
      };
    case 'TOME':
      return {
        id: 'chain_lightning',
        name: 'Bão Sấm Sét (Chain Lightning)',
        description: 'Phóng ra tia sét giật liên hoàn tiêu diệt tối đa 8 mục tiêu xung quanh.',
        cooldown: 5000,
      };
    case 'SCYTHE':
      return {
        id: 'reapers_harvest',
        name: 'Lưỡi Hái Tử Thần (Reaper Harvest)',
        description: 'Quét lưỡi hái bóng tối hình bán nguyệt khổng lồ, kết liễu quái yếu máu và hồi 25 HP.',
        cooldown: 6000,
      };
    case 'WHIP':
    default:
      return {
        id: 'inferno_lash',
        name: 'Roi Lửa Hỗn Mang (Inferno Lash)',
        description: 'Quất ngọn roi rực lửa kéo kẻ địch lại gần và thiêu đốt chúng dữ dội.',
        cooldown: 4500,
      };
  }
}

/** Build a concrete weapon instance (stats scaled by rarity, full durability). */
export function createWeaponItem(templateId: string, rarity: Rarity): WeaponItem {
  const tpl = WEAPON_TEMPLATES.find(t => t.id === templateId) ?? WEAPON_TEMPLATES[0];
  const base = baseStatsFor(tpl.kind);
  const stats: WeaponStats = {
    ...base,
    id: tpl.id,
    name: tpl.name,
    damage: Math.round(base.damage * tpl.damageMul * RARITY_DAMAGE_MULT[rarity]),
    cooldown: Math.round(base.cooldown * tpl.cooldownMul * RARITY_COOLDOWN_MULT[rarity]),
    range: Math.round(base.range * (tpl.rangeMul ?? 1)),
  };
  if (tpl.kind === 'STAFF' && stats.splashRadius) {
    stats.splashRadius = Math.round(stats.splashRadius * (1 + RARITY_ORDER.indexOf(rarity) * 0.1));
  }
  const maxDurability = RARITY_DURABILITY[rarity];
  const statusEffects = tpl.statusEffects ? tpl.statusEffects.map(se => ({
    ...se,
    chance: Math.min(0.9, se.chance + (RARITY_ORDER.indexOf(rarity) * 0.08)),
    duration: Math.round(se.duration * (1 + RARITY_ORDER.indexOf(rarity) * 0.15)),
    power: Math.round(se.power * RARITY_DAMAGE_MULT[rarity]),
  })) : undefined;

  const activeSkill = rarity === 'LEGENDARY' ? getLegendaryWeaponSkill(tpl.kind, tpl.id) : undefined;
  // Highest tier has active skill on right-click instead of passive on left-click
  const passiveSkill = undefined;

  return {
    uid: `w${++weaponUidCounter}`,
    templateId: tpl.id,
    name: tpl.name,
    kind: tpl.kind,
    rarity,
    stats,
    durability: maxDurability,
    maxDurability,
    statusEffects,
    passiveSkill,
    activeSkill,
    socketedRunes: [],
  };
}

export const RARITY_RUNE_CAPACITY: Record<Rarity, number> = {
  COMMON: 1,
  UNCOMMON: 2,
  RARE: 3,
  EPIC: 4,
  LEGENDARY: 5,
};

export function getMaxRuneSockets(rarity: Rarity): number {
  return RARITY_RUNE_CAPACITY[rarity] ?? 1;
}

export function getWeaponDescription(templateId: string): string {
  return WEAPON_TEMPLATES.find(t => t.id === templateId)?.description ?? '';
}

/** The three weapons offered at the start of a run. */
export const STARTER_WEAPON_IDS: string[] = ['iron_sword', 'hunters_bow', 'apprentice_staff'];

export function createStarterWeapon(templateId: string): WeaponItem {
  return createWeaponItem(templateId, 'COMMON');
}

/** Roll a random weapon drop. Higher carriages shift the odds toward better rarities. */
export function rollWeaponDrop(rng: SeededRandom, carriage: number): WeaponItem {
  const bonus = Math.min(15, carriage * 0.8);
  const weights: number[] = [
    Math.max(25, 60 - bonus * 2), // COMMON
    25,                            // UNCOMMON
    10 + bonus,                    // RARE
    3 + bonus * 0.5,               // EPIC
    Math.max(0.1, 0.4 + bonus * 0.1), // LEGENDARY (reduced drop rate)
  ];
  const total = weights.reduce((a, b) => a + b, 0);
  let roll = rng.nextFloat(0, total);
  let rarity: Rarity = 'COMMON';
  for (let i = 0; i < weights.length; i++) {
    roll -= weights[i];
    if (roll <= 0) { rarity = RARITY_ORDER[i]; break; }
  }
  const tpl = rng.pick(WEAPON_TEMPLATES);
  return createWeaponItem(tpl.id, rarity);
}

export function getNextRarity(rarity: Rarity): Rarity | null {
  const idx = RARITY_ORDER.indexOf(rarity);
  if (idx >= 0 && idx < RARITY_ORDER.length - 1) {
    return RARITY_ORDER[idx + 1];
  }
  return null;
}

export function canFuseWeapons(w1: WeaponItem, w2: WeaponItem): boolean {
  if (!w1 || !w2) return false;
  if (w1.uid === w2.uid) return false;
  if (w1.templateId !== w2.templateId) return false;
  if (w1.rarity !== w2.rarity) return false;
  if (w1.rarity === 'LEGENDARY') return false; // Highest tier cannot fuse
  return true;
}

export function fuseWeapons(
  w1: WeaponItem,
  w2: WeaponItem,
  rng?: SeededRandom
): { newWeapon: WeaponItem; leftoverRunes: RuneItem[] } | null {
  if (!canFuseWeapons(w1, w2)) return null;

  const nextRarity = getNextRarity(w1.rarity);
  if (!nextRarity) return null;

  const newWeapon = createWeaponItem(w1.templateId, nextRarity);
  const maxSockets = getMaxRuneSockets(nextRarity);

  const runes1 = w1.socketedRunes ?? (w1.socketedRune ? [w1.socketedRune] : []);
  const runes2 = w2.socketedRunes ?? (w2.socketedRune ? [w2.socketedRune] : []);
  let allRunes = [...runes1, ...runes2];

  // If combined runes exceed new weapon's capacity, randomize
  if (allRunes.length > maxSockets) {
    if (rng) {
      allRunes = rng.shuffle(allRunes);
    } else {
      allRunes = allRunes.sort(() => Math.random() - 0.5);
    }
  }

  const socketed = allRunes.slice(0, maxSockets);
  const leftoverRunes = allRunes.slice(maxSockets);

  newWeapon.socketedRunes = socketed;
  newWeapon.socketedRune = socketed[0] || null;

  // Apply durability bonuses from socketed runes
  socketed.forEach(r => {
    if (r.statType === 'durability') {
      newWeapon.maxDurability += r.value;
      newWeapon.durability += r.value;
    }
  });

  return { newWeapon, leftoverRunes };
}
