/**
 * Core type definitions for Infinite Dungeon Rail
 */

// === Enums ===

export enum RoomType {
  STANDARD = 'STANDARD',
  ELITE = 'ELITE',
  TREASURE = 'TREASURE',
  TRAP = 'TRAP',
  REST = 'REST',
  EVENT = 'EVENT',
  BOSS = 'BOSS',
}

export enum UpgradeRarity {
  COMMON = 'COMMON',
  UNCOMMON = 'UNCOMMON',
  RARE = 'RARE',
  EPIC = 'EPIC',
  LEGENDARY = 'LEGENDARY',
}

export enum EliteModifier {
  FAST = 'FAST',
  ARMORED = 'ARMORED',
  FRENZIED = 'FRENZIED',
  SPLITTER = 'SPLITTER',
  VAMPIRIC = 'VAMPIRIC',
}

export enum EnemyType {
  CRAWLER = 'CRAWLER',
  DART_BEETLE = 'DART_BEETLE',
  CHARGER = 'CHARGER',
  WISP = 'WISP',
  GUARD = 'GUARD',
  
  // Boss Minions
  MINI_SLIME = 'MINI_SLIME',
  SKELETON = 'SKELETON',
  BAT = 'BAT',
  SPIDER = 'SPIDER',
  MINI_GOLEM = 'MINI_GOLEM',
  GHOST = 'GHOST',
  FIRE_WISP = 'FIRE_WISP',
  SAPLING = 'SAPLING',
  LITTLE_MIMIC = 'LITTLE_MIMIC',
  CRYSTAL_SHARD = 'CRYSTAL_SHARD',
  SHADOW_CLONE = 'SHADOW_CLONE',
  VOID_SPAWN = 'VOID_SPAWN',

  // Bosses
  SLIME_KING = 'SLIME_KING',
  GOBLIN_KING = 'GOBLIN_KING',
  NECROMANCER = 'NECROMANCER',
  VAMPIRE_LORD = 'VAMPIRE_LORD',
  SPIDER_QUEEN = 'SPIDER_QUEEN',
  GOLEM = 'GOLEM',
  PHANTOM_KNIGHT = 'PHANTOM_KNIGHT',
  DRAGON_WHELP = 'DRAGON_WHELP',
  CORRUPT_TREANT = 'CORRUPT_TREANT',
  MIMIC_KING = 'MIMIC_KING',
  CRYSTAL_BEHEMOTH = 'CRYSTAL_BEHEMOTH',
  SHADOW_ASSASSIN = 'SHADOW_ASSASSIN',
  VOID_CULTIST = 'VOID_CULTIST',
}

export enum PlayerState {
  IDLE = 'IDLE',
  WALKING = 'WALKING',
  HURT = 'HURT',
  ATTACK = 'ATTACK',
  DEATH = 'DEATH',
}

export const BOSS_TYPES = [
  EnemyType.SLIME_KING,
  EnemyType.GOBLIN_KING,
  EnemyType.NECROMANCER,
  EnemyType.VAMPIRE_LORD,
  EnemyType.SPIDER_QUEEN,
  EnemyType.GOLEM,
  EnemyType.PHANTOM_KNIGHT,
  EnemyType.DRAGON_WHELP,
  EnemyType.CORRUPT_TREANT,
  EnemyType.MIMIC_KING,
  EnemyType.CRYSTAL_BEHEMOTH,
  EnemyType.SHADOW_ASSASSIN,
  EnemyType.VOID_CULTIST,
];

// === Interfaces ===

export interface WeaponStats {
  id: string;
  name: string;
  damage: number;
  cooldown: number;
  projectileSpeed: number;
  projectileLifetime: number;
  range: number;
  knockback: number;
  critChance: number;
  critMultiplier: number;
  projectileCount: number;
  projectileSpread: number;
  piercingCount: number;
  /** Attack style: SWORD = melee arc, BOW = fast piercing arrow, STAFF = magic orb with splash */
  kind: WeaponKind;
  /** STAFF: radius of splash damage on hit */
  splashRadius?: number;
  /** SWORD: width of the slash arc in degrees */
  arcDegrees?: number;
}

export type EnemyRole = 'MELEE' | 'RANGED' | 'MAGE' | 'SUMMONER' | 'TANK' | 'SUPPORT';

export interface EnemyConfig {
  id: string;
  name: string;
  type: EnemyType;
  hp: number;
  contactDamage: number;
  speed: number;
  xpValue: number;
  dropChance: number;
  spriteKey: string;
  role?: EnemyRole;
}

export interface UpgradeConfig {
  id: string;
  name: string;
  description: string;
  rarity: UpgradeRarity;
  iconKey: string;
  effectType: string;
  effectValue: number;
  maxStacks: number;
}

export interface RoomTemplate {
  id: string;
  name: string;
  type: RoomType;
  width: number;
  height: number;
  enemySlots: { x: number; y: number }[];
  decorationSlots: { x: number; y: number; type: string }[];
  entryPoint: { x: number; y: number };
  exitPoint: { x: number; y: number };
}

export interface PlayerStats {
  maxHp: number;
  currentHp: number;
  speed: number;
  damage: number;
  attackSpeed: number;
  critChance: number;
  critMultiplier: number;
  projectileCount: number;
  projectileSpeed: number;
  piercingCount: number;
  knockback: number;
  lifeSteal: number;
}

export interface RunStateData {
  seed: number;
  currentCarriage: number;
  score: number;
  level: number;
  xp: number;
  xpToNextLevel: number;
  
  // Stats
  basePlayerStats: PlayerStats;
  playerStats: PlayerStats; // Computed dynamically
  hpLost: number;           // Tracks taken damage across maxHp changes
  
  // Progression
  activeUpgrades: ActiveUpgrade[];
  weaponStats: WeaponStats;
  /** The weapon instance currently wielded (null = bare fists, e.g. after the weapon broke) */
  equippedWeapon: WeaponItem | null;
  equippedGear: Partial<Record<EquipmentSlot, EquipmentConfig>>;
  equippedBag: BagItem | null;
  equippedPet: PetItem | null;
  equippedPets: (PetItem | null)[];
  /** Backpack. Fixed-length array (length = inventoryCapacity), null = empty slot */
  inventory: (InventoryItem | null)[];
  inventoryCapacity: number;
  
  carriagesCleared: number;
}

export interface ActiveUpgrade {
  upgradeId: string;
  effectType: string;
  effectValue: number;
  stacks: number;
}

export interface DifficultyParams {
  enemyHpMultiplier: number;
  enemyDamageMultiplier: number;
  enemySpeedMultiplier: number;
  enemyCountMultiplier: number;
  eliteChance: number;
}

export interface PersistentData {
  bestScore: number;
  bestCarriage: number;
  settings: GameSettings;
}

export interface GameSettings {
  musicVolume: number;
  sfxVolume: number;
  screenShake: boolean;
}

export interface DropTableEntry {
  type: 'xp' | 'health' | 'equipment' | 'weapon';
  weight: number;
  value?: number;
  itemId?: string;
}

// === Equipment System ===

export enum EquipmentSlot {
  HEAD = 'HEAD',
  CHEST = 'CHEST',
  BOOTS = 'BOOTS',
  ACCESSORY = 'ACCESSORY',
  WEAPON = 'WEAPON',
  BAG = 'BAG',
  PET = 'PET',
  PET_1 = 'PET_1',
  PET_2 = 'PET_2',
  PET_3 = 'PET_3',
}

export type Rarity = 'COMMON' | 'UNCOMMON' | 'RARE' | 'EPIC' | 'LEGENDARY';

export interface ActiveSkillConfig {
  id: string;
  name: string;
  description: string;
  cooldown: number; // in ms
  duration?: number; // in ms
  iconKey?: string;
}

export interface EquipmentConfig {
  uid?: string;
  id: string;
  name: string;
  description: string;
  slot: EquipmentSlot;
  spriteKey: string;
  rarity?: Rarity;

  // Durability for main gear (HEAD, CHEST, BOOTS, ACCESSORY)
  durability?: number;
  maxDurability?: number;

  // Stat modifiers
  modMaxHp?: number;        // Additive
  modSpeed?: number;        // Additive
  modDamage?: number;       // Additive or Multiplicative
  modAttackSpeed?: number;  // Multiplicative
  modCritChance?: number;   // Additive
  modLifeSteal?: number;    // Additive
  
  specialEffect?: string; 
  activeSkill?: ActiveSkillConfig; // Active skill for Legendary gear!
  socketedRune?: RuneItem | null;
  socketedRunes?: RuneItem[];
}

// ============================================================
//  Weapons, Status Effects & Runes
// ============================================================

export type WeaponKind =
  | 'SWORD'
  | 'BOW'
  | 'STAFF'
  | 'DAGGER'
  | 'SPEAR'
  | 'HAMMER'
  | 'CROSSBOW'
  | 'TOME'
  | 'SCYTHE'
  | 'WHIP';

export type StatusEffectType = 'BURN' | 'FREEZE' | 'POISON' | 'BLEED' | 'STUN' | 'LIFESTEAL';

export interface WeaponStatusEffect {
  type: StatusEffectType;
  chance: number;   // e.g. 0.35 (35%)
  duration: number; // in ms
  power: number;    // damage per tick or slow factor
}

/** A concrete weapon the player owns: template + rarity + remaining durability. */
export interface WeaponItem {
  uid: string;
  templateId: string;
  name: string;
  kind: WeaponKind;
  rarity: Rarity;
  stats: WeaponStats;
  durability: number;
  maxDurability: number;
  statusEffects?: WeaponStatusEffect[];
  passiveSkill?: string;
  activeSkill?: ActiveSkillConfig; // Active skill for Legendary weapons (Right Click)!
  socketedRune?: RuneItem | null;
  socketedRunes?: RuneItem[];
}

export interface RuneItem {
  uid: string;
  id: string;
  name: string;
  description: string;
  rarity: Rarity;
  statType: 'damage' | 'crit' | 'speed' | 'maxHp' | 'lifesteal' | 'durability';
  value: number;
  spriteKey: string;
}

export interface BagItem {
  uid: string;
  id: string;
  name: string;
  description: string;
  rarity: Rarity;
  capacity: number; // 9, 12, 15, 18 slots
  buffDesc: string;
  debuffDesc: string;
  modSpeed?: number;
  modMaxHp?: number;
  modDamage?: number;
  modAttackSpeed?: number;
  spriteKey: string;
}

export type PetType = 'BABY_DRAGON' | 'GHOST_WISP' | 'SLIME_BUDDY' | 'SKELETON_HOUND';
export type PetRole = 'BUFF' | 'DEBUFF' | 'RANGED' | 'BRAWLER';

export interface PetBuffs {
  damageMul: number;
  cooldownMul: number;
  rangeBonus: number;
  critBonus: number;
}

export interface PetItem {
  uid: string;
  id: string;
  name: string;
  description: string;
  rarity: Rarity;
  petType: PetType;
  role: PetRole;
  spriteKey: string;
  buffs?: PetBuffs;
}

export interface PetFoodItem {
  uid: string;
  id: string;
  name: string;
  description: string;
  rarity: Rarity;
  spriteKey: string;
  effectType: 'damage' | 'cooldown' | 'range' | 'crit';
  effectValue: number;
  count: number;
}

export type InventoryItem =
  | { kind: 'weapon'; weapon: WeaponItem }
  | { kind: 'gear'; gear: EquipmentConfig }
  | { kind: 'rune'; rune: RuneItem; count?: number }
  | { kind: 'bag'; bag: BagItem }
  | { kind: 'pet'; pet: PetItem }
  | { kind: 'petFood'; food: PetFoodItem; count: number };
