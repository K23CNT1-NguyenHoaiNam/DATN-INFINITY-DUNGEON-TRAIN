import {
  EquipmentConfig,
  EquipmentSlot,
  Rarity,
  RuneItem,
  BagItem,
  PetItem,
  PetFoodItem,
  PetType,
  PetRole,
} from '../types/GameTypes';
import { getNextRarity, RARITY_ORDER } from './weapons';
import { SeededRandom } from '../utils/Random';

/**
 * Catalog of all equipable items in the game.
 * Inspired by Dungeon Train, Soul Knight, Archero, and Dead Cells.
 */

export const EQUIPMENT_CONFIGS: Record<string, EquipmentConfig> = {
  // === HEAD ===
  cloth_hood: {
    id: 'cloth_hood',
    name: 'Cloth Hood',
    description: '+15 Max HP',
    slot: EquipmentSlot.HEAD,
    spriteKey: 'equip_cloth_hood',
    rarity: 'COMMON',
    modMaxHp: 15,
  },
  iron_helm: {
    id: 'iron_helm',
    name: 'Iron Helmet',
    description: '+30 Max HP',
    slot: EquipmentSlot.HEAD,
    spriteKey: 'equip_iron_helm',
    rarity: 'UNCOMMON',
    modMaxHp: 30,
  },
  future_glasses: {
    id: 'future_glasses',
    name: 'Future Glasses',
    description: '+18% Crit Chance',
    slot: EquipmentSlot.HEAD,
    spriteKey: 'equip_future_glasses',
    rarity: 'RARE',
    modCritChance: 0.18,
  },
  crystal_crown: {
    id: 'crystal_crown',
    name: 'Crystal Crown',
    description: '+50 Max HP, +10% Crit Chance',
    slot: EquipmentSlot.HEAD,
    spriteKey: 'equip_crystal_crown',
    rarity: 'EPIC',
    modMaxHp: 50,
    modCritChance: 0.1,
  },
  crown_of_light: {
    id: 'crown_of_light',
    name: 'Crown of Light',
    description: '+60 Max HP. [ACTIVE KEY 1]: Celestial Light (+40 HP)',
    slot: EquipmentSlot.HEAD,
    spriteKey: 'equip_crown_of_light',
    rarity: 'LEGENDARY',
    modMaxHp: 60,
    activeSkill: {
      id: 'celestial_heal',
      name: 'Celestial Light',
      description: 'Restores 40 HP instantly with a burst of holy light',
      cooldown: 25000,
    },
  },
  demon_crown: {
    id: 'demon_crown',
    name: 'Demon Crown',
    description: '+50% Damage, -20 Max HP. [ACTIVE KEY 1]: Demonic Frenzy',
    slot: EquipmentSlot.HEAD,
    spriteKey: 'equip_demon_crown',
    rarity: 'LEGENDARY',
    modDamage: 0.5,
    modMaxHp: -20,
    activeSkill: {
      id: 'demon_frenzy',
      name: 'Demonic Frenzy',
      description: '+80% Damage & +40 Speed for 6 seconds',
      cooldown: 20000,
      duration: 6000,
    },
  },

  // === CHEST ===
  leather_vest: {
    id: 'leather_vest',
    name: 'Leather Vest',
    description: '+15 Max HP, +5 Speed',
    slot: EquipmentSlot.CHEST,
    spriteKey: 'equip_leather_vest',
    rarity: 'COMMON',
    modMaxHp: 15,
    modSpeed: 5,
  },
  scarab_shell: {
    id: 'scarab_shell',
    name: 'Scarab Shell',
    description: '+30 Max HP, -8 Speed',
    slot: EquipmentSlot.CHEST,
    spriteKey: 'equip_scarab_shell',
    rarity: 'UNCOMMON',
    modMaxHp: 30,
    modSpeed: -8,
  },
  chainmail_armor: {
    id: 'chainmail_armor',
    name: 'Chainmail Armor',
    description: '+40 Max HP, +10% Damage',
    slot: EquipmentSlot.CHEST,
    spriteKey: 'equip_chainmail',
    rarity: 'RARE',
    modMaxHp: 40,
    modDamage: 0.1,
  },
  dragon_scale_mail: {
    id: 'dragon_scale_mail',
    name: 'Dragon Scale Mail',
    description: '+55 Max HP, +20% Damage',
    slot: EquipmentSlot.CHEST,
    spriteKey: 'equip_dragon_scale',
    rarity: 'EPIC',
    modMaxHp: 55,
    modDamage: 0.2,
  },
  knights_mantle: {
    id: 'knights_mantle',
    name: "Knight's Mantle",
    description: '+35 Max HP, +20% Atk Spd. [ACTIVE KEY 2]: Aegis Shield (Immunity 3.5s)',
    slot: EquipmentSlot.CHEST,
    spriteKey: 'equip_knights_mantle',
    rarity: 'LEGENDARY',
    modMaxHp: 35,
    modAttackSpeed: 0.2,
    activeSkill: {
      id: 'aegis_shield',
      name: 'Aegis Shield',
      description: 'Shields player from all damage for 3.5 seconds',
      cooldown: 26000,
      duration: 3500,
    },
  },

  // === BOOTS ===
  worn_boots: {
    id: 'worn_boots',
    name: 'Worn Boots',
    description: '+15 Speed',
    slot: EquipmentSlot.BOOTS,
    spriteKey: 'equip_worn_boots',
    rarity: 'COMMON',
    modSpeed: 15,
  },
  traveler_boots: {
    id: 'traveler_boots',
    name: "Traveler's Boots",
    description: '+25 Speed, +10 Max HP',
    slot: EquipmentSlot.BOOTS,
    spriteKey: 'equip_traveler_boots',
    rarity: 'UNCOMMON',
    modSpeed: 25,
    modMaxHp: 10,
  },
  wind_boots: {
    id: 'wind_boots',
    name: 'Wind Boots',
    description: '+45 Speed',
    slot: EquipmentSlot.BOOTS,
    spriteKey: 'equip_wind_boots',
    rarity: 'RARE',
    modSpeed: 45,
  },
  phantom_treads: {
    id: 'phantom_treads',
    name: 'Phantom Treads',
    description: '+40 Speed, +10% Lifesteal',
    slot: EquipmentSlot.BOOTS,
    spriteKey: 'equip_phantom_treads',
    rarity: 'EPIC',
    modSpeed: 40,
    modLifeSteal: 0.1,
  },
  magma_boots: {
    id: 'magma_boots',
    name: 'Magma Boots',
    description: '+35 Speed. [ACTIVE KEY 3]: Volcanic Dash (Shockwave & Burn)',
    slot: EquipmentSlot.BOOTS,
    spriteKey: 'equip_magma_boots',
    rarity: 'LEGENDARY',
    modSpeed: 35,
    specialEffect: 'fire_trail',
    activeSkill: {
      id: 'volcanic_dash',
      name: 'Volcanic Dash',
      description: 'Dash explosively forward, triggering an eruption that ignites enemies',
      cooldown: 12000,
      duration: 4000,
    },
  },

  // === ACCESSORY ===
  copper_ring: {
    id: 'copper_ring',
    name: 'Copper Ring',
    description: '+10% Damage',
    slot: EquipmentSlot.ACCESSORY,
    spriteKey: 'equip_copper_ring',
    rarity: 'COMMON',
    modDamage: 0.1,
  },
  wooden_amulet: {
    id: 'wooden_amulet',
    name: 'Carved Amulet',
    description: '+8% Crit Chance, +15 Max HP',
    slot: EquipmentSlot.ACCESSORY,
    spriteKey: 'equip_wooden_amulet',
    rarity: 'UNCOMMON',
    modCritChance: 0.08,
    modMaxHp: 15,
  },
  energy_amulet: {
    id: 'energy_amulet',
    name: 'Energy Amulet',
    description: '+12% Lifesteal',
    slot: EquipmentSlot.ACCESSORY,
    spriteKey: 'equip_energy_amulet',
    rarity: 'RARE',
    modLifeSteal: 0.12,
  },
  shadow_ring: {
    id: 'shadow_ring',
    name: 'Shadow Ring',
    description: '+15% Crit Chance, +15% Attack Speed',
    slot: EquipmentSlot.ACCESSORY,
    spriteKey: 'equip_shadow_ring',
    rarity: 'EPIC',
    modCritChance: 0.15,
    modAttackSpeed: 0.15,
  },
  berserker_ring: {
    id: 'berserker_ring',
    name: 'Berserker Ring',
    description: '+25% Damage, +25% Atk Spd. [ACTIVE KEY 4]: Blood Rush',
    slot: EquipmentSlot.ACCESSORY,
    spriteKey: 'equip_berserker_ring',
    rarity: 'LEGENDARY',
    modDamage: 0.25,
    modAttackSpeed: 0.25,
    activeSkill: {
      id: 'blood_rush',
      name: 'Blood Rush',
      description: '+50% Attack Speed and +25% Lifesteal for 5 seconds',
      cooldown: 18000,
      duration: 5000,
    },
  },
};

// ============================================================
//  Replaceable Bags Catalog
// ============================================================

export interface BagTemplate {
  id: string;
  name: string;
  description: string;
  rarity: Rarity;
  capacity: number;
  buffDesc: string;
  debuffDesc: string;
  modSpeed?: number;
  modMaxHp?: number;
  modDamage?: number;
  modAttackSpeed?: number;
  spriteKey: string;
}

export const BAG_CONFIGS: Record<string, BagTemplate> = {
  bag_pouch: {
    id: 'bag_pouch',
    name: 'Light Runner Pouch',
    description: 'Compact pouch built for speed over storage.',
    rarity: 'COMMON',
    capacity: 9,
    buffDesc: '+12 Movement Speed',
    debuffDesc: 'Standard 9 slots',
    modSpeed: 12,
    spriteKey: 'icon_bag_pouch',
  },
  bag_adventurer: {
    id: 'bag_adventurer',
    name: "Adventurer's Rucksack",
    description: 'Sturdy leather rucksack offering 12 slots and extra health.',
    rarity: 'UNCOMMON',
    capacity: 12,
    buffDesc: '12 Slots, +25 Max HP',
    debuffDesc: '-6 Movement Speed',
    modMaxHp: 25,
    modSpeed: -6,
    spriteKey: 'icon_bag_adventurer',
  },
  bag_quiver: {
    id: 'bag_quiver',
    name: "Ranger's Quiver Bag",
    description: 'Sleek combat pack that enhances attack velocity.',
    rarity: 'RARE',
    capacity: 12,
    buffDesc: '12 Slots, +20% Attack Speed',
    debuffDesc: '-15 Max HP',
    modAttackSpeed: 0.2,
    modMaxHp: -15,
    spriteKey: 'icon_bag_quiver',
  },
  bag_ironclad: {
    id: 'bag_ironclad',
    name: 'Ironclad Haversack',
    description: 'Heavily reinforced military haversack with 15 storage slots.',
    rarity: 'EPIC',
    capacity: 15,
    buffDesc: '15 Slots, +45 Max HP',
    debuffDesc: '-14 Movement Speed',
    modMaxHp: 45,
    modSpeed: -14,
    spriteKey: 'icon_bag_ironclad',
  },
  bag_void: {
    id: 'bag_void',
    name: 'Void Pocket Dimension',
    description: 'A dark dimensional rift bag holding 18 items with raw void power.',
    rarity: 'LEGENDARY',
    capacity: 18,
    buffDesc: '18 Slots, +30% Damage, +10% Atk Speed',
    debuffDesc: '-20 Max HP',
    modDamage: 0.3,
    modAttackSpeed: 0.1,
    modMaxHp: -20,
    spriteKey: 'icon_bag_void',
  },
};

// ============================================================
//  Runes Catalog
// ============================================================

export interface RuneTemplate {
  id: string;
  name: string;
  description: string;
  rarity: Rarity;
  statType: 'damage' | 'crit' | 'speed' | 'maxHp' | 'lifesteal' | 'durability';
  value: number;
  spriteKey: string;
}

export const RUNE_CONFIGS: Record<string, RuneTemplate> = {
  rune_ruby: {
    id: 'rune_ruby',
    name: 'Ruby Rune of Power',
    description: '+20% Damage when socketed',
    rarity: 'RARE',
    statType: 'damage',
    value: 0.2,
    spriteKey: 'rune_ruby',
  },
  rune_sapphire: {
    id: 'rune_sapphire',
    name: 'Sapphire Rune of Celerity',
    description: '+30 Speed when socketed',
    rarity: 'UNCOMMON',
    statType: 'speed',
    value: 30,
    spriteKey: 'rune_sapphire',
  },
  rune_emerald: {
    id: 'rune_emerald',
    name: 'Emerald Rune of Vitality',
    description: '+35 Max HP when socketed',
    rarity: 'UNCOMMON',
    statType: 'maxHp',
    value: 35,
    spriteKey: 'rune_emerald',
  },
  rune_topaz: {
    id: 'rune_topaz',
    name: 'Topaz Rune of Lethality',
    description: '+15% Crit Chance when socketed',
    rarity: 'RARE',
    statType: 'crit',
    value: 0.15,
    spriteKey: 'rune_topaz',
  },
  rune_amethyst: {
    id: 'rune_amethyst',
    name: 'Amethyst Rune of Vampirism',
    description: '+10% Lifesteal when socketed',
    rarity: 'EPIC',
    statType: 'lifesteal',
    value: 0.1,
    spriteKey: 'rune_amethyst',
  },
  rune_diamond: {
    id: 'rune_diamond',
    name: 'Diamond Rune of Eternity',
    description: '+60 Max Durability & +15% Damage when socketed',
    rarity: 'LEGENDARY',
    statType: 'durability',
    value: 60,
    spriteKey: 'rune_diamond',
  },
};

// ============================================================
//  Pets Catalog
// ============================================================

export interface PetTemplate {
  id: string;
  name: string;
  description: string;
  rarity: Rarity;
  petType: PetType;
  role: PetRole;
  spriteKey: string;
}

export const PET_CONFIGS: Record<string, PetTemplate> = {
  pet_baby_dragon: {
    id: 'pet_baby_dragon',
    name: 'Inferno Dragonling',
    description: '[RANGED] Shoots explosive fireballs at enemies, inflicting Burn',
    rarity: 'LEGENDARY',
    petType: 'BABY_DRAGON',
    role: 'RANGED',
    spriteKey: 'pet_baby_dragon',
  },
  pet_ghost_wisp: {
    id: 'pet_ghost_wisp',
    name: 'Ethereal Wisp',
    description: '[BUFF] Channels healing light restoring HP and granting +Speed & +Damage buffs',
    rarity: 'EPIC',
    petType: 'GHOST_WISP',
    role: 'BUFF',
    spriteKey: 'pet_ghost_wisp',
  },
  pet_slime_buddy: {
    id: 'pet_slime_buddy',
    name: 'Slime Buddy',
    description: '[DEBUFF] Emits toxic slime slowing enemies and making them Vulnerable (+30% dmg)',
    rarity: 'RARE',
    petType: 'SLIME_BUDDY',
    role: 'DEBUFF',
    spriteKey: 'pet_slime_buddy',
  },
  pet_skeleton_hound: {
    id: 'pet_skeleton_hound',
    name: 'Skeleton Hound',
    description: '[BRAWLER] Viciously lunges at melee attackers, knocking back and stunning them',
    rarity: 'UNCOMMON',
    petType: 'SKELETON_HOUND',
    role: 'BRAWLER',
    spriteKey: 'pet_skeleton_hound',
  },
};

// ============================================================
//  Factory Helpers
// ============================================================

let itemUidCounter = 1;

export function createRuneItem(templateId: string): RuneItem {
  const t = RUNE_CONFIGS[templateId] || RUNE_CONFIGS['rune_ruby'];
  return {
    uid: `rune_${templateId}_${Date.now()}_${itemUidCounter++}`,
    id: t.id,
    name: t.name,
    description: t.description,
    rarity: t.rarity,
    statType: t.statType,
    value: t.value,
    spriteKey: t.spriteKey,
  };
}

export function createBagItem(templateId: string): BagItem {
  const t = BAG_CONFIGS[templateId] || BAG_CONFIGS['bag_pouch'];
  return {
    uid: `bag_${templateId}_${Date.now()}_${itemUidCounter++}`,
    id: t.id,
    name: t.name,
    description: t.description,
    rarity: t.rarity,
    capacity: t.capacity,
    buffDesc: t.buffDesc,
    debuffDesc: t.debuffDesc,
    modSpeed: t.modSpeed,
    modMaxHp: t.modMaxHp,
    modDamage: t.modDamage,
    modAttackSpeed: t.modAttackSpeed,
    spriteKey: t.spriteKey,
  };
}

export function createPetItem(templateId: string): PetItem {
  const t = PET_CONFIGS[templateId] || PET_CONFIGS['pet_baby_dragon'];
  return {
    uid: `pet_${templateId}_${Date.now()}_${itemUidCounter++}`,
    id: t.id,
    name: t.name,
    description: t.description,
    rarity: t.rarity,
    petType: t.petType,
    role: t.role,
    spriteKey: t.spriteKey,
    buffs: { damageMul: 1.0, cooldownMul: 1.0, rangeBonus: 0, critBonus: 0 },
  };
}

export interface PetFoodTemplate {
  id: string;
  name: string;
  description: string;
  rarity: Rarity;
  spriteKey: string;
  effectType: 'damage' | 'cooldown' | 'range' | 'crit';
  effectValue: number;
}

export const PET_FOOD_CONFIGS: Record<string, PetFoodTemplate> = {
  food_meat: {
    id: 'food_meat',
    name: 'Thịt Nướng Rồng Con (Dragon Meat)',
    description: '+20% Sát thương đòn đánh cho Pet',
    rarity: 'UNCOMMON',
    spriteKey: 'food_meat',
    effectType: 'damage',
    effectValue: 0.2,
  },
  food_fish: {
    id: 'food_fish',
    name: 'Cá Băng Ma Thuật (Magic Icefish)',
    description: '-15% Hồi chiêu kỹ năng cho Pet (ra đòn nhanh hơn)',
    rarity: 'RARE',
    spriteKey: 'food_fish',
    effectType: 'cooldown',
    effectValue: 0.15,
  },
  food_berry: {
    id: 'food_berry',
    name: 'Quả Mọng Ánh Sáng (Solar Berry)',
    description: '+25% Tầm tác chiến & diện tích ảnh hưởng của Pet',
    rarity: 'UNCOMMON',
    spriteKey: 'food_berry',
    effectType: 'range',
    effectValue: 0.25,
  },
  food_bone: {
    id: 'food_bone',
    name: 'Khúc Xương Cổ Đại (Ancient Bone)',
    description: '+15% Tỷ lệ chí mạng & làm choáng cho Pet',
    rarity: 'RARE',
    spriteKey: 'food_bone',
    effectType: 'crit',
    effectValue: 0.15,
  },
  food_elixir: {
    id: 'food_elixir',
    name: 'Tiên Dược Đồng Hành (Companion Elixir)',
    description: '+15% Toàn diện mọi chỉ số cho Pet',
    rarity: 'EPIC',
    spriteKey: 'food_elixir',
    effectType: 'damage',
    effectValue: 0.25,
  },
};

export function createPetFoodItem(templateId: string, count: number = 1): PetFoodItem {
  const t = PET_FOOD_CONFIGS[templateId] || PET_FOOD_CONFIGS['food_meat'];
  return {
    uid: `food_${templateId}_${Date.now()}_${itemUidCounter++}`,
    id: t.id,
    name: t.name,
    description: t.description,
    rarity: t.rarity,
    spriteKey: t.spriteKey,
    effectType: t.effectType,
    effectValue: t.effectValue,
    count: Math.min(10, Math.max(1, count)),
  };
}

export function canFusePets(p1: PetItem, p2: PetItem): boolean {
  if (!p1 || !p2) return false;
  if (p1.uid === p2.uid) return false;
  if (p1.petType !== p2.petType) return false;
  if (p1.rarity !== p2.rarity) return false;
  if (p1.rarity === 'LEGENDARY') return false;
  return true;
}

export function fusePets(p1: PetItem, p2: PetItem): PetItem | null {
  if (!canFusePets(p1, p2)) return null;

  const nextRarity = getNextRarity(p1.rarity);
  if (!nextRarity) return null;

  const newPet = createPetItem(p1.id);
  newPet.rarity = nextRarity;

  // Transfer and accumulate all stats from food eaten previously by both pets
  const buffs1 = p1.buffs || { damageMul: 1.0, cooldownMul: 1.0, rangeBonus: 0, critBonus: 0 };
  const buffs2 = p2.buffs || { damageMul: 1.0, cooldownMul: 1.0, rangeBonus: 0, critBonus: 0 };

  const damageBonus = (buffs1.damageMul - 1.0) + (buffs2.damageMul - 1.0);
  const cdrBonus = (1.0 - buffs1.cooldownMul) + (1.0 - buffs2.cooldownMul);
  const rangeBonus = buffs1.rangeBonus + buffs2.rangeBonus;
  const critBonus = buffs1.critBonus + buffs2.critBonus;

  newPet.buffs = {
    damageMul: Number((1.0 + damageBonus).toFixed(2)),
    cooldownMul: Number(Math.max(0.2, 1.0 - cdrBonus).toFixed(2)),
    rangeBonus,
    critBonus,
  };

  return newPet;
}

export const GEAR_BASE_DURABILITY: Record<Rarity, number> = {
  COMMON: 50,
  UNCOMMON: 80,
  RARE: 120,
  EPIC: 170,
  LEGENDARY: 240,
};

export function createEquipmentItem(id: string): EquipmentConfig {
  const tpl = EQUIPMENT_CONFIGS[id];
  if (!tpl) {
    throw new Error(`Unknown equipment template ${id}`);
  }
  const rarity = tpl.rarity || 'COMMON';
  const isMainGear = [
    EquipmentSlot.HEAD,
    EquipmentSlot.CHEST,
    EquipmentSlot.BOOTS,
    EquipmentSlot.ACCESSORY,
  ].includes(tpl.slot);

  const maxDur = isMainGear ? (GEAR_BASE_DURABILITY[rarity] ?? 50) : undefined;

  return {
    ...tpl,
    uid: `equip_${id}_${Date.now()}_${itemUidCounter++}`,
    durability: maxDur,
    maxDurability: maxDur,
    socketedRunes: [],
    socketedRune: null,
  };
}

export function rollEquipmentDrop(rng: SeededRandom, carriage: number): EquipmentConfig {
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

  const matchingTemplates = Object.values(EQUIPMENT_CONFIGS).filter(
    tpl => (tpl.rarity || 'COMMON') === rarity
  );

  const chosenTpl = matchingTemplates.length > 0
    ? rng.pick(matchingTemplates)
    : rng.pick(Object.values(EQUIPMENT_CONFIGS));

  return createEquipmentItem(chosenTpl.id);
}

