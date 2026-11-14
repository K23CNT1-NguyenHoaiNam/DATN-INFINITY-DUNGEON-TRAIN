import * as Phaser from 'phaser';
import {
  GAME_WIDTH,
  GAME_HEIGHT,
  ROOM_TILE_SIZE,
  DEBUG_MODE,
  INVULNERABILITY_DURATION,
  BOSS_INTERVAL,
} from '../game/GameConstants';
import { GAME_CONFIG } from '../game/GameConfig';
import { RunState } from '../systems/RunState';
import { DifficultySystem } from '../systems/DifficultySystem';
import { UpgradeSystem } from '../systems/UpgradeSystem';
import { SeededRandom } from '../utils/Random';
import { ENEMY_CONFIGS } from '../data/enemies';
import { ROOM_TEMPLATES } from '../data/rooms';
import {
  EQUIPMENT_CONFIGS,
  BAG_CONFIGS,
  RUNE_CONFIGS,
  PET_CONFIGS,
  PET_FOOD_CONFIGS,
  createRuneItem,
  createBagItem,
  createPetItem,
  createPetFoodItem,
  createEquipmentItem,
  rollEquipmentDrop,
} from '../data/equipment';
import { EnemyType, RoomType, BOSS_TYPES, EquipmentSlot } from '../types/GameTypes';
import type {
  EnemyConfig,
  RoomTemplate,
  WeaponItem,
  InventoryItem,
  RuneItem,
  BagItem,
  PetItem,
  PetFoodItem,
  WeaponKind,
  WeaponStatusEffect,
  EquipmentConfig,
} from '../types/GameTypes';
import { rollWeaponDrop, RARITY_COLOR_HEX } from '../data/weapons';
import { HealthBar } from '../ui/HealthBar';
import { EnemyHealthBar } from '../ui/EnemyHealthBar';
import { DamageNumberManager } from '../ui/DamageNumbers';
import { CarriageHUD } from '../ui/CarriageHUD';
import { XPBar } from '../ui/XPBar';
import { EquipmentHUD } from '../ui/EquipmentHUD';

/**
 * RunScene — the core gameplay scene.
 * Handles player movement, auto-attack, enemies, rooms, XP, and level-up flow.
 */
export class RunScene extends Phaser.Scene {
  // === Core state ===
  private runState!: RunState;
  private rng!: SeededRandom;
  private difficulty!: DifficultySystem;

  // === Player ===
  private player!: Phaser.Physics.Arcade.Sprite;
  private cursors!: Phaser.Types.Input.Keyboard.CursorKeys;
  private wasd!: Record<string, Phaser.Input.Keyboard.Key>;
  private isPlayerDead: boolean = false;
  private isInvulnerable: boolean = false;
  private lastAttackTime: number = 0;
  private isMoving: boolean = false;

  // === Groups ===
  private enemies!: Phaser.Physics.Arcade.Group;
  private projectiles!: Phaser.Physics.Arcade.Group;
  private enemyProjectiles!: Phaser.Physics.Arcade.Group;
  private pickups!: Phaser.Physics.Arcade.Group;
  private walls!: Phaser.Physics.Arcade.StaticGroup;
  private destructibleObstacles!: Phaser.Physics.Arcade.StaticGroup;
  private indestructibleObstacles!: Phaser.Physics.Arcade.StaticGroup;

  // === Room state & Waves ===
  private enemiesAlive: number = 0;
  private totalEnemiesInRoom: number = 0;
  private roomCleared: boolean = false;
  private exitZone!: Phaser.GameObjects.Zone;
  private exitCollider: Phaser.Physics.Arcade.Collider | null = null;
  private isTransitioningCarriage: boolean = false;
  private currentRoom!: RoomTemplate;
  private doorSprites: Phaser.GameObjects.Image[] = [];
  private currentBossType: EnemyType | null = null;
  private currentWave: number = 1;
  private totalWaves: number = 1;
  private isWaveSpawning: boolean = false;

  // === Pet & Active Skills ===
  private spaceKey!: Phaser.Input.Keyboard.Key;
  private qKey!: Phaser.Input.Keyboard.Key;
  private key1!: Phaser.Input.Keyboard.Key;
  private key2!: Phaser.Input.Keyboard.Key;
  private key3!: Phaser.Input.Keyboard.Key;
  private key4!: Phaser.Input.Keyboard.Key;
  private lastActiveSkillTime: number = 0;
  private lastWeaponSkillTime: number = 0;
  private lastShieldInvulnTime: number = 0;
  private lastRegenTime: number = 0;
  private gearSkillCooldowns: Partial<Record<EquipmentSlot, number>> = {};
  private petCompanions: Map<number, Phaser.Physics.Arcade.Sprite> = new Map();
  private lastPetActionTimes: number[] = [0, 0, 0];

  // === UI Components ===
  private playerHpText!: Phaser.GameObjects.Text;
  private damageNumbers!: DamageNumberManager;
  private debugText!: Phaser.GameObjects.Text | null;

  // === Enemy HP Bars ===
  private enemyHealthBars: Map<Phaser.Physics.Arcade.Sprite, EnemyHealthBar> = new Map();

  // === ESC pause ===
  private escKey!: Phaser.Input.Keyboard.Key;
  private eKey!: Phaser.Input.Keyboard.Key;
  private bKey!: Phaser.Input.Keyboard.Key;
  private weaponChosen: boolean = false;
  private isPaused: boolean = false;
  private pauseOverlay: Phaser.GameObjects.Rectangle | null = null;
  private pauseText: Phaser.GameObjects.Text | null = null;

  // === Equip Popup ===
  private equipPopup!: Phaser.GameObjects.Container;
  private equipPopupText!: Phaser.GameObjects.Text;

  // === Level-Up queue ===
  private isLevelingUp: boolean = false;
  private pendingLevelUps: number = 0;

  constructor() {
    super({ key: 'RunScene' });
  }

  create(): void {
    // === Fresh run state ===
    this.runState = new RunState();
    this.rng = new SeededRandom(this.runState.data.seed);
    this.difficulty = new DifficultySystem(1);
    this.isPlayerDead = false;
    this.isPaused = false;
    this.isLevelingUp = false;
    this.pendingLevelUps = 0;
    this.isTransitioningCarriage = false;
    this.exitCollider = null;
    this.petCompanions = new Map();
    this.lastPetActionTimes = [0, 0, 0];
    this.lastActiveSkillTime = 0;
    this.pauseOverlay = null;
    this.pauseText = null;

    // Phaser does NOT call a method named shutdown() automatically — hook it up.
    this.events.once(Phaser.Scenes.Events.SHUTDOWN, this.shutdown, this);

    if (DEBUG_MODE) {
      console.log(`[IDR] New run started. Seed: ${this.runState.data.seed}`);
    }

    // === Input ===
    if (this.input.keyboard) {
      this.cursors = this.input.keyboard.createCursorKeys();
      this.wasd = {
        W: this.input.keyboard.addKey(Phaser.Input.Keyboard.KeyCodes.W),
        A: this.input.keyboard.addKey(Phaser.Input.Keyboard.KeyCodes.A),
        S: this.input.keyboard.addKey(Phaser.Input.Keyboard.KeyCodes.S),
        D: this.input.keyboard.addKey(Phaser.Input.Keyboard.KeyCodes.D),
      };
      this.escKey = this.input.keyboard.addKey(Phaser.Input.Keyboard.KeyCodes.ESC);
      this.eKey = this.input.keyboard.addKey(Phaser.Input.Keyboard.KeyCodes.E);
      this.bKey = this.input.keyboard.addKey(Phaser.Input.Keyboard.KeyCodes.B);
      this.spaceKey = this.input.keyboard.addKey(Phaser.Input.Keyboard.KeyCodes.SPACE);
      this.qKey = this.input.keyboard.addKey(Phaser.Input.Keyboard.KeyCodes.Q);
      this.key1 = this.input.keyboard.addKey(Phaser.Input.Keyboard.KeyCodes.ONE);
      this.key2 = this.input.keyboard.addKey(Phaser.Input.Keyboard.KeyCodes.TWO);
      this.key3 = this.input.keyboard.addKey(Phaser.Input.Keyboard.KeyCodes.THREE);
      this.key4 = this.input.keyboard.addKey(Phaser.Input.Keyboard.KeyCodes.FOUR);
    }

    this.input.mouse?.disableContextMenu();

    // Left-click manual attack & Right-click weapon active skill
    this.input.on('pointerdown', (pointer: Phaser.Input.Pointer) => {
      if (this.isPaused || this.isPlayerDead || !this.weaponChosen || this.isLevelingUp) return;
      const worldPoint = this.cameras.main.getWorldPoint(pointer.x, pointer.y);
      if (pointer.leftButtonDown()) {
        this.performManualAttack(worldPoint.x, worldPoint.y, this.time.now);
      } else if (pointer.rightButtonDown()) {
        this.handleWeaponActiveSkill(worldPoint.x, worldPoint.y, this.time.now);
      }
    });

    // === Physics groups ===
    this.enemies = this.physics.add.group();
    this.projectiles = this.physics.add.group();
    this.pickups = this.physics.add.group();
    this.walls = this.physics.add.staticGroup();
    this.destructibleObstacles = this.physics.add.staticGroup();
    this.indestructibleObstacles = this.physics.add.staticGroup();

    // === Build first room ===
    this.buildRoom();

    // === Create player ===
    const entry = this.currentRoom.entryPoint;
    this.player = this.physics.add.sprite(
      entry.x * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2,
      entry.y * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2,
      'player'
    );
    if (this.player.body) {
      this.player.body.setSize(14, 14);
      this.player.body.setOffset(5, 5);
    }
    this.player.setCollideWorldBounds(true);
    this.player.setDepth(10);

    // === Camera ===
    this.cameras.main.startFollow(this.player, true, 0.1, 0.1);
    this.cameras.main.setZoom(2);

    // Player floating HP text
    this.playerHpText = this.add.text(this.player.x, this.player.y + 12, '100', {
      fontFamily: 'monospace',
      fontSize: '8px',
      color: '#ff4444',
      stroke: '#000000',
      strokeThickness: 2
    }).setOrigin(0.5).setDepth(20);

    // === Collisions ===
    this.physics.add.collider(this.player, this.walls);
    this.physics.add.collider(this.enemies, this.walls);

    // Obstacle collisions
    this.physics.add.collider(this.player, this.destructibleObstacles);
    this.physics.add.collider(this.player, this.indestructibleObstacles);
    this.physics.add.collider(this.enemies, this.destructibleObstacles);
    this.physics.add.collider(this.enemies, this.indestructibleObstacles);

    this.physics.add.overlap(
      this.projectiles,
      this.destructibleObstacles,
      this.onProjectileHitDestructible as any,
      undefined,
      this
    );
    this.physics.add.overlap(
      this.projectiles,
      this.indestructibleObstacles,
      this.onProjectileHitIndestructible as any,
      undefined,
      this
    );
    this.physics.add.collider(
      this.projectiles,
      this.walls,
      this.onProjectileHitWall as any,
      undefined,
      this
    );

    this.physics.add.overlap(
      this.projectiles,
      this.enemies,
      this.onProjectileHitEnemy as Phaser.Types.Physics.Arcade.ArcadePhysicsCallback,
      undefined,
      this
    );
    this.physics.add.overlap(
      this.player,
      this.enemies,
      this.onPlayerHitEnemy as Phaser.Types.Physics.Arcade.ArcadePhysicsCallback,
      undefined,
      this
    );
    this.physics.add.overlap(
      this.player,
      this.pickups,
      this.onPlayerPickup as Phaser.Types.Physics.Arcade.ArcadePhysicsCallback,
      undefined,
      this
    );

    // === UI Components ===
    this.scene.launch('UIScene');
    this.createHUD();

    // === Damage number pool ===
    this.damageNumbers = new DamageNumberManager(this);

    // === Listen for upgrade selection ===
    this.events.on('upgrade-selected', this.onUpgradeSelected, this);
    this.events.on('weapon-selected', this.onWeaponSelected, this);

    // === Equipment Pickup Popup ===
    this.equipPopup = this.add.container(0, 0).setDepth(60).setVisible(false);
    const popupBg = this.add.rectangle(0, 0, 150, 38, 0x111122, 0.85);
    popupBg.setStrokeStyle(1, 0x44aa88);
    this.equipPopupText = this.add.text(0, 0, '[Item] - Press E', {
      fontFamily: 'monospace',
      fontSize: '7px',
      color: '#ffffff',
      align: 'center',
    }).setOrigin(0.5);
    this.equipPopup.add([popupBg, this.equipPopupText]);

    // === Spawn enemies ===
    this.spawnEnemies();

    // === Starter weapon choice (sword / bow / staff) — game is paused until chosen ===
    this.weaponChosen = false;
    this.scene.launch('WeaponSelectScene');
    this.scene.pause();
  }

  /** Public accessor so overlay scenes (inventory) can read/modify the run. */
  public getRunState(): RunState {
    return this.runState;
  }

  public onWeaponSelected(weapon: WeaponItem): void {
    this.runState.setWeapon(weapon);
    this.weaponChosen = true;
  }

  /** Open the backpack / character sheet overlay (B key). */
  private openInventory(): void {
    this.equipPopup.setVisible(false);
    this.player.setVelocity(0, 0);
    this.scene.launch('InventoryScene');
    this.scene.pause();
  }

  update(time: number, delta: number): void {
    if (this.isPlayerDead || this.isLevelingUp) return;

    try {
      // === Pause toggle ===
      if (Phaser.Input.Keyboard.JustDown(this.escKey)) {
        this.togglePause();
      }
      if (this.isPaused) return;

      // === Backpack toggle (B) ===
      if (this.weaponChosen && Phaser.Input.Keyboard.JustDown(this.bKey)) {
        this.openInventory();
        return;
      }

      // === Player movement ===
      this.handlePlayerMovement();

      // === Auto-attack ===
      if (!this.isMoving) {
        this.handleAutoAttack(time);
      }

      // === Update enemies AI ===
      this.updateEnemies(delta);

      // === Update projectiles ===
      this.updateProjectiles(time);

      // === Update enemy HP bars ===
      this.updateEnemyHealthBars();

      // === Update damage numbers ===
      this.damageNumbers.update(delta);

      // === Passive health regen & pickup magnet ===
      if (time - this.lastRegenTime > 3000) {
        this.lastRegenTime = time;
        const regenStacks = this.runState.data.activeUpgrades.find(u => u.upgradeId === 'health_regen')?.stacks || 0;
        if (regenStacks > 0 && this.runState.data.playerStats.currentHp < this.runState.data.playerStats.maxHp) {
          this.runState.heal(regenStacks * 2);
        }
      }

      // Magnet pull for pickups
      const magnetStacks = this.runState.data.activeUpgrades.find(u => u.upgradeId === 'gold_magnet_up')?.stacks || 0;
      const magnetRange = 40 + magnetStacks * 35;
      this.pickups.getChildren().forEach(p => {
        const pickup = p as Phaser.Physics.Arcade.Sprite;
        if (!pickup.active) return;
        const type = pickup.getData('pickupType');
        if (type === 'xp' || type === 'health') {
          const dist = Phaser.Math.Distance.Between(this.player.x, this.player.y, pickup.x, pickup.y);
          if (dist <= magnetRange) {
            const a = Phaser.Math.Angle.Between(pickup.x, pickup.y, this.player.x, this.player.y);
            pickup.setVelocity(Math.cos(a) * 180, Math.sin(a) * 180);
          }
        }
      });

      // === Gear Active Skills (Keys 1, 2, 3, 4) ===
      if (this.weaponChosen) {
        if (this.key1 && Phaser.Input.Keyboard.JustDown(this.key1)) {
          this.handleGearActiveSkill(EquipmentSlot.HEAD, 1, time);
        } else if (this.key2 && Phaser.Input.Keyboard.JustDown(this.key2)) {
          this.handleGearActiveSkill(EquipmentSlot.CHEST, 2, time);
        } else if (this.key3 && Phaser.Input.Keyboard.JustDown(this.key3)) {
          this.handleGearActiveSkill(EquipmentSlot.BOOTS, 3, time);
        } else if (this.key4 && Phaser.Input.Keyboard.JustDown(this.key4)) {
          this.handleGearActiveSkill(EquipmentSlot.ACCESSORY, 4, time);
        }
      }

      // === Active Skills (Q / Space compatibility) ===
      this.handleActiveSkill(time);

      // === Pet Companion ===
      this.updatePetCompanion(time);

      // === Check room clear and wave progression ===
      if (!this.roomCleared && this.enemiesAlive <= 0) {
        if (this.currentWave < this.totalWaves && !this.isWaveSpawning) {
          this.isWaveSpawning = true;
          this.currentWave++;
          this.showWaveBanner(`ĐỢT ${this.currentWave}/${this.totalWaves} - ĐANG TỚI!`, '#ffaa44');
          this.time.delayedCall(700, () => {
            this.isWaveSpawning = false;
            if (!this.roomCleared && !this.isPlayerDead) {
              this.spawnWave(this.currentWave);
            }
          });
        } else if (this.currentWave >= this.totalWaves && !this.isWaveSpawning) {
          this.onRoomCleared();
        }
      }

      // === Check equipment pickups ===
      this.handleEquipmentPickups();

      // === Update HUD ===
      this.updateHUD();
    } catch (err) {
      console.error('RunScene update error:', err);
    }
  }

    // ============================================================
    //  ROOM BUILDING
    // ============================================================

    private buildRoom(): void {
      // Clear existing room elements
      this.walls.clear(true, true);
      this.destructibleObstacles.clear(true, true);
      this.indestructibleObstacles.clear(true, true);
      this.doorSprites.forEach(d => d.destroy());
      this.doorSprites = [];

      // Select room template
      this.currentRoom = this.selectRoomTemplate();
      const { width, height } = this.currentRoom;

      // Set world bounds
      const mapWidth = width * ROOM_TILE_SIZE;
      const mapHeight = height * ROOM_TILE_SIZE;
      this.physics.world.setBounds(0, 0, mapWidth, mapHeight);
      
      // Center map in viewport
      const viewportWidth = GAME_WIDTH / this.cameras.main.zoom;
      if (mapWidth < viewportWidth) {
        const paddingX = (viewportWidth - mapWidth) / 2;
        this.cameras.main.setBounds(-paddingX, 0, viewportWidth, mapHeight);
      } else {
        this.cameras.main.setBounds(0, 0, mapWidth, mapHeight);
      }

      // Draw floor tiles
      for (let x = 0; x < width; x++) {
        for (let y = 0; y < height; y++) {
          const isWall = x === 0 || x === width - 1 || y === 0 || y === height - 1;
          const isExit = (x === this.currentRoom.exitPoint.x && y === this.currentRoom.exitPoint.y);
          const isEntry = (x === this.currentRoom.entryPoint.x && y === this.currentRoom.entryPoint.y + 1);

          if (isExit || isEntry) {
            // Draw floor under doors
            this.add.image(
              x * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2,
              y * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2,
              'tile_floor'
            ).setDepth(0);
          } else if (isWall) {
            const wall = this.walls.create(
              x * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2,
              y * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2,
              'tile_wall'
            ) as Phaser.Physics.Arcade.Sprite;
            wall.setImmovable(true);
            wall.refreshBody();
          } else {
            this.add.image(
              x * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2,
              y * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2,
              'tile_floor'
            ).setDepth(0);
          }
        }
      }

      // Draw decorations
      this.currentRoom.decorationSlots.forEach(dec => {
        this.add.image(
          dec.x * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2,
          dec.y * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2,
          'tile_wall'
        ).setDepth(1).setAlpha(0.5).setScale(0.8);
      });

      // Spawn Obstacles (Destructible & Indestructible)
      if (this.currentRoom.type === RoomType.BOSS) {
        this.currentBossType = this.rng.pick(BOSS_TYPES);
        this.spawnBossThemedObstacles(this.currentBossType);
      } else {
        this.currentBossType = null;
        this.spawnGenericRoomObstacles();
      }

      // Exit door (locked initially)
      const exit = this.currentRoom.exitPoint;
      const doorX = exit.x * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2;
      const doorY = exit.y * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2;

      // Block exit with wall
      const doorWall = this.walls.create(doorX, doorY, 'door_locked') as Phaser.Physics.Arcade.Sprite;
      doorWall.setImmovable(true);
      doorWall.refreshBody();
      this.doorSprites.push(doorWall);

      // Entry door (visual only, open)
      const entry = this.currentRoom.entryPoint;
      this.add.image(
        entry.x * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2,
        (entry.y + 1) * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2,
        'door_open'
      ).setDepth(0);
      
      // Add solid walls next to entry to prevent escaping bounds
      this.createInvisibleWall(entry.x * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2, (entry.y + 2) * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2);

      // Exit zone (activates when room is cleared)
      if (this.exitZone) {
        this.exitZone.destroy();
      }
      this.exitZone = this.add.zone(doorX, doorY + 6, ROOM_TILE_SIZE * 2.5, ROOM_TILE_SIZE * 2);
      this.physics.world.enable(this.exitZone);
      (this.exitZone.body as Phaser.Physics.Arcade.Body).setAllowGravity(false);

      this.roomCleared = false;
    }
    
    private createInvisibleWall(x: number, y: number) {
      const wall = this.walls.create(x, y, 'tile_wall') as Phaser.Physics.Arcade.Sprite;
      wall.setImmovable(true);
      wall.setVisible(false);
      wall.refreshBody();
    }

  // ============================================================
  //  OBSTACLE GENERATION
  // ============================================================

  private spawnBossThemedObstacles(bossType: EnemyType): void {
    const { width, height } = this.currentRoom;
    const midX = Math.floor(width / 2);

    let pillarKey = 'obstacle_pillar';
    let propKey = 'obstacle_crate';
    let propHp = 45;

    switch (bossType) {
      case EnemyType.GOLEM:
        pillarKey = 'boss_obs_golem_pillar';
        propKey = 'boss_obs_golem_rock';
        propHp = 70;
        break;
      case EnemyType.SLIME_KING:
        pillarKey = 'boss_obs_slime_pillar';
        propKey = 'boss_obs_slime_blob';
        propHp = 45;
        break;
      case EnemyType.NECROMANCER:
        pillarKey = 'boss_obs_necro_tomb';
        propKey = 'boss_obs_necro_bones';
        propHp = 40;
        break;
      case EnemyType.VAMPIRE_LORD:
        pillarKey = 'boss_obs_vamp_pillar';
        propKey = 'boss_obs_vamp_coffin';
        propHp = 50;
        break;
      case EnemyType.SPIDER_QUEEN:
        pillarKey = 'boss_obs_spider_pillar';
        propKey = 'boss_obs_spider_egg';
        propHp = 35;
        break;
      case EnemyType.PHANTOM_KNIGHT:
        pillarKey = 'boss_obs_phantom_statue';
        propKey = 'boss_obs_phantom_armor';
        propHp = 50;
        break;
      case EnemyType.DRAGON_WHELP:
        pillarKey = 'boss_obs_dragon_basalt';
        propKey = 'boss_obs_dragon_obsidian';
        propHp = 60;
        break;
      case EnemyType.CORRUPT_TREANT:
        pillarKey = 'boss_obs_treant_trunk';
        propKey = 'boss_obs_treant_mushroom';
        propHp = 40;
        break;
      case EnemyType.MIMIC_KING:
        pillarKey = 'boss_obs_mimic_pillar';
        propKey = 'boss_obs_mimic_chest';
        propHp = 65;
        break;
      case EnemyType.CRYSTAL_BEHEMOTH:
        pillarKey = 'boss_obs_crystal_giant';
        propKey = 'boss_obs_crystal_shard';
        propHp = 55;
        break;
      case EnemyType.SHADOW_ASSASSIN:
        pillarKey = 'boss_obs_shadow_obelisk';
        propKey = 'boss_obs_shadow_lantern';
        propHp = 45;
        break;
      case EnemyType.VOID_CULTIST:
        pillarKey = 'boss_obs_void_spire';
        propKey = 'boss_obs_void_rift';
        propHp = 50;
        break;
      case EnemyType.GOBLIN_KING:
        pillarKey = 'boss_obs_goblin_barricade';
        propKey = 'boss_obs_goblin_crate';
        propHp = 45;
        break;
    }

    // 4 Grand Indestructible Pillars framing the arena
    const pillarPositions = [
      { x: 3, y: 12 },
      { x: width - 4, y: 12 },
      { x: 3, y: height - 14 },
      { x: width - 4, y: height - 14 },
    ];

    pillarPositions.forEach(pos => {
      const px = pos.x * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2;
      const py = pos.y * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2;
      const pillar = this.indestructibleObstacles.create(px, py, pillarKey) as Phaser.Physics.Arcade.Sprite;
      pillar.setDepth(4);
      pillar.setImmovable(true);
      pillar.refreshBody();
    });

    // Destructible thematic props around the arena
    const propPositions = [
      { x: 4, y: 19 },
      { x: width - 5, y: 19 },
      { x: midX - 3, y: 9 },
      { x: midX + 3, y: 9 },
      { x: 4, y: height - 21 },
      { x: width - 5, y: height - 21 },
      { x: midX - 2, y: height - 8 },
      { x: midX + 2, y: height - 8 },
    ];

    propPositions.forEach(pos => {
      const x = pos.x * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2;
      const y = pos.y * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2;
      this.createDestructibleObstacle(x, y, propKey, propHp, bossType);
    });
  }

  private spawnGenericRoomObstacles(): void {
    const { width, height } = this.currentRoom;
    const midX = Math.floor(width / 2);

    // 2 indestructible pillars placed in aisle as tactical cover
    const pillarY = [Math.floor(height * 0.35), Math.floor(height * 0.65)];
    pillarY.forEach(y => {
      const offset = this.rng.chance(0.5) ? -2 : 2;
      const px = (midX + offset) * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2;
      const py = y * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2;
      const pillar = this.indestructibleObstacles.create(px, py, 'obstacle_pillar') as Phaser.Physics.Arcade.Sprite;
      pillar.setDepth(4);
      pillar.setImmovable(true);
      pillar.refreshBody();
    });

    // 5-8 destructible crates & barrels
    const count = this.rng.nextInt(5, 8);
    for (let i = 0; i < count; i++) {
      const rx = this.rng.nextInt(2, width - 3);
      const ry = this.rng.nextInt(6, height - 8);
      // Avoid entrance and exit corridors
      if (Math.abs(rx - midX) <= 1 && (ry <= 5 || ry >= height - 6)) continue;

      const key = this.rng.chance(0.6) ? 'obstacle_crate' : 'obstacle_barrel';
      this.createDestructibleObstacle(
        rx * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2,
        ry * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2,
        key,
        35
      );
    }
  }

  private createDestructibleObstacle(
    x: number,
    y: number,
    key: string,
    hp: number,
    bossTypeContext?: EnemyType
  ): Phaser.Physics.Arcade.Sprite {
    const obs = this.destructibleObstacles.create(x, y, key) as Phaser.Physics.Arcade.Sprite;
    obs.setDepth(4);
    obs.setImmovable(true);
    obs.setData('hp', hp);
    obs.setData('maxHp', hp);
    obs.setData('bossTypeContext', bossTypeContext);
    obs.refreshBody();
    return obs;
  }

  private onProjectileHitDestructible(
    projObj: Phaser.Types.Physics.Arcade.GameObjectWithBody,
    obsObj: Phaser.Types.Physics.Arcade.GameObjectWithBody
  ): void {
    const proj = projObj as Phaser.Physics.Arcade.Sprite;
    const obs = obsObj as Phaser.Physics.Arcade.Sprite;
    if (!proj.active || !obs.active) return;

    const damage = (proj.getData('damage') as number) || 10;
    const piercingLeft = (proj.getData('piercingLeft') as number) || 0;
    if (piercingLeft > 0) {
      proj.setData('piercingLeft', piercingLeft - 1);
    } else {
      proj.destroy();
    }

    let hp = (obs.getData('hp') as number) - damage;
    obs.setData('hp', hp);

    // Damage number
    this.damageNumbers.show(obs.x, obs.y - 8, damage, 'normal');

    // White flash
    obs.setTint(0xffffff);
    this.time.delayedCall(70, () => {
      if (obs.active) obs.clearTint();
    });

    if (hp <= 0) {
      this.destroyObstacle(obs);
    }
  }

  private onProjectileHitIndestructible(
    projObj: Phaser.Types.Physics.Arcade.GameObjectWithBody,
    _obsObj: Phaser.Types.Physics.Arcade.GameObjectWithBody
  ): void {
    const proj = projObj as Phaser.Physics.Arcade.Sprite;
    if (!proj.active) return;
    
    // Soul Knight: Bouncing Bullets (sk_bouncing_bullets)
    if (this.runState.hasUpgrade('sk_bouncing_bullets') && !proj.getData('hasBounced')) {
      proj.setData('hasBounced', true);
      const body = proj.body as Phaser.Physics.Arcade.Body;
      if (body) {
        body.velocity.x = -body.velocity.x + (Math.random() * 60 - 30);
        body.velocity.y = -body.velocity.y + (Math.random() * 60 - 30);
        proj.setRotation(Math.atan2(body.velocity.y, body.velocity.x));
      }
      const bounceSpark = this.add.circle(proj.x, proj.y, 7, 0xffee44, 0.9).setDepth(6);
      this.tweens.add({ targets: bounceSpark, scale: 2, alpha: 0, duration: 150, onComplete: () => bounceSpark.destroy() });
      return;
    }

    // Spark animation
    const spark = this.add.circle(proj.x, proj.y, 6, 0xffffaa, 0.8).setDepth(6);
    this.tweens.add({ targets: spark, scale: 2, alpha: 0, duration: 120, onComplete: () => spark.destroy() });
    
    proj.destroy();
  }

  private onProjectileHitWall(
    projObj: Phaser.Types.Physics.Arcade.GameObjectWithBody
  ): void {
    const proj = projObj as Phaser.Physics.Arcade.Sprite;
    if (!proj.active) return;

    // Soul Knight: Bouncing Bullets (sk_bouncing_bullets)
    if (this.runState.hasUpgrade('sk_bouncing_bullets') && !proj.getData('hasBounced')) {
      proj.setData('hasBounced', true);
      const body = proj.body as Phaser.Physics.Arcade.Body;
      if (body) {
        if (body.blocked.left || body.blocked.right) body.velocity.x = -body.velocity.x;
        if (body.blocked.up || body.blocked.down) body.velocity.y = -body.velocity.y;
        proj.setRotation(Math.atan2(body.velocity.y, body.velocity.x));
      }
      const bounceSpark = this.add.circle(proj.x, proj.y, 7, 0xffee44, 0.9).setDepth(6);
      this.tweens.add({ targets: bounceSpark, scale: 2, alpha: 0, duration: 150, onComplete: () => bounceSpark.destroy() });
      return;
    }

    const spark = this.add.circle(proj.x, proj.y, 4, 0xffffaa, 0.7).setDepth(6);
    this.tweens.add({ targets: spark, scale: 2, alpha: 0, duration: 100, onComplete: () => spark.destroy() });
    proj.destroy();
  }

  private destroyObstacle(obs: Phaser.Physics.Arcade.Sprite): void {
    if (!obs || !obs.active || obs.getData('isDestroyed')) return;
    obs.setData('isDestroyed', true);
    const { x, y } = obs;
    const bossCtx = obs.getData('bossTypeContext') as EnemyType;

    // Small camera micro-shake
    this.cameras.main.shake(80, 0.003);

    // Shatter visual ring
    const shatter = this.add.circle(x, y, 12, 0xffcc88, 0.7).setDepth(5);
    this.tweens.add({ targets: shatter, scale: 2.2, alpha: 0, duration: 200, onComplete: () => shatter.destroy() });

    // Special boss prop effects
    if (bossCtx === EnemyType.SPIDER_QUEEN && this.rng.chance(0.35)) {
      this.spawnEnemy(x, y, ENEMY_CONFIGS[EnemyType.SPIDER] || ENEMY_CONFIGS[EnemyType.MINI_SLIME]);
    } else if (bossCtx === EnemyType.MIMIC_KING && this.rng.chance(0.4)) {
      this.spawnPickup(x, y, 'xp', 15);
    } else {
      const roll = this.rng.nextFloat(0, 1);
      if (roll < 0.35) {
        this.spawnPickup(x, y, 'xp', 5);
      } else if (roll < 0.50) {
        this.spawnPickup(x, y, 'health', 15);
      } else if (roll < 0.55) {
        this.spawnRandomLoot(x, y);
      }
    }

    obs.destroy();
  }

  private showWaveBanner(text: string, color: string = '#66ccff'): void {
    const banner = this.add.text(
      this.player.x,
      this.player.y - 50,
      text,
      {
        fontFamily: 'monospace',
        fontSize: '11px',
        color: color,
        fontStyle: 'bold',
        stroke: '#000000',
        strokeThickness: 3,
      }
    ).setOrigin(0.5).setDepth(30);

    this.tweens.add({
      targets: banner,
      y: banner.y - 20,
      alpha: { from: 1, to: 0 },
      duration: 1600,
      ease: 'Quad.easeOut',
      onComplete: () => banner.destroy()
    });
  }

  private selectRoomTemplate(): RoomTemplate {
    const carriage = this.runState.data.currentCarriage;

    if (carriage % BOSS_INTERVAL === 0) {
      // Boss room
      const bossRooms = ROOM_TEMPLATES.filter(r => r.type === RoomType.BOSS);
      return this.rng.pick(bossRooms.length > 0 ? bossRooms : ROOM_TEMPLATES);
    }

    // Standard or elite
    const standardRooms = ROOM_TEMPLATES.filter(
      r => r.type === RoomType.STANDARD || r.type === RoomType.ELITE
    );
    return this.rng.pick(standardRooms.length > 0 ? standardRooms : ROOM_TEMPLATES);
  }

  // ============================================================
  //  ENEMY & WAVE SPAWNING
  // ============================================================

  private spawnEnemies(): void {
    const carriage = this.runState.data.currentCarriage;
    this.difficulty.updateForCarriage(carriage);

    const slots = this.currentRoom.enemySlots;
    this.totalEnemiesInRoom = 0;

    if (this.currentRoom.type === RoomType.BOSS) {
      this.totalWaves = 1;
      this.currentWave = 1;

      // Use the chosen boss
      const bossType = this.currentBossType || this.rng.pick(BOSS_TYPES);
      const config = ENEMY_CONFIGS[bossType as EnemyType];
      
      const slot = slots[Math.floor(slots.length / 2)] || { x: this.currentRoom.width / 2, y: this.currentRoom.height / 2 };
      
      const enemy = this.enemies.create(
        slot.x * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2,
        slot.y * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2,
        config.spriteKey
      ) as Phaser.Physics.Arcade.Sprite;
      
      enemy.setDepth(5);
      enemy.setData('config', config);
      
      // Scale boss stats based on carriage cleared and player level
      const playerLevel = this.runState.data.level;
      const carriagesCleared = this.runState.data.carriagesCleared;
      
      // "điều chỉnh sát thương từ boss giảm đi cân bằng với người chơi, luôn lớn hơn 50% tổng chỉ số của người chơi"
      const hpMultiplier = 1 + carriagesCleared * 0.12 + playerLevel * 0.05;
      const dmgMultiplier = 1 + carriagesCleared * 0.05 + playerLevel * 0.03;
      const speedMultiplier = Math.min(1.5, 1 + carriagesCleared * 0.015 + playerLevel * 0.01);
      
      const playerStatDmg = Math.max(15, Math.floor(this.runState.data.weaponStats.damage * this.runState.data.playerStats.damage));
      const minBossDmg = Math.ceil(playerStatDmg * 0.65); // Always > 50% of player attack stat
      const maxBossDmg = Math.min(30, Math.ceil(this.runState.data.playerStats.maxHp * 0.28)); // Prevent unfair one-shot
      const finalDmg = Phaser.Math.Clamp(Math.round(config.contactDamage * dmgMultiplier * 0.6), minBossDmg, maxBossDmg);
      const finalHp = Math.round(config.hp * hpMultiplier);
      const finalSpeed = Math.round(config.speed * speedMultiplier);
      
      enemy.setData('hp', finalHp);
      enemy.setData('maxHp', finalHp);
      enemy.setData('contactDamage', finalDmg);
      enemy.setData('dmgMultiplier', dmgMultiplier);
      enemy.setData('speed', finalSpeed);
      enemy.setData('xpValue', Math.round(config.xpValue * (1 + carriagesCleared * 0.15)));
      this.enemiesAlive++;

      // Attach floating HP bar
      const hpBar = new EnemyHealthBar(this, enemy, 22, -24);
      this.enemyHealthBars.set(enemy, hpBar);

      this.totalEnemiesInRoom = this.enemiesAlive;
      this.showWaveBanner(`⚔ BOSS: ${config.name.toUpperCase()} ⚔`, '#ff4444');
      return;
    }

    // Standard or Elite Room: Wave Generation (Up to 6 waves)
    const maxW = Math.min(6, 2 + Math.floor(carriage / 2));
    const minW = Math.min(maxW, carriage <= 2 ? 2 : 3);
    this.totalWaves = this.rng.nextInt(minW, maxW);
    this.currentWave = 1;

    this.spawnWave(this.currentWave);
  }

  private spawnWave(waveNumber: number): void {
    const carriage = this.runState.data.currentCarriage;
    const slots = this.currentRoom.enemySlots;

    const normalEnemyTypes = [
      EnemyType.CRAWLER, EnemyType.DART_BEETLE, EnemyType.CHARGER, EnemyType.WISP, EnemyType.GUARD
    ];

    // For early carriages / early waves, start simpler, then ramp up
    const availableTypes = carriage <= 2 && waveNumber === 1
      ? [EnemyType.CRAWLER]
      : carriage <= 4 && waveNumber <= 2
        ? [EnemyType.CRAWLER, EnemyType.DART_BEETLE]
        : carriage <= 6
          ? [EnemyType.CRAWLER, EnemyType.DART_BEETLE, EnemyType.CHARGER]
          : normalEnemyTypes;

    // Cập nhật số lượng quái sẽ càng tăng lên sau mỗi đợt cũng như tăng tiến theo mỗi toa
    const baseCount = Math.min(
      24,
      4 + Math.floor(carriage * 0.9) + Math.floor(waveNumber * 1.5)
    );

    // Spawn enemies
    for (let i = 0; i < baseCount; i++) {
      let x: number;
      let y: number;
      if (i < slots.length) {
        x = slots[i].x * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2;
        y = slots[i].y * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2;
      } else {
        // Random open position
        x = this.rng.nextInt(3, this.currentRoom.width - 4) * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2;
        y = this.rng.nextInt(8, this.currentRoom.height - 10) * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2;
      }

      const type = this.rng.pick(availableTypes);
      const config = ENEMY_CONFIGS[type as EnemyType];
      this.spawnEnemy(x, y, config);
    }

    this.totalEnemiesInRoom = this.enemiesAlive;
    this.showWaveBanner(`ĐỢT QUÁI ${waveNumber}/${this.totalWaves}`, waveNumber === this.totalWaves ? '#ffaa44' : '#66ccff');
  }

  private spawnEnemy(x: number, y: number, config: EnemyConfig): Phaser.Physics.Arcade.Sprite {
    const carriage = this.runState.data.currentCarriage;
    const enemy = this.enemies.create(x, y, config.spriteKey) as Phaser.Physics.Arcade.Sprite;
    enemy.setDepth(5);
    enemy.setData('config', config);

    // Steeper scaling based on carriage
    const hp = Math.round(config.hp * (1 + carriage * 0.14 + (carriage > 5 ? (carriage - 5) * 0.06 : 0)));
    const dmg = Math.round(config.contactDamage * (1 + carriage * 0.12));
    const spd = Math.min(config.speed * 1.8, Math.round(config.speed * (1 + carriage * 0.02)));

    enemy.setData('hp', hp);
    enemy.setData('maxHp', hp);
    enemy.setData('contactDamage', dmg);
    enemy.setData('speed', spd);
    enemy.setData('xpValue', config.xpValue);
    this.enemiesAlive++;

    // Spawn poof animation
    enemy.setScale(0);
    this.tweens.add({ targets: enemy, scale: 1, duration: 200, ease: 'Back.easeOut' });

    // Attach floating HP bar
    const hpBar = new EnemyHealthBar(this, enemy, 22, -14);
    this.enemyHealthBars.set(enemy, hpBar);
    return enemy;
  }

  // ============================================================
  //  PLAYER MOVEMENT
  // ============================================================

  private handlePlayerMovement(): void {
    const speed = this.runState.data.playerStats.speed;
    let vx = 0;
    let vy = 0;

    const left = this.cursors.left?.isDown || this.wasd.A?.isDown;
    const right = this.cursors.right?.isDown || this.wasd.D?.isDown;
    const up = this.cursors.up?.isDown || this.wasd.W?.isDown;
    const down = this.cursors.down?.isDown || this.wasd.S?.isDown;

    if (left) vx -= 1;
    if (right) vx += 1;
    if (up) vy -= 1;
    if (down) vy += 1;

    // Normalize diagonal movement
    if (vx !== 0 && vy !== 0) {
      const factor = Math.SQRT1_2;
      vx *= factor;
      vy *= factor;
    }

    this.player.setVelocity(vx * speed, vy * speed);
    this.isMoving = vx !== 0 || vy !== 0;
  }

  // ============================================================
  //  AUTO-ATTACK
  // ============================================================

  private handleAutoAttack(time: number): void {
    const weapon = this.runState.data.weaponStats;
    const stats = this.runState.data.playerStats;
    const effectiveCooldown = weapon.cooldown / stats.attackSpeed;

    if (time - this.lastAttackTime < effectiveCooldown) return;

    // Find nearest enemy in range
    const nearest = this.findNearestEnemy();
    if (!nearest) return;

    const dist = Phaser.Math.Distance.Between(
      this.player.x, this.player.y,
      nearest.x, nearest.y
    );

    // Melee weapons only swing when an enemy is actually within slash reach (saves durability)
    const triggerRange = weapon.kind === 'SWORD' ? weapon.range : weapon.range * 1.5;
    if (dist > triggerRange) return;

    this.lastAttackTime = time;
    this.performAttack(nearest);
  }

  private findNearestEnemy(): Phaser.Physics.Arcade.Sprite | null {
    let nearest: Phaser.Physics.Arcade.Sprite | null = null;
    let nearestDist = Infinity;

    this.enemies.getChildren().forEach(child => {
      const enemy = child as Phaser.Physics.Arcade.Sprite;
      if (!enemy.active) return;
      const dist = Phaser.Math.Distance.Between(
        this.player.x, this.player.y,
        enemy.x, enemy.y
      );
      if (dist < nearestDist) {
        nearestDist = dist;
        nearest = enemy;
      }
    });

    return nearest;
  }

  private isMeleeWeapon(kind: WeaponKind): boolean {
    return kind === 'SWORD' || kind === 'DAGGER' || kind === 'SPEAR' || kind === 'HAMMER' || kind === 'SCYTHE' || kind === 'WHIP';
  }

  private getWeaponTextureKey(kind: WeaponKind): string {
    switch (kind) {
      case 'BOW': return 'projectile_arrow';
      case 'CROSSBOW': return 'projectile_bolt';
      case 'STAFF': return 'projectile_orb';
      case 'TOME': return 'projectile_tome';
      default: return 'projectile_pulse';
    }
  }

  /** Attack with the currently wielded weapon (style depends on weapon kind) and spend durability. */
  private performAttack(target: Phaser.Physics.Arcade.Sprite): void {
    const weapon = this.runState.data.weaponStats;
    const aim = Phaser.Math.Angle.Between(this.player.x, this.player.y, target.x, target.y);

    if (this.isMeleeWeapon(weapon.kind)) {
      this.meleeSlash(aim);
    } else {
      this.fireProjectile(aim);
    }

    const broken = this.runState.useWeaponDurability();
    if (broken) {
      this.showFloatingText(this.player.x, this.player.y - 28, `${broken.name} broke!`, '#ff6644');
      this.cameras.main.shake(120, 0.004);
    }
  }

  /** Manual attack triggered via Left-Click (Chuột trái) */
  private performManualAttack(targetX: number, targetY: number, time: number): void {
    const weapon = this.runState.data.weaponStats;
    const stats = this.runState.data.playerStats;
    const effectiveCooldown = (weapon.cooldown / stats.attackSpeed) * 0.9;

    if (time - this.lastAttackTime < effectiveCooldown) return;
    this.lastAttackTime = time;

    const aim = Phaser.Math.Angle.Between(this.player.x, this.player.y, targetX, targetY);

    if (this.isMeleeWeapon(weapon.kind)) {
      this.meleeSlash(aim);
    } else {
      this.fireProjectile(aim);
    }

    // Legendary weapon passive skill triggered on Left-Click!
    if (this.runState.data.equippedWeapon?.passiveSkill) {
      this.triggerWeaponPassive(aim);
    }

    const broken = this.runState.useWeaponDurability();
    if (broken) {
      this.showFloatingText(this.player.x, this.player.y - 28, `${broken.name} broke!`, '#ff6644');
      this.cameras.main.shake(120, 0.004);
    }
  }

  private triggerWeaponPassive(aim: number): void {
    const w = this.runState.data.equippedWeapon;
    if (!w) return;

    this.showFloatingText(this.player.x, this.player.y - 30, `[${w.name}] PASSIVE!`, '#ffea44');

    if (w.kind === 'SCYTHE' || w.kind === 'TOME') {
      for (let i = 0; i < 4; i++) {
        const a = aim + (i * Math.PI / 2);
        const proj = this.projectiles.create(this.player.x, this.player.y, 'projectile_scythe') as Phaser.Physics.Arcade.Sprite;
        proj.setDepth(8);
        proj.setVelocity(Math.cos(a) * 260, Math.sin(a) * 260);
        proj.setData('damage', Math.max(10, Math.floor(w.stats.damage * 0.8)));
        proj.setData('isCrit', true);
        proj.setData('piercingLeft', 2);
        proj.setData('knockback', 30);
        proj.setData('splashRadius', 20);
        proj.setData('spawnTime', this.time.now);
        proj.setData('lifetime', 1200);
      }
    } else if (w.kind === 'HAMMER') {
      const ring = this.add.circle(this.player.x, this.player.y, 60, 0x8899bb, 0.35).setDepth(7);
      ring.setStrokeStyle(2, 0xffffff, 0.9);
      this.tweens.add({ targets: ring, scale: 1.5, alpha: 0, duration: 250, onComplete: () => ring.destroy() });

      const enemies = [...this.enemies.getChildren()] as Phaser.Physics.Arcade.Sprite[];
      for (const enemy of enemies) {
        if (!enemy.active) continue;
        if (Phaser.Math.Distance.Between(this.player.x, this.player.y, enemy.x, enemy.y) <= 75) {
          this.applyDamageToEnemy(enemy, Math.floor(w.stats.damage * 1.2), true, 0, 80);
          this.applyStatusEffectToEnemy(enemy, { type: 'STUN', duration: 1200, chance: 1, power: 0 });
        }
      }
    } else if (w.kind === 'CROSSBOW' || w.kind === 'BOW') {
      for (const offset of [-0.22, 0.22]) {
        const a = aim + offset;
        const proj = this.projectiles.create(this.player.x, this.player.y, 'projectile_bolt') as Phaser.Physics.Arcade.Sprite;
        proj.setDepth(8);
        proj.setRotation(a);
        proj.setVelocity(Math.cos(a) * 380, Math.sin(a) * 380);
        proj.setData('damage', Math.max(10, Math.floor(w.stats.damage * 0.9)));
        proj.setData('isCrit', true);
        proj.setData('piercingLeft', 3);
        proj.setData('knockback', 40);
        proj.setData('splashRadius', 0);
        proj.setData('spawnTime', this.time.now);
        proj.setData('lifetime', 1200);
      }
    } else {
      this.runState.heal(6);
      this.showFloatingText(this.player.x, this.player.y - 18, '+6 HP Drain', '#44ff88');
    }
  }

  private applyStatusEffectToEnemy(
    enemy: Phaser.Physics.Arcade.Sprite,
    effect: WeaponStatusEffect
  ): void {
    if (!enemy.active) return;
    const time = this.time.now;
    const until = time + effect.duration;
    let power = effect.power;

    if (effect.type === 'BURN' && this.runState.hasUpgrade('sk_fire_shield')) {
      power = Math.round(power * 1.5);
    }
    if (effect.type === 'POISON' && this.runState.hasUpgrade('sk_poison_shield')) {
      power = Math.round(power * 1.5);
    }

    switch (effect.type) {
      case 'BURN':
        enemy.setData('status_burn', { until, power, nextTick: time + 400 });
        enemy.setTint(0xff6622);
        this.showFloatingText(enemy.x, enemy.y - 16, 'BURN', '#ff6622');
        break;
      case 'FREEZE':
        enemy.setData('status_freeze', { until });
        enemy.setTint(0x66ccff);
        this.showFloatingText(enemy.x, enemy.y - 16, 'FREEZE', '#66ccff');
        break;
      case 'POISON':
        enemy.setData('status_poison', { until, power: effect.power, nextTick: time + 400 });
        enemy.setTint(0x44dd44);
        this.showFloatingText(enemy.x, enemy.y - 16, 'POISON', '#44dd44');
        break;
      case 'BLEED':
        enemy.setData('status_bleed', { until });
        this.showFloatingText(enemy.x, enemy.y - 16, 'BLEED', '#cc2244');
        this.applyDamageToEnemy(enemy, Math.floor(effect.power * 1.5), false, 0, 0);
        break;
      case 'STUN':
        enemy.setData('status_stun', { until });
        enemy.setVelocity(0, 0);
        this.showFloatingText(enemy.x, enemy.y - 16, 'STUNNED', '#ffff44');
        break;
      case 'LIFESTEAL':
        this.runState.heal(Math.max(1, Math.floor(effect.power)));
        break;
    }
  }

  /** Roll damage for one hit using weapon + player stats. */
  private rollDamage(): { damage: number; isCrit: boolean } {
    const weapon = this.runState.data.weaponStats;
    const stats = this.runState.data.playerStats;
    const baseDamage = weapon.damage * stats.damage;
    const isCrit = Math.random() < stats.critChance + weapon.critChance;
    const damage = isCrit
      ? Math.floor(baseDamage * stats.critMultiplier)
      : Math.floor(baseDamage);
    return { damage, isCrit };
  }

  /** Melee strike: hit every enemy inside an arc in front of the player. */
  private meleeSlash(aim: number): void {
    const weapon = this.runState.data.weaponStats;
    const stats = this.runState.data.playerStats;
    const halfArc = Phaser.Math.DegToRad((weapon.arcDegrees ?? 110) / 2);
    const reach = weapon.range;

    const g = this.add.graphics().setDepth(9);
    let slashColor = 0xffffff;
    if (weapon.kind === 'DAGGER') slashColor = 0xaaccff;
    else if (weapon.kind === 'SPEAR') slashColor = 0xffddaa;
    else if (weapon.kind === 'HAMMER') slashColor = 0x88bbff;
    else if (weapon.kind === 'SCYTHE') slashColor = 0xcc44ff;
    else if (weapon.kind === 'WHIP') slashColor = 0xff6644;

    g.lineStyle(weapon.kind === 'HAMMER' ? 5 : 3, slashColor, 0.9);
    g.beginPath();
    g.arc(this.player.x, this.player.y, reach, aim - halfArc, aim + halfArc, false);
    g.strokePath();
    this.tweens.add({ targets: g, alpha: 0, duration: 150, onComplete: () => g.destroy() });

    const enemies = [...this.enemies.getChildren()] as Phaser.Physics.Arcade.Sprite[];
    for (const enemy of enemies) {
      if (!enemy.active) continue;
      const dist = Phaser.Math.Distance.Between(this.player.x, this.player.y, enemy.x, enemy.y);
      if (dist > reach + 10) continue;
      const a = Phaser.Math.Angle.Between(this.player.x, this.player.y, enemy.x, enemy.y);
      if (Math.abs(Phaser.Math.Angle.Wrap(a - aim)) > halfArc) continue;

      const { damage, isCrit } = this.rollDamage();
      this.applyDamageToEnemy(enemy, damage, isCrit, a, weapon.knockback * stats.knockback);
    }
  }

  /** Ranged: spawn projectile(s) toward aim direction. */
  private fireProjectile(aim: number): void {
    const weapon = this.runState.data.weaponStats;
    const stats = this.runState.data.playerStats;

    const count = stats.projectileCount * weapon.projectileCount;
    const spread = weapon.projectileSpread;
    const textureKey = this.getWeaponTextureKey(weapon.kind);

    for (let i = 0; i < count; i++) {
      let a = aim;
      if (count > 1) {
        const offset = (i - (count - 1) / 2) * Phaser.Math.DegToRad(spread || 15);
        a += offset;
      }

      const proj = this.projectiles.create(
        this.player.x,
        this.player.y,
        textureKey
      ) as Phaser.Physics.Arcade.Sprite;
      proj.setDepth(8);
      if (weapon.kind === 'BOW' || weapon.kind === 'CROSSBOW') proj.setRotation(a);

      const speed = weapon.projectileSpeed * stats.projectileSpeed;
      proj.setVelocity(
        Math.cos(a) * speed,
        Math.sin(a) * speed
      );

      const { damage, isCrit } = this.rollDamage();

      proj.setData('damage', damage);
      proj.setData('isCrit', isCrit);
      proj.setData('piercingLeft', stats.piercingCount + weapon.piercingCount);
      proj.setData('knockback', weapon.knockback * stats.knockback);
      proj.setData('splashRadius', weapon.splashRadius ?? 0);
      proj.setData('spawnTime', this.time.now);
      proj.setData('lifetime', weapon.projectileLifetime);
    }
  }

  /** Small floating text in world space (used for notifications such as "Weapon broke!"). */
  private showFloatingText(x: number, y: number, message: string, color: string): void {
    const t = this.add.text(x, y, message, {
      fontFamily: 'monospace',
      fontSize: '9px',
      color,
      stroke: '#000000',
      strokeThickness: 2,
    }).setOrigin(0.5).setDepth(30);
    this.tweens.add({
      targets: t,
      y: y - 18,
      alpha: 0,
      duration: 1400,
      onComplete: () => t.destroy(),
    });
  }

  // ============================================================
  //  COLLISION HANDLERS
  // ============================================================

  private onProjectileHitEnemy(
    projObj: Phaser.Types.Physics.Arcade.GameObjectWithBody,
    enemyObj: Phaser.Types.Physics.Arcade.GameObjectWithBody
  ): void {
    const proj = projObj as Phaser.Physics.Arcade.Sprite;
    const enemy = enemyObj as Phaser.Physics.Arcade.Sprite;

    if (!proj.active || !enemy.active) return;

    const damage = proj.getData('damage') as number;
    const isCrit = proj.getData('isCrit') as boolean;
    const knockback = proj.getData('knockback') as number;
    const splashRadius = (proj.getData('splashRadius') as number) || 0;
    const piercingLeft = proj.getData('piercingLeft') as number;
    const hitAngle = Phaser.Math.Angle.Between(proj.x, proj.y, enemy.x, enemy.y);

    // Staff orb: splash damage to other enemies near the impact point
    if (splashRadius > 0) {
      this.showSplash(enemy.x, enemy.y, splashRadius);
      const others = [...this.enemies.getChildren()] as Phaser.Physics.Arcade.Sprite[];
      for (const other of others) {
        if (!other.active || other === enemy) continue;
        if (Phaser.Math.Distance.Between(enemy.x, enemy.y, other.x, other.y) <= splashRadius) {
          this.applyDamageToEnemy(other, Math.max(1, Math.floor(damage * 0.5)), false, hitAngle, knockback * 0.5);
        }
      }
    }

    // Pierce or destroy projectile
    if (piercingLeft > 0) {
      proj.setData('piercingLeft', piercingLeft - 1);
    } else {
      proj.destroy();
    }

    this.applyDamageToEnemy(enemy, damage, isCrit, hitAngle, knockback);
  }

  /** Visual ring for staff splash damage */
  private showSplash(x: number, y: number, radius: number): void {
    const ring = this.add.circle(x, y, radius, 0xcc88ff, 0.25).setDepth(7);
    ring.setStrokeStyle(1, 0xeeccff, 0.8);
    this.tweens.add({ targets: ring, alpha: 0, duration: 200, onComplete: () => ring.destroy() });
  }

  /** Apply damage, knockback, feedback, life steal and death handling to one enemy. */
  private applyDamageToEnemy(
    enemy: Phaser.Physics.Arcade.Sprite,
    damage: number,
    isCrit: boolean,
    knockbackAngle: number,
    knockbackForce: number
  ): void {
    if (!enemy.active) return;

    const enemyConfig = enemy.getData('config') as EnemyConfig | undefined;
    if (enemy.getData('isShieldGuarding')) {
      damage = Math.max(1, Math.floor(damage * 0.35));
      this.showFloatingText(enemy.x, enemy.y - 14, 'BLOCKED!', '#44aaff');
    }
    const vuln = enemy.getData('vulnerable');
    if (vuln && vuln.until > this.time.now) {
      damage = Math.floor(damage * 1.35);
    }
    if (enemyConfig?.role === 'TANK') {
      knockbackForce *= 0.3;
    }

    // Crit damage multiplier
    if (isCrit) {
      const critDmgUp = this.runState.data.activeUpgrades.find(u => u.upgradeId === 'crit_damage_up')?.stacks || 0;
      if (critDmgUp > 0) damage = Math.round(damage * (1 + critDmgUp * 0.35));
    }
    // Executioner (below 30% HP)
    if (this.runState.hasUpgrade('execution_up')) {
      const curHp = enemy.getData('hp') as number;
      const mHp = (enemy.getData('maxHp') as number) || 1;
      if (curHp / mHp < 0.30) {
        damage = Math.round(damage * 1.5);
      }
    }
    // Giant Slayer (Bosses & Elites)
    if (this.runState.hasUpgrade('giant_slayer')) {
      if (enemyConfig && (BOSS_TYPES.includes(enemyConfig.type) || enemyConfig.hp > 150)) {
        damage = Math.round(damage * 1.3);
      }
    }

    // Soul Knight: Vampire Crit (sk_vampire_crit)
    if (isCrit && this.runState.hasUpgrade('sk_vampire_crit')) {
      this.runState.heal(3);
    }

    let hp = enemy.getData('hp') as number;
    hp -= damage;
    enemy.setData('hp', hp);

    // Knockback
    enemy.setVelocity(
      Math.cos(knockbackAngle) * knockbackForce,
      Math.sin(knockbackAngle) * knockbackForce
    );

    // Damage number (pooled)
    this.damageNumbers.show(enemy.x, enemy.y - 12, damage, isCrit ? 'crit' : 'normal');

    // Flash enemy
    enemy.setTint(0xffffff);
    this.time.delayedCall(80, () => {
      if (enemy.active) enemy.clearTint();
    });

    // Life steal
    if (this.runState.data.playerStats.lifeSteal > 0) {
      const healAmount = Math.floor(damage * this.runState.data.playerStats.lifeSteal);
      if (healAmount > 0) {
        this.runState.heal(healAmount);
      }
    }

    // Apply weapon status effects (burn, freeze, bleed, poison, stun, lifesteal)
    const effects = this.runState.data.equippedWeapon?.statusEffects;
    if (effects && enemy.active && hp > 0) {
      for (const eff of effects) {
        if (Math.random() < eff.chance) {
          this.applyStatusEffectToEnemy(enemy, eff);
        }
      }
    }

    // Upgrades inflicting status effects:
    if (enemy.active && hp > 0) {
      if (this.runState.hasUpgrade('burn_mastery') && Math.random() < 0.25) {
        this.applyStatusEffectToEnemy(enemy, { type: 'BURN', chance: 1, duration: 3000, power: 8 });
      }
      if (this.runState.hasUpgrade('poison_mastery') && Math.random() < 0.25) {
        this.applyStatusEffectToEnemy(enemy, { type: 'POISON', chance: 1, duration: 3500, power: 7 });
      }
      if (this.runState.hasUpgrade('frost_mastery') && Math.random() < 0.25) {
        this.applyStatusEffectToEnemy(enemy, { type: 'FREEZE', chance: 1, duration: 2500, power: 0.5 });
      }
      if (this.runState.hasUpgrade('bleed_mastery') && Math.random() < 0.25) {
        this.applyStatusEffectToEnemy(enemy, { type: 'BLEED', chance: 1, duration: 3000, power: 10 });
      }
    }

    // Enemy death
    if (hp <= 0) {
      this.onEnemyDeath(enemy);
    }
  }

  private onPlayerHitEnemy(
    playerObj: Phaser.Types.Physics.Arcade.GameObjectWithBody,
    enemyObj: Phaser.Types.Physics.Arcade.GameObjectWithBody
  ): void {
    if (this.isInvulnerable || this.isPlayerDead) return;

    const enemy = enemyObj as Phaser.Physics.Arcade.Sprite;
    if (!enemy || !enemy.active || enemy.getData('isDead')) return;
    const contactDamage = (enemy.getData('contactDamage') as number) || 5;

    this.damagePlayer(contactDamage);
  }

  private onPlayerPickup(
    playerObj: Phaser.Types.Physics.Arcade.GameObjectWithBody,
    pickupObj: Phaser.Types.Physics.Arcade.GameObjectWithBody
  ): void {
    const pickup = pickupObj as Phaser.Physics.Arcade.Sprite;
    if (!pickup.active) return;

    const type = pickup.getData('pickupType') as string;
    if (type === 'equipment' || type === 'chest' || type === 'weapon' || type === 'rune' || type === 'bag' || type === 'pet') return; // Handled via E key proximity

    const value = pickup.getData('value') as number;
    if (typeof value !== 'number' || isNaN(value)) {
      pickup.destroy();
      return;
    }

    switch (type) {
      case 'xp': {
        const xpStacks = this.runState.data.activeUpgrades.find(u => u.upgradeId === 'xp_gain_up')?.stacks || 0;
        const finalXp = xpStacks > 0 ? Math.round(value * (1 + xpStacks * 0.25)) : value;
        this.damageNumbers.show(this.player.x, this.player.y - 16, finalXp, 'heal');
        const oldLevel = this.runState.data.level;
        const leveledUp = this.runState.addXp(finalXp);
        if (leveledUp) {
          const uiScene = this.scene.get('UIScene') as any;
          if (uiScene && uiScene.flashLevelUp) uiScene.flashLevelUp();
          const levelsGained = Math.max(1, this.runState.data.level - oldLevel);
          this.pendingLevelUps += levelsGained;
          if (!this.isLevelingUp) {
            this.showLevelUpScreen();
          }
        }
        break;
      }
      case 'health': {
        const healMult = this.runState.hasUpgrade('sk_potion_buff') ? 2 : 1;
        const finalHeal = value * healMult;
        this.runState.heal(finalHeal);
        this.damageNumbers.show(this.player.x, this.player.y - 16, finalHeal, 'heal');
        break;
      }
    }

    this.runState.addScore(value);
    pickup.destroy();
  }

  // ============================================================
  //  ENEMY AI
  // ============================================================

  private updateEnemies(delta: number): void {
    const time = this.time.now;
    const enemyList = [...this.enemies.getChildren()] as Phaser.Physics.Arcade.Sprite[];
    for (const enemy of enemyList) {
      if (!enemy || !enemy.active || enemy.getData('isDead')) continue;

      // Status effects
      const stun = enemy.getData('status_stun');
      if (stun && stun.until > time) {
        enemy.setVelocity(0, 0);
        continue;
      }

      const burn = enemy.getData('status_burn');
      if (burn && burn.until > time) {
        if (time >= burn.nextTick) {
          burn.nextTick = time + 400;
          this.applyDamageToEnemy(enemy, burn.power, false, 0, 0);
          if (!enemy.active || enemy.getData('isDead')) continue;
        }
      }

      const poison = enemy.getData('status_poison');
      if (poison && poison.until > time) {
        if (time >= poison.nextTick) {
          poison.nextTick = time + 400;
          this.applyDamageToEnemy(enemy, poison.power, false, 0, 0);
          if (!enemy.active || enemy.getData('isDead')) continue;
        }
      }

      if (!enemy.active || enemy.getData('isDead')) continue;

      const config = enemy.getData('config') as EnemyConfig;
      if (!config) continue;
      let speed = (enemy.getData('speed') as number) || 50;

      const freeze = enemy.getData('status_freeze');
      if (freeze && freeze.until > time) {
        speed = Math.floor(speed * 0.5);
      }

      if (BOSS_TYPES.includes(config.type)) {
        this.updateBossAI(enemy, time);
        continue;
      }

      this.updateEnemyRoleAI(enemy, config, speed, time);
    }
  }

  private updateEnemyRoleAI(
    enemy: Phaser.Physics.Arcade.Sprite,
    config: EnemyConfig,
    speed: number,
    time: number
  ): void {
    const role = config.role || 'MELEE';
    const angleToPlayer = Phaser.Math.Angle.Between(enemy.x, enemy.y, this.player.x, this.player.y);
    const distToPlayer = Phaser.Math.Distance.Between(enemy.x, enemy.y, this.player.x, this.player.y);

    switch (role) {
      case 'MELEE': {
        const lastLunge = enemy.getData('lastLunge') || 0;
        const lungeUntil = enemy.getData('lungeUntil') || 0;
        if (time < lungeUntil) {
          const lungeAngle = enemy.getData('lungeAngle') ?? angleToPlayer;
          enemy.setVelocity(Math.cos(lungeAngle) * speed * 2.2, Math.sin(lungeAngle) * speed * 2.2);
          return;
        }

        if (distToPlayer < 70 && time - lastLunge > 2500) {
          enemy.setData('lastLunge', time);
          enemy.setData('lungeUntil', time + 350);
          enemy.setData('lungeAngle', angleToPlayer);
          enemy.setTint(0xff3333);
          this.time.delayedCall(350, () => { if (enemy.active) enemy.clearTint(); });
          enemy.setVelocity(Math.cos(angleToPlayer) * speed * 2.2, Math.sin(angleToPlayer) * speed * 2.2);
          return;
        }

        enemy.setVelocity(Math.cos(angleToPlayer) * speed, Math.sin(angleToPlayer) * speed);
        break;
      }

      case 'RANGED': {
        if (distToPlayer < 95) {
          const retreatAngle = angleToPlayer + Math.PI;
          enemy.setVelocity(Math.cos(retreatAngle) * speed * 1.15, Math.sin(retreatAngle) * speed * 1.15);
        } else if (distToPlayer > 175) {
          enemy.setVelocity(Math.cos(angleToPlayer) * speed, Math.sin(angleToPlayer) * speed);
        } else {
          const strafeAngle = angleToPlayer + (Math.sin(time / 500) > 0 ? Math.PI / 2 : -Math.PI / 2);
          enemy.setVelocity(Math.cos(strafeAngle) * (speed * 0.7), Math.sin(strafeAngle) * (speed * 0.7));
        }

        const lastShot = enemy.getData('lastRangedShot') || 0;
        if (time - lastShot > 2000) {
          enemy.setData('lastRangedShot', time);
          this.fireEnemyProjectile(enemy.x, enemy.y, angleToPlayer, 150, config.contactDamage, enemy);
        }
        break;
      }

      case 'MAGE': {
        if (distToPlayer < 85) {
          const retreatAngle = angleToPlayer + Math.PI;
          enemy.setVelocity(Math.cos(retreatAngle) * speed * 1.2, Math.sin(retreatAngle) * speed * 1.2);
        } else if (distToPlayer > 185) {
          enemy.setVelocity(Math.cos(angleToPlayer) * speed * 0.85, Math.sin(angleToPlayer) * speed * 0.85);
        } else {
          const floatAngle = angleToPlayer + Math.sin(time / 400) * 0.8;
          enemy.setVelocity(Math.cos(floatAngle) * (speed * 0.5), Math.sin(floatAngle) * (speed * 0.5));
        }

        const lastCast = enemy.getData('lastCast') || 0;
        if (time - lastCast > 2400) {
          enemy.setData('lastCast', time);
          enemy.setTint(0xcc66ff);
          this.time.delayedCall(200, () => { if (enemy.active) enemy.clearTint(); });
          this.fireEnemyProjectile(enemy.x, enemy.y, angleToPlayer, 130, Math.floor(config.contactDamage * 1.2), enemy);
        }
        break;
      }

      case 'SUMMONER': {
        if (distToPlayer < 140) {
          const fleeAngle = angleToPlayer + Math.PI;
          enemy.setVelocity(Math.cos(fleeAngle) * speed * 1.25, Math.sin(fleeAngle) * speed * 1.25);
        } else {
          enemy.setVelocity(Math.cos(angleToPlayer + Math.PI / 2) * speed * 0.4, Math.sin(angleToPlayer + Math.PI / 2) * speed * 0.4);
        }

        const lastSummon = enemy.getData('lastSummon') || 0;
        if (time - lastSummon > 4200) {
          enemy.setData('lastSummon', time);
          const totalMinions = this.enemies.getChildren().filter(c => (c as any).getData('isMinion')).length;
          if (totalMinions < 8) {
            enemy.setTint(0xba55d3);
            this.time.delayedCall(300, () => { if (enemy.active) enemy.clearTint(); });
            this.showFloatingText(enemy.x, enemy.y - 12, 'SUMMON!', '#ba55d3');
            const minionType = this.rng.pick([EnemyType.BAT, EnemyType.MINI_SLIME, EnemyType.SPIDER]);
            const minion = this.spawnEnemy(enemy.x + this.rng.nextFloat(-20, 20), enemy.y + this.rng.nextFloat(-20, 20), ENEMY_CONFIGS[minionType]);
            if (minion) minion.setData('isMinion', true);
          }
        }
        break;
      }

      case 'TANK': {
        const lastShield = enemy.getData('lastShield') || 0;
        if (time - lastShield > 4000) {
          enemy.setData('lastShield', time);
          enemy.setData('shieldUntil', time + 1800);
          this.showFloatingText(enemy.x, enemy.y - 12, 'SHIELD GUARD!', '#44aaff');
        }

        const isGuarding = time < (enemy.getData('shieldUntil') || 0);
        enemy.setData('isShieldGuarding', isGuarding);
        if (isGuarding) {
          enemy.setTint(0x44aaff);
        } else if (enemy.isTinted) {
          enemy.clearTint();
        }

        const tankSpeed = isGuarding ? speed * 0.45 : speed * 0.85;
        enemy.setVelocity(Math.cos(angleToPlayer) * tankSpeed, Math.sin(angleToPlayer) * tankSpeed);
        break;
      }

      case 'SUPPORT': {
        if (distToPlayer < 110) {
          const fleeAngle = angleToPlayer + Math.PI;
          enemy.setVelocity(Math.cos(fleeAngle) * speed * 1.2, Math.sin(fleeAngle) * speed * 1.2);
        } else {
          enemy.setVelocity(Math.cos(angleToPlayer + Math.PI) * speed * 0.3, Math.sin(angleToPlayer + Math.PI) * speed * 0.3);
        }

        const lastSupport = enemy.getData('lastSupport') || 0;
        if (time - lastSupport > 3000) {
          enemy.setData('lastSupport', time);
          let targetAlly: Phaser.Physics.Arcade.Sprite | null = null;
          let lowestHpRatio = 0.99;
          for (const c of this.enemies.getChildren()) {
            const ally = c as Phaser.Physics.Arcade.Sprite;
            if (!ally.active || ally === enemy) continue;
            const aDist = Phaser.Math.Distance.Between(enemy.x, enemy.y, ally.x, ally.y);
            if (aDist < 160) {
              const aHp = ally.getData('hp') as number;
              const aMaxHp = ally.getData('maxHp') as number || aHp;
              const ratio = aHp / aMaxHp;
              if (ratio < lowestHpRatio) {
                lowestHpRatio = ratio;
                targetAlly = ally;
              }
            }
          }

          if (targetAlly) {
            const currentHp = targetAlly.getData('hp') as number;
            const maxHp = targetAlly.getData('maxHp') as number || (currentHp + 25);
            targetAlly.setData('hp', Math.min(maxHp, currentHp + 25));
            this.showFloatingText(targetAlly.x, targetAlly.y - 12, '+25 HP & Speed!', '#55ff77');
            targetAlly.setTint(0x55ff77);
            this.time.delayedCall(400, () => { if (targetAlly?.active) targetAlly.clearTint(); });
          }
        }
        break;
      }
    }
  }

  private updateBossAI(boss: Phaser.Physics.Arcade.Sprite, time: number): void {
    const config = boss.getData('config') as EnemyConfig;
    const speed = boss.getData('speed') as number;
    let state = boss.getData('state') as string || 'CHASE';
    
    let stateTime = boss.getData('stateTime');
    if (stateTime === undefined) {
      stateTime = time;
      boss.setData('stateTime', time);
      boss.setData('flags', {});
    }

    const elapsed = time - stateTime;
    const angleToPlayer = Phaser.Math.Angle.Between(boss.x, boss.y, this.player.x, this.player.y);
    const distToPlayer = Phaser.Math.Distance.Between(boss.x, boss.y, this.player.x, this.player.y);
    const flags = boss.getData('flags') || {};

    const moveX = Math.cos(angleToPlayer) * speed;
    const moveY = Math.sin(angleToPlayer) * speed;

    switch (config.type) {
      case EnemyType.SLIME_KING:
        if (state === 'CHASE') {
          boss.setVelocity(moveX, moveY);
          if (elapsed > 3000) {
            const r = this.rng.nextFloat(0, 1);
            this.setBossState(boss, r < 0.4 ? 'SPREAD_SHOT' : (r < 0.8 ? 'DASH' : 'SUMMON_MINIONS'), time);
          }
        } else if (state === 'SUMMON_MINIONS') {
          boss.setVelocity(moveX, moveY);
          if (!flags.minions) {
            flags.minions = true;
            for(let i=0; i<3; i++) this.spawnEnemy(boss.x + this.rng.nextFloat(-30, 30), boss.y + this.rng.nextFloat(-30, 30), ENEMY_CONFIGS[EnemyType.MINI_SLIME]);
          }
          if (elapsed > 500) this.setBossState(boss, 'CHASE', time);
        } else if (state === 'SPREAD_SHOT') {
          boss.setVelocity(moveX, moveY);
          if (!flags.shotFired) {
            flags.shotFired = true;
            const projCount = 8;
            for (let i = 0; i < projCount; i++) {
              this.fireEnemyProjectile(boss.x, boss.y, angleToPlayer + (i - projCount/2) * 0.2, 100, 15, boss);
            }
          }
          if (elapsed > 500) this.setBossState(boss, 'CHASE', time);
        } else if (state === 'DASH') {
          if (elapsed < 500) {
            boss.setTint(Math.floor(elapsed / 100) % 2 === 0 ? 0xff0000 : 0xffffff);
            boss.setVelocity(0, 0);
          } else if (elapsed < 1000) {
            boss.clearTint();
            const dashA = boss.getData('dashAngle') as number;
            boss.setVelocity(Math.cos(dashA) * speed * 4, Math.sin(dashA) * speed * 4);
          } else {
            this.setBossState(boss, 'CHASE', time);
          }
        }
        break;

      case EnemyType.GOBLIN_KING:
        if (state === 'CHASE') {
          boss.setVelocity(moveX, moveY);
          if (elapsed > 4000) {
            const r = this.rng.nextFloat(0, 1);
            this.setBossState(boss, r < 0.4 ? 'SUMMON' : (r < 0.8 && distToPlayer < 60 ? 'FLURRY' : 'SUMMON_MINIONS'), time);
          }
        } else if (state === 'SUMMON_MINIONS') {
          boss.setVelocity(moveX, moveY);
          if (!flags.minions) {
            flags.minions = true;
            boss.setTint(0xffaa00);
            for(let i=0; i<3; i++) this.spawnEnemy(boss.x + this.rng.nextFloat(-30, 30), boss.y + this.rng.nextFloat(-30, 30), ENEMY_CONFIGS[EnemyType.GUARD]);
          }
          if (elapsed > 500) { boss.clearTint(); this.setBossState(boss, 'CHASE', time); }
        } else if (state === 'SUMMON') {
          boss.setVelocity(moveX, moveY);
          boss.setTint(0xffff00);
          if (!flags.summoned) {
            flags.summoned = true;
            for(let i=0; i<2; i++) this.spawnEnemy(boss.x + this.rng.nextFloat(-20, 20), boss.y + this.rng.nextFloat(-20, 20), ENEMY_CONFIGS[EnemyType.GUARD]);
          }
          if (elapsed > 1000) { boss.clearTint(); this.setBossState(boss, 'CHASE', time); }
        } else if (state === 'FLURRY') {
          boss.setVelocity(moveX, moveY);
          if (Math.floor(elapsed / 100) % 2 === 0) {
            if (distToPlayer < 40 && (!flags.lastHit || time - flags.lastHit > 200)) {
              flags.lastHit = time;
              this.damagePlayer(config.contactDamage * 1.5);
            }
            boss.setTint(0xff8800);
          } else boss.clearTint();
          if (elapsed > 1000) this.setBossState(boss, 'CHASE', time);
        }
        break;

      case EnemyType.NECROMANCER:
        if (state === 'CHASE') {
          if (distToPlayer < 80) boss.setVelocity(Math.cos(angleToPlayer + Math.PI) * speed, Math.sin(angleToPlayer + Math.PI) * speed);
          else boss.setVelocity(moveX, moveY);
          if (elapsed > 2500) {
            const r = this.rng.nextFloat(0, 1);
            this.setBossState(boss, r < 0.4 ? 'MAGIC_MISSILE' : (r < 0.8 ? 'TELEPORT' : 'SUMMON_MINIONS'), time);
          }
        } else if (state === 'SUMMON_MINIONS') {
          boss.setVelocity(moveX, moveY);
          if (!flags.minions) {
            flags.minions = true;
            boss.setTint(0xaa00ff);
            for(let i=0; i<3; i++) this.spawnEnemy(boss.x + this.rng.nextFloat(-30, 30), boss.y + this.rng.nextFloat(-30, 30), ENEMY_CONFIGS[EnemyType.SKELETON]);
          }
          if (elapsed > 500) { boss.clearTint(); this.setBossState(boss, 'CHASE', time); }
        } else if (state === 'MAGIC_MISSILE') {
          boss.setVelocity(moveX, moveY);
          const shotIndex = Math.floor(elapsed / 300);
          if (shotIndex < 3 && (flags.shots || 0) <= shotIndex) {
            flags.shots = shotIndex + 1;
            this.fireEnemyProjectile(boss.x, boss.y, angleToPlayer + this.rng.nextFloat(-0.3, 0.3), 120, 10, boss);
          }
          if (elapsed > 1000) this.setBossState(boss, 'CHASE', time);
        } else if (state === 'TELEPORT') {
          boss.setVelocity(0, 0);
          if (elapsed < 300) boss.setAlpha(1 - elapsed/300);
          else if (!flags.teleported) {
            flags.teleported = true;
            const safeA = this.rng.nextFloat(0, Math.PI * 2);
            boss.setPosition(this.player.x + Math.cos(safeA) * 120, this.player.y + Math.sin(safeA) * 120);
          } else if (elapsed < 600) boss.setAlpha((elapsed-300)/300);
          else { boss.setAlpha(1); this.setBossState(boss, 'CHASE', time); }
        }
        break;

      case EnemyType.VAMPIRE_LORD:
        if (state === 'CHASE') {
          boss.setVelocity(moveX, moveY);
          if (elapsed > 3000) {
            const r = this.rng.nextFloat(0, 1);
            this.setBossState(boss, r < 0.5 ? 'BAT_SWARM' : 'SUMMON_MINIONS', time);
          }
        } else if (state === 'SUMMON_MINIONS') {
          boss.setVelocity(moveX, moveY);
          if (!flags.minions) {
            flags.minions = true;
            for(let i=0; i<3; i++) this.spawnEnemy(boss.x + this.rng.nextFloat(-30, 30), boss.y + this.rng.nextFloat(-30, 30), ENEMY_CONFIGS[EnemyType.BAT]);
          }
          if (elapsed > 500) this.setBossState(boss, 'CHASE', time);
        } else if (state === 'BAT_SWARM') {
          boss.setVelocity(moveX, moveY);
          if (!flags.swarm) {
            flags.swarm = true;
            for(let i=0; i<5; i++) this.fireEnemyProjectile(boss.x, boss.y, angleToPlayer + this.rng.nextFloat(-0.5, 0.5), 150, 10, boss);
            boss.setData('hp', Math.min(boss.getData('maxHp'), boss.getData('hp') + 50));
          }
          if (elapsed > 500) this.setBossState(boss, 'CHASE', time);
        }
        break;

      case EnemyType.SPIDER_QUEEN:
        if (state === 'CHASE') {
          boss.setVelocity(moveX, moveY);
          if (elapsed > 3500) {
            const r = this.rng.nextFloat(0, 1);
            this.setBossState(boss, r < 0.5 ? 'WEB_SHOT' : 'SUMMON_MINIONS', time);
          }
        } else if (state === 'SUMMON_MINIONS') {
          boss.setVelocity(moveX, moveY);
          if (!flags.minions) {
            flags.minions = true;
            for(let i=0; i<2; i++) this.spawnEnemy(boss.x + this.rng.nextFloat(-30, 30), boss.y + this.rng.nextFloat(-30, 30), ENEMY_CONFIGS[EnemyType.SPIDER]);
          }
          if (elapsed > 500) this.setBossState(boss, 'CHASE', time);
        } else if (state === 'WEB_SHOT') {
          boss.setVelocity(moveX, moveY);
          if (!flags.webbed) {
            flags.webbed = true;
            this.fireEnemyProjectile(boss.x, boss.y, angleToPlayer, 200, 5, boss);
          }
          if (elapsed > 500) this.setBossState(boss, 'CHASE', time);
        }
        break;

      case EnemyType.GOLEM:
        if (state === 'CHASE') {
          boss.setVelocity(moveX, moveY);
          if (elapsed > 4000) {
            const r = this.rng.nextFloat(0, 1);
            this.setBossState(boss, r < 0.5 ? 'SLAM' : 'SUMMON_MINIONS', time);
          }
        } else if (state === 'SUMMON_MINIONS') {
          boss.setVelocity(0, 0); // Stops to summon
          if (!flags.minions) {
            flags.minions = true;
            boss.setTint(0x888888);
            for(let i=0; i<2; i++) this.spawnEnemy(boss.x + this.rng.nextFloat(-40, 40), boss.y + this.rng.nextFloat(-40, 40), ENEMY_CONFIGS[EnemyType.MINI_GOLEM]);
          }
          if (elapsed > 1000) { boss.clearTint(); this.setBossState(boss, 'CHASE', time); }
        } else if (state === 'SLAM') {
          boss.setVelocity(0, 0); // Stops to slam
          if (elapsed < 1000) {
            boss.setTint(Math.floor(elapsed / 100) % 2 === 0 ? 0xffffff : 0x888888);
          } else if (!flags.slammed) {
            flags.slammed = true;
            boss.clearTint();
            this.cameras.main.shake(300, 0.02);
            if (distToPlayer < 80) this.damagePlayer(config.contactDamage * 2);
          } else if (elapsed > 1500) {
            this.setBossState(boss, 'CHASE', time);
          }
        }
        break;

      case EnemyType.PHANTOM_KNIGHT:
        if (state === 'CHASE') {
          boss.setVelocity(moveX, moveY);
          if (elapsed > 3000) {
            const r = this.rng.nextFloat(0, 1);
            this.setBossState(boss, r < 0.5 ? 'GHOST_DASH' : 'SUMMON_MINIONS', time);
          }
        } else if (state === 'SUMMON_MINIONS') {
          boss.setVelocity(moveX, moveY);
          if (!flags.minions) {
            flags.minions = true;
            boss.setAlpha(0.7);
            for(let i=0; i<2; i++) this.spawnEnemy(boss.x + this.rng.nextFloat(-30, 30), boss.y + this.rng.nextFloat(-30, 30), ENEMY_CONFIGS[EnemyType.GHOST]);
          }
          if (elapsed > 500) { boss.setAlpha(1); this.setBossState(boss, 'CHASE', time); }
        } else if (state === 'GHOST_DASH') {
          if (elapsed < 500) { 
            boss.setVelocity(0,0); 
            boss.setAlpha(0.5); 
          } else if (elapsed < 1000) {
            boss.setAlpha(0.3);
            const dashA = boss.getData('dashAngle') as number;
            boss.setVelocity(Math.cos(dashA) * speed * 3, Math.sin(dashA) * speed * 3);
          } else { 
            boss.setAlpha(1);
            this.setBossState(boss, 'CHASE', time); 
          }
        }
        break;

      case EnemyType.DRAGON_WHELP:
        if (state === 'CHASE') {
          boss.setVelocity(moveX, moveY);
          if (elapsed > 2500) {
            const r = this.rng.nextFloat(0, 1);
            this.setBossState(boss, r < 0.5 ? 'FIRE_BREATH' : 'SUMMON_MINIONS', time);
          }
        } else if (state === 'SUMMON_MINIONS') {
          boss.setVelocity(moveX, moveY);
          if (!flags.minions) {
            flags.minions = true;
            for(let i=0; i<3; i++) this.spawnEnemy(boss.x + this.rng.nextFloat(-30, 30), boss.y + this.rng.nextFloat(-30, 30), ENEMY_CONFIGS[EnemyType.FIRE_WISP]);
          }
          if (elapsed > 500) this.setBossState(boss, 'CHASE', time);
        } else if (state === 'FIRE_BREATH') {
          boss.setVelocity(moveX, moveY);
          const breathTick = Math.floor(elapsed / 100);
          if (breathTick < 8 && (flags.breath || 0) <= breathTick) {
            flags.breath = breathTick + 1;
            this.fireEnemyProjectile(boss.x, boss.y, angleToPlayer + this.rng.nextFloat(-0.2, 0.2), 150, 8, boss);
          }
          if (elapsed > 1000) this.setBossState(boss, 'CHASE', time);
        }
        break;

      case EnemyType.CORRUPT_TREANT:
        if (state === 'CHASE') {
          boss.setVelocity(moveX, moveY);
          if (elapsed > 4000) {
            const r = this.rng.nextFloat(0, 1);
            this.setBossState(boss, r < 0.5 ? 'HEAL' : 'SUMMON_MINIONS', time);
          }
        } else if (state === 'SUMMON_MINIONS') {
          boss.setVelocity(0, 0); // Stops to root spawn
          if (!flags.minions) {
            flags.minions = true;
            boss.setTint(0x55ff55);
            for(let i=0; i<3; i++) this.spawnEnemy(boss.x + this.rng.nextFloat(-40, 40), boss.y + this.rng.nextFloat(-40, 40), ENEMY_CONFIGS[EnemyType.SAPLING]);
          }
          if (elapsed > 800) { boss.clearTint(); this.setBossState(boss, 'CHASE', time); }
        } else if (state === 'HEAL') {
          boss.setVelocity(moveX, moveY);
          if (Math.floor(elapsed / 200) % 2 === 0) {
            boss.setTint(0x00ff00);
            if (!flags.lastHeal || time - flags.lastHeal > 200) {
              flags.lastHeal = time;
              boss.setData('hp', Math.min(boss.getData('maxHp'), boss.getData('hp') + 10));
            }
          } else boss.clearTint();
          if (elapsed > 1000) this.setBossState(boss, 'CHASE', time);
        }
        break;

      case EnemyType.MIMIC_KING:
        if (state === 'CHASE') {
          boss.setVelocity(moveX, moveY);
          if (elapsed > 1500) {
            const r = this.rng.nextFloat(0, 1);
            this.setBossState(boss, r < 0.5 ? 'COIN_SPRAY' : 'SUMMON_MINIONS', time);
          }
        } else if (state === 'SUMMON_MINIONS') {
          boss.setVelocity(moveX, moveY);
          if (!flags.minions) {
            flags.minions = true;
            for(let i=0; i<2; i++) this.spawnEnemy(boss.x + this.rng.nextFloat(-20, 20), boss.y + this.rng.nextFloat(-20, 20), ENEMY_CONFIGS[EnemyType.LITTLE_MIMIC]);
          }
          if (elapsed > 500) this.setBossState(boss, 'CHASE', time);
        } else if (state === 'COIN_SPRAY') {
          boss.setVelocity(moveX, moveY);
          if (!flags.sprayed) {
            flags.sprayed = true;
            for(let i=0; i<6; i++) this.fireEnemyProjectile(boss.x, boss.y, this.rng.nextFloat(0, Math.PI*2), 120, 15, boss);
          }
          if (elapsed > 500) this.setBossState(boss, 'CHASE', time);
        }
        break;

      case EnemyType.CRYSTAL_BEHEMOTH:
        if (state === 'CHASE') {
          boss.setVelocity(moveX, moveY);
          if (elapsed > 3500) {
            const r = this.rng.nextFloat(0, 1);
            this.setBossState(boss, r < 0.5 ? 'LASER' : 'SUMMON_MINIONS', time);
          }
        } else if (state === 'SUMMON_MINIONS') {
          boss.setVelocity(moveX, moveY);
          if (!flags.minions) {
            flags.minions = true;
            boss.setTint(0xffffff);
            for(let i=0; i<3; i++) this.spawnEnemy(boss.x + this.rng.nextFloat(-30, 30), boss.y + this.rng.nextFloat(-30, 30), ENEMY_CONFIGS[EnemyType.CRYSTAL_SHARD]);
          }
          if (elapsed > 500) { boss.clearTint(); this.setBossState(boss, 'CHASE', time); }
        } else if (state === 'LASER') {
          boss.setVelocity(moveX, moveY);
          if (elapsed < 500) {
            boss.setTint(0x00ffff);
          } else if (!flags.lasered) {
            flags.lasered = true;
            boss.clearTint();
            this.fireEnemyProjectile(boss.x, boss.y, angleToPlayer, 400, 25, boss);
          } else if (elapsed > 1000) {
            this.setBossState(boss, 'CHASE', time);
          }
        }
        break;

      case EnemyType.SHADOW_ASSASSIN:
        if (state === 'CHASE') {
          boss.setAlpha(0.2); // Invisible
          boss.setVelocity(moveX, moveY);
          if (elapsed > 3000) {
            const r = this.rng.nextFloat(0, 1);
            if (distToPlayer < 60 && r < 0.5) this.setBossState(boss, 'STRIKE', time);
            else if (r >= 0.5) this.setBossState(boss, 'SUMMON_MINIONS', time);
          }
        } else if (state === 'SUMMON_MINIONS') {
          boss.setVelocity(moveX, moveY);
          if (!flags.minions) {
            flags.minions = true;
            for(let i=0; i<2; i++) this.spawnEnemy(boss.x + this.rng.nextFloat(-20, 20), boss.y + this.rng.nextFloat(-20, 20), ENEMY_CONFIGS[EnemyType.SHADOW_CLONE]);
          }
          if (elapsed > 500) this.setBossState(boss, 'CHASE', time);
        } else if (state === 'STRIKE') {
          boss.setVelocity(moveX, moveY); // Unhide while moving and striking
          boss.setAlpha(1); // Reveal
          if (!flags.struck) {
            flags.struck = true;
            if (distToPlayer < 70) this.damagePlayer(config.contactDamage * 2);
          }
          if (elapsed > 800) this.setBossState(boss, 'CHASE', time);
        }
        break;

      case EnemyType.VOID_CULTIST:
        if (state === 'CHASE') {
          boss.setVelocity(moveX, moveY);
          if (elapsed > 3000) {
            const r = this.rng.nextFloat(0, 1);
            this.setBossState(boss, r < 0.5 ? 'VOID_BOLT' : 'SUMMON_MINIONS', time);
          }
        } else if (state === 'SUMMON_MINIONS') {
          boss.setVelocity(0, 0); // Stops to channel void
          if (!flags.minions) {
            flags.minions = true;
            boss.setTint(0x5500aa);
            for(let i=0; i<3; i++) this.spawnEnemy(boss.x + this.rng.nextFloat(-40, 40), boss.y + this.rng.nextFloat(-40, 40), ENEMY_CONFIGS[EnemyType.VOID_SPAWN]);
          }
          if (elapsed > 800) { boss.clearTint(); this.setBossState(boss, 'CHASE', time); }
        } else if (state === 'VOID_BOLT') {
          boss.setVelocity(moveX, moveY);
          if (!flags.bolted) {
            flags.bolted = true;
            this.fireEnemyProjectile(boss.x, boss.y, angleToPlayer, 80, 20, boss); 
          }
          if (elapsed > 1000) this.setBossState(boss, 'CHASE', time);
        }
        break;
    }
    
    // Save updated flags
    boss.setData('flags', flags);
  }

  private setBossState(boss: Phaser.Physics.Arcade.Sprite, state: string, time: number): void {
    boss.setData('state', state);
    boss.setData('stateTime', time);
    boss.setData('flags', {});
    boss.setVelocity(0, 0);
    boss.clearTint();
    boss.setAlpha(1);
    if (state === 'DASH' || state === 'GHOST_DASH') {
      boss.setData('dashAngle', Phaser.Math.Angle.Between(boss.x, boss.y, this.player.x, this.player.y));
    }
  }

  private fireEnemyProjectile(
    x: number,
    y: number,
    angle: number,
    speed: number,
    damage: number,
    sourceBoss?: Phaser.Physics.Arcade.Sprite
  ): void {
    if (!this.enemyProjectiles) {
      this.enemyProjectiles = this.physics.add.group();
      this.physics.add.overlap(this.player, this.enemyProjectiles, this.onPlayerHitEnemyProjectile as any, undefined, this);
      this.physics.add.overlap(this.enemyProjectiles, this.indestructibleObstacles, (p: any) => p.destroy(), undefined, this);
      this.physics.add.overlap(this.enemyProjectiles, this.destructibleObstacles, (p: any, o: any) => {
        p.destroy();
        const hp = ((o.getData('hp') as number) || 30) - 10;
        o.setData('hp', hp);
        if (hp <= 0) this.destroyObstacle(o);
      }, undefined, this);
    }
    const proj = this.enemyProjectiles.create(x, y, 'projectile_orb') as Phaser.Physics.Arcade.Sprite;
    proj.setTint(0xff0000);
    proj.setDepth(8);
    proj.setVelocity(Math.cos(angle) * speed, Math.sin(angle) * speed);

    const dmgMult = sourceBoss ? (sourceBoss.getData('dmgMultiplier') || 1) : 1;
    const playerDmg = Math.max(12, Math.floor(this.runState.data.weaponStats.damage * this.runState.data.playerStats.damage));
    const minProjDmg = Math.ceil(playerDmg * 0.55);
    const maxProjDmg = Math.min(25, Math.ceil(this.runState.data.playerStats.maxHp * 0.25));
    const finalDamage = Phaser.Math.Clamp(Math.round(damage * dmgMult * 0.6), minProjDmg, maxProjDmg);

    proj.setData('damage', finalDamage);
    proj.setData('spawnTime', this.time.now);
    proj.setData('lifetime', 3000);
  }

  private onPlayerHitEnemyProjectile(playerObj: any, projObj: any): void {
    if (this.isInvulnerable || this.isPlayerDead) return;
    const proj = projObj as Phaser.Physics.Arcade.Sprite;
    if (!proj.active) return;
    
    const damage = proj.getData('damage') as number;
    this.damagePlayer(damage);
    proj.destroy();
  }

  // ============================================================
  //  PROJECTILE MANAGEMENT
  // ============================================================

  private updateProjectiles(time: number): void {
    this.projectiles.getChildren().forEach(child => {
      const proj = child as Phaser.Physics.Arcade.Sprite;
      if (!proj.active) return;

      const spawnTime = proj.getData('spawnTime') as number;
      const lifetime = proj.getData('lifetime') as number;

      if (time - spawnTime > lifetime) {
        proj.destroy();
      }
    });

    if (this.enemyProjectiles) {
      this.enemyProjectiles.getChildren().forEach(child => {
        const proj = child as Phaser.Physics.Arcade.Sprite;
        if (!proj.active) return;
        const spawnTime = proj.getData('spawnTime') as number;
        const lifetime = proj.getData('lifetime') as number;
        if (time - spawnTime > lifetime) proj.destroy();
      });
    }
  }

  // ============================================================
  //  DAMAGE & DEATH
  // ============================================================

  private damagePlayer(amount: number): void {
    if (this.isInvulnerable || this.isPlayerDead) return;

    // +15% damage scaling for enemies and bosses
    amount = Math.max(1, Math.round(amount * 1.15));

    // Dodge check (Ghost Step)
    const dodgeStacks = this.runState.data.activeUpgrades.find(u => u.upgradeId === 'dodge_chance_up')?.stacks || 0;
    if (dodgeStacks > 0 && Math.random() < dodgeStacks * 0.12) {
      this.showFloatingText(this.player.x, this.player.y - 16, 'NÉ ĐÒN (DODGE)!', '#88ffff');
      return;
    }

    // Armor check (Iron Plating)
    const armorStacks = this.runState.data.activeUpgrades.find(u => u.upgradeId === 'armor_up')?.stacks || 0;
    if (armorStacks > 0) {
      amount = Math.max(1, Math.round(amount * (1 - armorStacks * 0.15)));
    }

    // Soul Knight: Shield Break Invulnerability Buffer (sk_shield_invuln)
    const now = this.time.now;
    if (this.runState.hasUpgrade('sk_shield_invuln') && (now - this.lastShieldInvulnTime > 30000)) {
      this.lastShieldInvulnTime = now;
      this.isInvulnerable = true;
      this.player.setTint(0x00ffff);
      this.showFloatingText(this.player.x, this.player.y - 24, 'KHIÊN BẤT TỬ KÍCH HOẠT!', '#00ffff');
      this.time.delayedCall(2500, () => {
        this.isInvulnerable = false;
        if (this.player.active) this.player.clearTint();
      });
    }

    // Soul Knight: Frost Armor Nova (sk_frost_nova)
    if (this.runState.hasUpgrade('sk_frost_nova')) {
      const nova = this.add.circle(this.player.x, this.player.y, 110, 0x88ddff, 0.4).setDepth(8);
      this.tweens.add({ targets: nova, scale: 1.5, alpha: 0, duration: 300, onComplete: () => nova.destroy() });
      for (const enemy of this.enemies.getChildren() as Phaser.Physics.Arcade.Sprite[]) {
        if (enemy.active && Phaser.Math.Distance.Between(this.player.x, this.player.y, enemy.x, enemy.y) <= 120) {
          this.applyStatusEffectToEnemy(enemy, { type: 'FREEZE', duration: 2500, chance: 1, power: 0.5 });
        }
      }
    }

    // Thorns reflect (Spiked Carapace)
    const thornsStacks = this.runState.data.activeUpgrades.find(u => u.upgradeId === 'thorns_up')?.stacks || 0;
    if (thornsStacks > 0) {
      const reflectDmg = Math.round(amount * thornsStacks * 1.5);
      for (const enemy of this.enemies.getChildren() as Phaser.Physics.Arcade.Sprite[]) {
        if (enemy.active && Phaser.Math.Distance.Between(this.player.x, this.player.y, enemy.x, enemy.y) <= 90) {
          this.applyDamageToEnemy(enemy, reflectDmg, false, 0, 40);
        }
      }
    }

    const died = this.runState.takeDamage(amount);

    // Screen shake
    this.cameras.main.shake(GAME_CONFIG.camera.shakeDuration, GAME_CONFIG.camera.shakeIntensity);

    // Flash HP bar
    const uiScene = this.scene.get('UIScene') as any;
    if (uiScene && uiScene.flashDamage) uiScene.flashDamage();

    // Red tint flash on player
    this.player.setTint(0xff4444);
    this.time.delayedCall(100, () => {
      if (this.player.active && !this.isPlayerDead) this.player.clearTint();
    });

    // Invulnerability
    this.isInvulnerable = true;
    this.player.setAlpha(0.5);

    this.time.delayedCall(INVULNERABILITY_DURATION, () => {
      this.isInvulnerable = false;
      if (this.player.active) this.player.setAlpha(1);
    });

    // Show damage number on player (pooled)
    this.damageNumbers.show(this.player.x, this.player.y - 16, amount, 'playerDamage');

    if (died) {
      this.onPlayerDeath();
    }
  }

  private onPlayerDeath(): void {
    this.isPlayerDead = true;
    this.player.setVelocity(0, 0);
    this.player.setTint(0xff0000);

    // Strong screen shake
    this.cameras.main.shake(300, 0.01);

    this.time.delayedCall(1000, () => {
      this.scene.start('GameOverScene', {
        carriagesCleared: this.runState.data.carriagesCleared,
        score: this.runState.data.score,
      });
    });
  }

  private onEnemyDeath(enemy: Phaser.Physics.Arcade.Sprite): void {
    if (!enemy || !enemy.active || enemy.getData('isDead')) return;
    enemy.setData('isDead', true);

    const config = enemy.getData('config') as EnemyConfig;
    if (!config) {
      enemy.destroy();
      return;
    }
    this.enemiesAlive = Math.max(0, this.enemiesAlive - 1);
    this.runState.addScore(config.xpValue * 10);

    // Spawn XP pickup
    this.spawnPickup(enemy.x, enemy.y, 'xp', config.xpValue);

    // Chance to spawn health pickup
    if (this.rng.chance(0.15)) {
      this.spawnPickup(
        enemy.x + this.rng.nextFloat(-10, 10),
        enemy.y + this.rng.nextFloat(-10, 10),
        'health',
        10
      );
    }
    
    if (BOSS_TYPES.includes(config.type)) {
      // Massive boss explosion effect
      this.cameras.main.shake(500, 0.015);
      this.cameras.main.flash(200, 255, 255, 255);
      // Extra XP
      for (let i = 0; i < 10; i++) {
        this.spawnPickup(enemy.x + this.rng.nextFloat(-20, 20), enemy.y + this.rng.nextFloat(-20, 20), 'xp', 20);
      }
      // Guaranteed rare/legendary weapon drop directly (chest still spawns)
      const weapon = rollWeaponDrop(this.rng, this.runState.data.currentCarriage + 10); // +10 to boost rarity chances
      this.spawnWeaponDrop(enemy.x, enemy.y - 15, weapon);
    } else {
      // Chance to drop loot: weapon or gear (10% for normal enemies)
      if (this.rng.chance(0.1)) {
        this.spawnRandomLoot(enemy.x, enemy.y);
      }
    }

    enemy.destroy();
  }

  // ============================================================
  //  PICKUPS & EQUIPMENT
  // ============================================================

  private spawnPickup(x: number, y: number, type: string, value: number): void {
    const key = type === 'xp' ? 'pickup_xp' : 'pickup_health';
    const pickup = this.pickups.create(x, y, key) as Phaser.Physics.Arcade.Sprite;
    pickup.setDepth(3);
    pickup.setData('pickupType', type);
    pickup.setData('value', value);

    // Small bounce effect
    this.tweens.add({
      targets: pickup,
      y: y - 8,
      duration: 200,
      yoyo: true,
      ease: 'Quad.easeOut',
    });
  }

  /**
   * Drops despawn after 100 seconds (100,000 ms), with a warning flash during the final 15 seconds.
   */
  private setupItemDespawn(pickup: Phaser.Physics.Arcade.Sprite, glow?: Phaser.GameObjects.Shape): void {
    const despawnTime = 100000; // 100 seconds
    const warningTime = 15000;  // Last 15 seconds

    const warningTimer = this.time.delayedCall(despawnTime - warningTime, () => {
      if (!pickup.active) return;
      this.tweens.add({
        targets: glow && glow.active ? [pickup, glow] : [pickup],
        alpha: 0.2,
        duration: 250,
        yoyo: true,
        repeat: Math.floor(warningTime / 500),
      });
    });

    const despawnTimer = this.time.delayedCall(despawnTime, () => {
      if (pickup.active) {
        if (glow && glow.active) glow.destroy();
        pickup.destroy();
      }
    });

    pickup.once('destroy', () => {
      warningTimer.remove();
      despawnTimer.remove();
      if (glow && glow.active) glow.destroy();
    });
  }

  private spawnEquipmentDrop(x: number, y: number, equipment: EquipmentConfig | string): void {
    const config = typeof equipment === 'string' ? createEquipmentItem(equipment) : equipment;
    if (!config) return;

    const pickup = this.pickups.create(x, y, config.spriteKey) as Phaser.Physics.Arcade.Sprite;
    pickup.setDepth(3);
    pickup.setData('pickupType', 'equipment');
    pickup.setData('equipmentId', config.id);
    pickup.setData('equipmentItem', config);

    const rarityHex = config.rarity ? RARITY_COLOR_HEX[config.rarity] : 0x88aacc;
    const glow = this.add.circle(x, y, 10, rarityHex, 0.35).setDepth(2);
    glow.setStrokeStyle(1, rarityHex, 0.9);
    pickup.setData('glow', glow);
    pickup.once('destroy', () => glow.destroy());

    // Hover effect
    this.tweens.add({
      targets: [pickup, glow],
      y: y - 6,
      duration: 800,
      yoyo: true,
      repeat: -1,
      ease: 'Sine.easeInOut',
    });

    this.setupItemDespawn(pickup, glow);
  }

  private spawnChest(x: number, y: number): void {
    const chest = this.pickups.create(x, y, 'chest') as Phaser.Physics.Arcade.Sprite;
    chest.setDepth(3);
    chest.setData('pickupType', 'chest');
    // Pop-in effect
    chest.setScale(0);
    this.tweens.add({ targets: chest, scale: 1, duration: 250, ease: 'Back.easeOut' });
  }

  /** Drop a random dark-fantasy RPG item: weapon, equipment, rune, bag, pet, or pet food */
  private spawnRandomLoot(x: number, y: number, prioritizeWeapon: boolean = false): void {
    const roll = this.rng.nextFloat(0, 1);
    const weaponDropRate = prioritizeWeapon ? 0.75 : 0.25;
    if (roll < weaponDropRate) {
      const weapon = rollWeaponDrop(this.rng, this.runState.data.currentCarriage);
      this.spawnWeaponDrop(x, y, weapon);
    } else if (roll < (weaponDropRate + 0.23)) {
      const gear = rollEquipmentDrop(this.rng, this.runState.data.currentCarriage);
      this.spawnEquipmentDrop(x, y, gear);
    } else if (roll < (weaponDropRate + 0.43)) {
      const runeKeys = Object.keys(RUNE_CONFIGS);
      this.spawnRuneDrop(x, y, createRuneItem(this.rng.pick(runeKeys)));
    } else if (roll < (weaponDropRate + 0.53)) {
      const bagKeys = Object.keys(BAG_CONFIGS);
      this.spawnBagDrop(x, y, createBagItem(this.rng.pick(bagKeys)));
    } else if (roll < (weaponDropRate + 0.63)) {
      const petKeys = Object.keys(PET_CONFIGS);
      this.spawnPetDrop(x, y, createPetItem(this.rng.pick(petKeys)));
    } else {
      const foodKeys = Object.keys(PET_FOOD_CONFIGS);
      this.spawnPetFoodDrop(x, y, createPetFoodItem(this.rng.pick(foodKeys)), 1);
    }
  }

  private spawnWeaponDrop(x: number, y: number, weapon: WeaponItem): void {
    const iconKey = `icon_${weapon.kind.toLowerCase()}`;
    const pickup = this.pickups.create(x, y, iconKey) as Phaser.Physics.Arcade.Sprite;
    pickup.setDepth(3);
    pickup.setData('pickupType', 'weapon');
    pickup.setData('weaponItem', weapon);

    // Rarity glow ring
    const glow = this.add.circle(x, y, 11, RARITY_COLOR_HEX[weapon.rarity], 0.3).setDepth(2);
    glow.setStrokeStyle(1, RARITY_COLOR_HEX[weapon.rarity], 0.9);
    pickup.setData('glow', glow);
    pickup.once('destroy', () => glow.destroy());

    this.tweens.add({
      targets: [pickup, glow],
      y: y - 6,
      duration: 800,
      yoyo: true,
      repeat: -1,
      ease: 'Sine.easeInOut',
    });

    this.setupItemDespawn(pickup, glow);
  }

  private spawnRuneDrop(x: number, y: number, rune: RuneItem, count: number = 1): void {
    const pickup = this.pickups.create(x, y, rune.spriteKey) as Phaser.Physics.Arcade.Sprite;
    pickup.setDepth(3);
    pickup.setData('pickupType', 'rune');
    pickup.setData('runeItem', rune);
    pickup.setData('runeCount', count);

    const glow = this.add.circle(x, y, 9, RARITY_COLOR_HEX[rune.rarity], 0.35).setDepth(2);
    glow.setStrokeStyle(1, RARITY_COLOR_HEX[rune.rarity], 0.9);
    pickup.setData('glow', glow);
    pickup.once('destroy', () => glow.destroy());

    this.tweens.add({ targets: [pickup, glow], y: y - 5, duration: 800, yoyo: true, repeat: -1, ease: 'Sine.easeInOut' });
    this.setupItemDespawn(pickup, glow);
  }

  private spawnBagDrop(x: number, y: number, bag: BagItem): void {
    const pickup = this.pickups.create(x, y, bag.spriteKey) as Phaser.Physics.Arcade.Sprite;
    pickup.setDepth(3);
    pickup.setData('pickupType', 'bag');
    pickup.setData('bagItem', bag);

    const glow = this.add.circle(x, y, 11, RARITY_COLOR_HEX[bag.rarity], 0.35).setDepth(2);
    glow.setStrokeStyle(1, RARITY_COLOR_HEX[bag.rarity], 0.9);
    pickup.setData('glow', glow);
    pickup.once('destroy', () => glow.destroy());

    this.tweens.add({ targets: [pickup, glow], y: y - 5, duration: 800, yoyo: true, repeat: -1, ease: 'Sine.easeInOut' });
    this.setupItemDespawn(pickup, glow);
  }

  private spawnPetDrop(x: number, y: number, pet: PetItem): void {
    const pickup = this.pickups.create(x, y, pet.spriteKey) as Phaser.Physics.Arcade.Sprite;
    pickup.setDepth(3);
    pickup.setData('pickupType', 'pet');
    pickup.setData('petItem', pet);

    const glow = this.add.circle(x, y, 12, RARITY_COLOR_HEX[pet.rarity], 0.4).setDepth(2);
    glow.setStrokeStyle(1, RARITY_COLOR_HEX[pet.rarity], 1);
    pickup.setData('glow', glow);
    pickup.once('destroy', () => glow.destroy());

    this.tweens.add({ targets: [pickup, glow], y: y - 6, duration: 800, yoyo: true, repeat: -1, ease: 'Sine.easeInOut' });
    this.setupItemDespawn(pickup, glow);
  }

  public spawnPetFoodDrop(x: number, y: number, food: PetFoodItem, count: number = 1): void {
    const pickup = this.pickups.create(x, y, food.spriteKey) as Phaser.Physics.Arcade.Sprite;
    pickup.setDepth(3);
    pickup.setData('pickupType', 'petFood');
    pickup.setData('petFoodItem', food);
    pickup.setData('petFoodCount', count);

    const glow = this.add.circle(x, y, 10, RARITY_COLOR_HEX[food.rarity], 0.35).setDepth(2);
    glow.setStrokeStyle(1, RARITY_COLOR_HEX[food.rarity], 0.9);
    pickup.setData('glow', glow);
    pickup.once('destroy', () => glow.destroy());

    this.tweens.add({ targets: [pickup, glow], y: y - 5, duration: 800, yoyo: true, repeat: -1, ease: 'Sine.easeInOut' });
    this.setupItemDespawn(pickup, glow);
  }

  /** Drop an inventory item on the carriage floor as a physical pickup sprite */
  public dropItemOnFloor(item: InventoryItem, x?: number, y?: number): void {
    const dropX = x ?? (this.player ? this.player.x + Phaser.Math.Between(-14, 14) : 200);
    const dropY = y ?? (this.player ? this.player.y + Phaser.Math.Between(-14, 14) : 200);

    switch (item.kind) {
      case 'weapon':
        this.spawnWeaponDrop(dropX, dropY, item.weapon);
        break;
      case 'gear':
        this.spawnEquipmentDrop(dropX, dropY, item.gear.id);
        break;
      case 'rune':
        this.spawnRuneDrop(dropX, dropY, item.rune, item.count ?? 1);
        break;
      case 'bag':
        this.spawnBagDrop(dropX, dropY, item.bag);
        break;
      case 'pet':
        this.spawnPetDrop(dropX, dropY, item.pet);
        break;
      case 'petFood':
        this.spawnPetFoodDrop(dropX, dropY, item.food, item.count);
        break;
    }
  }

  /** Open a chest: always a heal, plus a chance for loot (guaranteed on elite/boss rooms). */
  private openChest(chest: Phaser.Physics.Arcade.Sprite): void {
    const { x, y } = chest;
    chest.destroy();
    this.cameras.main.flash(120, 255, 220, 120);

    this.spawnPickup(x - 14, y + 6, 'health', 25);

    const equippedW = this.runState.data.equippedWeapon;
    const isWeaponLowDurability = !equippedW || (equippedW.durability <= equippedW.maxDurability * 0.5);

    const guaranteed =
      this.runState.isBossCarriage() || this.currentRoom.type === RoomType.ELITE;
    const chestLootChance = isWeaponLowDurability ? 0.95 : 0.6;
    if (guaranteed || this.rng.chance(chestLootChance)) {
      this.spawnRandomLoot(x + 14, y + 6, isWeaponLowDurability);
    }
    this.spawnPickup(x, y + 16, 'xp', 5);
  }

  /** Interactive pickups (E key): chests, weapons, gear, runes, bags, and pets. */
  private handleEquipmentPickups(): void {
    let closestPickup: Phaser.Physics.Arcade.Sprite | null = null;
    let minDistance = 30; // Interact radius
    
    this.pickups.getChildren().forEach(child => {
      const pickup = child as Phaser.Physics.Arcade.Sprite;
      const pType = pickup.getData('pickupType');
      if (!pickup.active || (pType !== 'equipment' && pType !== 'chest' && pType !== 'weapon' && pType !== 'rune' && pType !== 'bag' && pType !== 'pet' && pType !== 'petFood')) return;
      
      const dist = Phaser.Math.Distance.Between(this.player.x, this.player.y, pickup.x, pickup.y);
      if (dist < minDistance) {
        minDistance = dist;
        closestPickup = pickup;
      }
    });

    if (!closestPickup) {
      this.equipPopup.setVisible(false);
      return;
    }

    const pickupRef = closestPickup as Phaser.Physics.Arcade.Sprite;
    const pType = pickupRef.getData('pickupType') as string;
    const pressed = Phaser.Input.Keyboard.JustDown(this.eKey);
    this.equipPopup.setPosition(pickupRef.x, pickupRef.y - 24);
    this.equipPopup.setVisible(true);

    if (pType === 'chest') {
      this.equipPopupText.setText('[Treasure Chest]\nPress E to Open');
      if (pressed) {
        this.equipPopup.setVisible(false);
        this.openChest(pickupRef);
      }
      return;
    }

    let item: InventoryItem;
    let label: string;
    if (pType === 'weapon') {
      const weapon = pickupRef.getData('weaponItem') as WeaponItem;
      item = { kind: 'weapon', weapon };
      label = `[${weapon.rarity}] ${weapon.name}\nDMG ${weapon.stats.damage}  DUR ${weapon.durability}/${weapon.maxDurability}`;
    } else if (pType === 'equipment') {
      const config = (pickupRef.getData('equipmentItem') as EquipmentConfig) || createEquipmentItem(pickupRef.getData('equipmentId') as string);
      item = { kind: 'gear', gear: config };
      const durStr = (config.durability !== undefined && config.maxDurability !== undefined) ? ` [DUR: ${config.durability}/${config.maxDurability}]` : '';
      label = `[${config.name}]${durStr}\n${config.description}`;
    } else if (pType === 'rune') {
      const rune = pickupRef.getData('runeItem') as RuneItem;
      const count = (pickupRef.getData('runeCount') as number) || 1;
      item = { kind: 'rune', rune, count };
      label = `[${rune.rarity}] ${rune.name}${count > 1 ? ` (x${count})` : ''}\n${rune.description}`;
    } else if (pType === 'bag') {
      const bag = pickupRef.getData('bagItem') as BagItem;
      item = { kind: 'bag', bag };
      label = `[${bag.rarity}] ${bag.name}\n${bag.buffDesc}`;
    } else if (pType === 'petFood') {
      const food = pickupRef.getData('petFoodItem') as PetFoodItem;
      const count = (pickupRef.getData('petFoodCount') as number) || 1;
      item = { kind: 'petFood', food, count };
      label = `[${food.rarity}] ${food.name} (x${count})\n${food.description}`;
    } else {
      const pet = pickupRef.getData('petItem') as PetItem;
      item = { kind: 'pet', pet };
      label = `[${pet.rarity}] ${pet.name}\n${pet.description}`;
    }
    this.equipPopupText.setText(`${label}\nPress E to pick up`);

    if (pressed) {
      if (this.runState.addToInventory(item)) {
        this.showFloatingText(this.player.x, this.player.y - 24, 'Added to backpack (B)', '#88ddff');
        pickupRef.destroy();
        this.equipPopup.setVisible(false);
      } else {
        this.showFloatingText(this.player.x, this.player.y - 24, 'Backpack full!', '#ff6644');
      }
    }
  }

  // ============================================================
  //  ACTIVE SKILLS & PET COMPANIONS
  // ============================================================

  private handleWeaponActiveSkill(worldX: number, worldY: number, time: number): void {
    if (this.isPaused || this.isPlayerDead || !this.weaponChosen) return;
    const weapon = this.runState.data.equippedWeapon;
    if (!weapon || weapon.rarity !== 'LEGENDARY' || !weapon.activeSkill) {
      this.showFloatingText(this.player.x, this.player.y - 20, 'Vũ khí chưa có kỹ năng Huyền Thoại!', '#888899');
      return;
    }

    const skill = weapon.activeSkill;
    const cdrMultiplier = this.runState.hasUpgrade('sk_cdr') ? 0.65 : 1.0;
    const effectiveCooldown = (skill.cooldown || 5000) * cdrMultiplier;
    const elapsed = time - this.lastWeaponSkillTime;
    if (elapsed < effectiveCooldown) {
      const cdRemaining = ((effectiveCooldown - elapsed) / 1000).toFixed(1);
      this.showFloatingText(this.player.x, this.player.y - 20, `Vũ khí hồi chiêu: ${cdRemaining}s`, '#ff6644');
      return;
    }

    this.lastWeaponSkillTime = time;
    this.showFloatingText(this.player.x, this.player.y - 28, `[${skill.name.toUpperCase()}!]`, '#ffaa22');

    const baseDmg = Math.max(15, Math.round(this.runState.data.weaponStats.damage * this.runState.data.playerStats.damage));

    switch (skill.id) {
      case 'blade_tempest': {
        const ring = this.add.circle(this.player.x, this.player.y, 80, 0xffcc00, 0.5).setDepth(15);
        this.tweens.add({ targets: ring, scale: 2.2, alpha: 0, duration: 400, onComplete: () => ring.destroy() });
        for (const enemy of this.enemies.getChildren() as Phaser.Physics.Arcade.Sprite[]) {
          if (!enemy.active) continue;
          const dist = Phaser.Math.Distance.Between(this.player.x, this.player.y, enemy.x, enemy.y);
          if (dist <= 130) {
            const angle = Phaser.Math.Angle.Between(this.player.x, this.player.y, enemy.x, enemy.y);
            this.applyDamageToEnemy(enemy, Math.round(baseDmg * 3.0), true, angle, 160);
          }
        }
        break;
      }
      case 'arrow_rain': {
        const aimAngle = Phaser.Math.Angle.Between(this.player.x, this.player.y, worldX, worldY);
        const count = 12;
        const spread = 0.9;
        for (let i = 0; i < count; i++) {
          const angle = aimAngle - spread / 2 + (spread / (count - 1)) * i;
          const arrow = this.projectiles.create(this.player.x, this.player.y, 'projectile_arrow') as Phaser.Physics.Arcade.Sprite;
          arrow.setDepth(8);
          arrow.setRotation(angle);
          arrow.setVelocity(Math.cos(angle) * 550, Math.sin(angle) * 550);
          arrow.setData('damage', Math.round(baseDmg * 1.5));
          arrow.setData('isCrit', true);
          arrow.setData('piercingLeft', 4);
          arrow.setData('knockback', 60);
          arrow.setData('spawnTime', time);
          arrow.setData('lifetime', 1200);
        }
        break;
      }
      case 'meteor_strike': {
        const targetPoint = { x: worldX, y: worldY };
        const shadow = this.add.circle(targetPoint.x, targetPoint.y, 45, 0xff2200, 0.4).setDepth(6);
        this.tweens.add({
          targets: shadow, scale: 2, alpha: 0.9, duration: 350,
          onComplete: () => {
            shadow.destroy();
            const explosion = this.add.circle(targetPoint.x, targetPoint.y, 85, 0xff7700, 0.7).setDepth(15);
            this.tweens.add({ targets: explosion, scale: 1.6, alpha: 0, duration: 400, onComplete: () => explosion.destroy() });
            for (const enemy of this.enemies.getChildren() as Phaser.Physics.Arcade.Sprite[]) {
              if (!enemy.active) continue;
              if (Phaser.Math.Distance.Between(targetPoint.x, targetPoint.y, enemy.x, enemy.y) <= 100) {
                this.applyDamageToEnemy(enemy, Math.round(baseDmg * 3.5), true, 0, 90);
                this.applyStatusEffectToEnemy(enemy, { type: 'BURN', duration: 3500, chance: 1, power: 15 });
                this.applyStatusEffectToEnemy(enemy, { type: 'STUN', duration: 1800, chance: 1, power: 0 });
              }
            }
          }
        });
        break;
      }
      case 'shadow_strike': {
        const aimAngle = Phaser.Math.Angle.Between(this.player.x, this.player.y, worldX, worldY);
        const dashDist = 120;
        const newX = this.player.x + Math.cos(aimAngle) * dashDist;
        const newY = this.player.y + Math.sin(aimAngle) * dashDist;
        const trail = this.add.line(0, 0, this.player.x, this.player.y, newX, newY, 0xaa22ff).setLineWidth(4).setDepth(7);
        this.tweens.add({ targets: trail, alpha: 0, duration: 300, onComplete: () => trail.destroy() });
        this.player.setPosition(newX, newY);
        for (const enemy of this.enemies.getChildren() as Phaser.Physics.Arcade.Sprite[]) {
          if (!enemy.active) continue;
          if (Phaser.Math.Distance.Between(this.player.x, this.player.y, enemy.x, enemy.y) <= 80) {
            this.applyDamageToEnemy(enemy, Math.round(baseDmg * 3.5), true, aimAngle, 80);
            this.applyStatusEffectToEnemy(enemy, { type: 'BLEED', duration: 3000, chance: 1, power: 14 });
          }
        }
        break;
      }
      case 'dragon_thrust': {
        const aimAngle = Phaser.Math.Angle.Between(this.player.x, this.player.y, worldX, worldY);
        const beam = this.add.rectangle(
          this.player.x + Math.cos(aimAngle) * 90,
          this.player.y + Math.sin(aimAngle) * 90,
          180, 28, 0xffaa00, 0.7
        ).setRotation(aimAngle).setDepth(15);
        this.tweens.add({ targets: beam, scaleY: 2, alpha: 0, duration: 350, onComplete: () => beam.destroy() });
        for (const enemy of this.enemies.getChildren() as Phaser.Physics.Arcade.Sprite[]) {
          if (!enemy.active) continue;
          if (Phaser.Math.Distance.Between(this.player.x, this.player.y, enemy.x, enemy.y) <= 170) {
            this.applyDamageToEnemy(enemy, Math.round(baseDmg * 3.2), true, aimAngle, 140);
          }
        }
        break;
      }
      case 'earthquake_slam': {
        const shockwave = this.add.circle(this.player.x, this.player.y, 90, 0x887755, 0.7).setDepth(15);
        this.tweens.add({ targets: shockwave, scale: 2.2, alpha: 0, duration: 450, onComplete: () => shockwave.destroy() });
        for (const enemy of this.enemies.getChildren() as Phaser.Physics.Arcade.Sprite[]) {
          if (!enemy.active) continue;
          if (Phaser.Math.Distance.Between(this.player.x, this.player.y, enemy.x, enemy.y) <= 140) {
            this.applyDamageToEnemy(enemy, Math.round(baseDmg * 2.8), true, 0, 160);
            this.applyStatusEffectToEnemy(enemy, { type: 'STUN', duration: 2500, chance: 1, power: 0 });
          }
        }
        break;
      }
      case 'piercing_ballista': {
        const aimAngle = Phaser.Math.Angle.Between(this.player.x, this.player.y, worldX, worldY);
        const bolt = this.projectiles.create(this.player.x, this.player.y, 'projectile_arrow') as Phaser.Physics.Arcade.Sprite;
        bolt.setScale(2.5);
        bolt.setDepth(9);
        bolt.setRotation(aimAngle);
        bolt.setVelocity(Math.cos(aimAngle) * 650, Math.sin(aimAngle) * 650);
        bolt.setData('damage', Math.round(baseDmg * 4.0));
        bolt.setData('isCrit', true);
        bolt.setData('piercingLeft', 99);
        bolt.setData('knockback', 180);
        bolt.setData('spawnTime', time);
        bolt.setData('lifetime', 1500);
        break;
      }
      case 'chain_lightning': {
        const enemies = (this.enemies.getChildren() as Phaser.Physics.Arcade.Sprite[])
          .filter(e => e.active)
          .sort((a, b) => Phaser.Math.Distance.Between(this.player.x, this.player.y, a.x, a.y) - Phaser.Math.Distance.Between(this.player.x, this.player.y, b.x, b.y))
          .slice(0, 8);
        for (const enemy of enemies) {
          const boltAnim = this.add.line(0, 0, this.player.x, this.player.y, enemy.x, enemy.y, 0x44eeff).setLineWidth(3).setDepth(15);
          this.tweens.add({ targets: boltAnim, alpha: 0, duration: 250, onComplete: () => boltAnim.destroy() });
          this.applyDamageToEnemy(enemy, Math.round(baseDmg * 2.6), true, 0, 50);
          this.applyStatusEffectToEnemy(enemy, { type: 'STUN', duration: 800, chance: 1, power: 0 });
        }
        break;
      }
      case 'reapers_harvest': {
        const reap = this.add.circle(this.player.x, this.player.y, 95, 0x9900ff, 0.5).setDepth(15);
        this.tweens.add({ targets: reap, scale: 2.0, alpha: 0, duration: 400, onComplete: () => reap.destroy() });
        this.runState.heal(25);
        for (const enemy of this.enemies.getChildren() as Phaser.Physics.Arcade.Sprite[]) {
          if (!enemy.active) continue;
          if (Phaser.Math.Distance.Between(this.player.x, this.player.y, enemy.x, enemy.y) <= 130) {
            const hp = enemy.getData('hp') as number;
            const maxHp = (enemy.getData('maxHp') as number) || 1;
            const lethal = (hp / maxHp) <= 0.20;
            const dmg = lethal ? hp + 100 : Math.round(baseDmg * 3.0);
            this.applyDamageToEnemy(enemy, dmg, true, 0, 80);
          }
        }
        break;
      }
      case 'inferno_lash':
      default: {
        const aimAngle = Phaser.Math.Angle.Between(this.player.x, this.player.y, worldX, worldY);
        const wave = this.add.circle(
          this.player.x + Math.cos(aimAngle) * 50,
          this.player.y + Math.sin(aimAngle) * 50,
          65, 0xff3300, 0.6
        ).setDepth(15);
        this.tweens.add({ targets: wave, scale: 2.0, alpha: 0, duration: 350, onComplete: () => wave.destroy() });
        for (const enemy of this.enemies.getChildren() as Phaser.Physics.Arcade.Sprite[]) {
          if (!enemy.active) continue;
          if (Phaser.Math.Distance.Between(this.player.x, this.player.y, enemy.x, enemy.y) <= 120) {
            this.applyDamageToEnemy(enemy, Math.round(baseDmg * 2.5), true, aimAngle, -60);
            this.applyStatusEffectToEnemy(enemy, { type: 'BURN', duration: 4000, chance: 1, power: 12 });
          }
        }
        break;
      }
    }
  }

  private handleGearActiveSkill(slot: EquipmentSlot, keyNum: number, time: number): void {
    if (this.isPaused || this.isPlayerDead) return;
    const gear = this.runState.data.equippedGear[slot];
    if (!gear || gear.rarity !== 'LEGENDARY' || !gear.activeSkill) {
      this.showFloatingText(this.player.x, this.player.y - 20, `[Phím ${keyNum}]: Chưa có trang bị Huyền Thoại!`, '#888899');
      return;
    }

    const skill = gear.activeSkill;
    const lastTime = this.gearSkillCooldowns[slot] || 0;
    const cdr = this.runState.hasUpgrade('sk_cdr') ? 0.65 : 1.0;
    const cd = skill.cooldown * cdr;
    if (time - lastTime < cd) {
      const rem = ((cd - (time - lastTime)) / 1000).toFixed(1);
      this.showFloatingText(this.player.x, this.player.y - 20, `[Phím ${keyNum}] ${skill.name} hồi chiêu: ${rem}s`, '#ff6644');
      return;
    }

    this.gearSkillCooldowns[slot] = time;
    this.showFloatingText(this.player.x, this.player.y - 28, `[${skill.name.toUpperCase()}!]`, '#ffea44');

    if (skill.id === 'celestial_heal') {
      const healAmount = this.runState.hasUpgrade('sk_potion_buff') ? 80 : 40;
      this.runState.heal(healAmount);
      const ring = this.add.circle(this.player.x, this.player.y, 45, 0xffee66, 0.4).setDepth(12);
      this.tweens.add({ targets: ring, scale: 2, alpha: 0, duration: 400, onComplete: () => ring.destroy() });
    } else if (skill.id === 'aegis_shield') {
      this.isInvulnerable = true;
      this.player.setTint(0xffee33);
      this.time.delayedCall(skill.duration || 3500, () => {
        this.isInvulnerable = false;
        if (this.player.active) this.player.clearTint();
      });
    } else if (skill.id === 'volcanic_dash') {
      const angle = this.isMoving && this.player.body ? this.player.body.velocity.angle() : 0;
      this.player.x += Math.cos(angle) * 75;
      this.player.y += Math.sin(angle) * 75;
      const erupt = this.add.circle(this.player.x, this.player.y, 55, 0xff4400, 0.5).setDepth(8);
      this.tweens.add({ targets: erupt, scale: 1.8, alpha: 0, duration: 450, onComplete: () => erupt.destroy() });
      
      const enemies = [...this.enemies.getChildren()] as Phaser.Physics.Arcade.Sprite[];
      for (const enemy of enemies) {
        if (!enemy.active) continue;
        if (Phaser.Math.Distance.Between(this.player.x, this.player.y, enemy.x, enemy.y) <= 70) {
          this.applyDamageToEnemy(enemy, 50, true, angle, 70);
          this.applyStatusEffectToEnemy(enemy, { type: 'BURN', duration: 3500, chance: 1, power: 14 });
        }
      }
    } else if (skill.id === 'demon_frenzy') {
      this.runState.data.playerStats.damage *= 1.8;
      this.runState.data.playerStats.speed += 40;
      this.player.setTint(0xff2222);
      this.time.delayedCall(skill.duration || 6000, () => {
        this.runState.recalculateStats();
        if (this.player.active) this.player.clearTint();
      });
    } else if (skill.id === 'blood_rush') {
      this.runState.data.playerStats.attackSpeed *= 1.5;
      this.runState.data.playerStats.lifeSteal += 0.25;
      this.player.setTint(0xff44aa);
      this.time.delayedCall(skill.duration || 5000, () => {
        this.runState.recalculateStats();
        if (this.player.active) this.player.clearTint();
      });
    }
  }

  private handleActiveSkill(time: number): void {
    if (this.isPaused || this.isPlayerDead) return;
    const pressed = (this.spaceKey && Phaser.Input.Keyboard.JustDown(this.spaceKey)) ||
                    (this.qKey && Phaser.Input.Keyboard.JustDown(this.qKey));
    if (!pressed) return;

    // Trigger first available gear active skill (Keys 1-4)
    const slots = [EquipmentSlot.HEAD, EquipmentSlot.CHEST, EquipmentSlot.BOOTS, EquipmentSlot.ACCESSORY];
    for (let i = 0; i < slots.length; i++) {
      const g = this.runState.data.equippedGear[slots[i]];
      if (g && g.rarity === 'LEGENDARY' && g.activeSkill) {
        this.handleGearActiveSkill(slots[i], i + 1, time);
        return;
      }
    }

    // Otherwise if legendary weapon equipped, trigger weapon skill
    const w = this.runState.data.equippedWeapon;
    if (w && w.rarity === 'LEGENDARY' && w.activeSkill) {
      this.handleWeaponActiveSkill(this.player.x + 50, this.player.y, time);
      return;
    }

    this.showFloatingText(this.player.x, this.player.y - 20, 'Chưa trang bị kỹ năng Huyền Thoại!', '#888899');
  }

  private updatePetCompanion(time: number): void {
    const equippedPets = this.runState.equippedPets;
    const offsets = [
      { x: -18, y: -14 },
      { x: 18, y: -14 },
      { x: 0, y: 18 },
    ];

    for (let slot = 0; slot < 3; slot++) {
      const petItem = equippedPets[slot];
      const existingSprite = this.petCompanions.get(slot);

      if (!petItem) {
        if (existingSprite) {
          existingSprite.destroy();
          this.petCompanions.delete(slot);
        }
        continue;
      }

      let sprite = existingSprite;
      if (!sprite || !sprite.active || sprite.texture.key !== petItem.spriteKey) {
        if (sprite) sprite.destroy();
        sprite = this.physics.add.sprite(
          this.player.x + offsets[slot].x,
          this.player.y + offsets[slot].y,
          petItem.spriteKey
        );
        sprite.setDepth(9);
        (sprite.body as Phaser.Physics.Arcade.Body).setAllowGravity(false);
        this.petCompanions.set(slot, sprite);
      }

      const targetX = this.player.x + offsets[slot].x;
      const targetY = this.player.y + offsets[slot].y;
      sprite.x = Phaser.Math.Linear(sprite.x, targetX, 0.1);
      sprite.y = Phaser.Math.Linear(sprite.y, targetY, 0.1);

      const buffs = petItem.buffs || { damageMul: 1.0, cooldownMul: 1.0, rangeBonus: 0, critBonus: 0 };
      const cd = Math.max(700, Math.round(2200 * buffs.cooldownMul));

      if (time - (this.lastPetActionTimes[slot] || 0) > cd) {
        this.lastPetActionTimes[slot] = time;
        const nearest = this.findNearestEnemy();

        if ((petItem.role === 'RANGED' || petItem.petType === 'BABY_DRAGON') && nearest) {
          // Projectile Attacker: Launches explosive homing fireball
          const a = Phaser.Math.Angle.Between(sprite.x, sprite.y, nearest.x, nearest.y);
          const fb = this.projectiles.create(sprite.x, sprite.y, 'projectile_dragon_fire') as Phaser.Physics.Arcade.Sprite;
          fb.setDepth(8);
          fb.setVelocity(Math.cos(a) * 230, Math.sin(a) * 230);
          fb.setData('damage', Math.round(25 * buffs.damageMul));
          fb.setData('isCrit', true);
          fb.setData('piercingLeft', 1);
          fb.setData('knockback', 35);
          fb.setData('splashRadius', 30 + buffs.rangeBonus);
          fb.setData('spawnTime', time);
          fb.setData('lifetime', 1200);
          this.showFloatingText(sprite.x, sprite.y - 10, 'DRAGON FIRE!', '#ffaa22');
        } else if (petItem.role === 'BUFF' || petItem.petType === 'GHOST_WISP') {
          // Buff Player: restores HP and gives speed & damage
          const healVal = Math.round(5 * buffs.damageMul);
          this.runState.heal(healVal);
          this.runState.data.playerStats.speed += Math.round(30 * buffs.damageMul);
          this.runState.data.playerStats.damage *= (1 + 0.2 * buffs.damageMul);
          this.showFloatingText(this.player.x, this.player.y - 16, `+${healVal} HP & Buff!`, '#66e0ff');
          this.player.setTint(0x66e0ff);
          this.time.delayedCall(2200, () => {
            this.runState.recalculateStats();
            if (this.player.active) this.player.clearTint();
          });
        } else if ((petItem.role === 'BRAWLER' || petItem.petType === 'SKELETON_HOUND') && nearest) {
          // Melee Brawler: lunges and bites melee enemies, inflicting knockback and stun
          const maxDist = 130 + buffs.rangeBonus;
          const dist = Phaser.Math.Distance.Between(sprite.x, sprite.y, nearest.x, nearest.y);
          if (dist < maxDist) {
            const lungeAngle = Phaser.Math.Angle.Between(sprite.x, sprite.y, nearest.x, nearest.y);
            this.applyDamageToEnemy(nearest, Math.round(30 * buffs.damageMul), true, lungeAngle, 70);
            nearest.setData('status_stun', { until: time + 1000 });
            this.showFloatingText(nearest.x, nearest.y - 12, 'BITE & STUN!', '#ffffff');
          }
        }
      }

      if (petItem.role === 'DEBUFF' || petItem.petType === 'SLIME_BUDDY') {
        // Debuff Aura: slows enemies and marks them vulnerable (+35% damage taken)
        const auraDist = 85 + buffs.rangeBonus;
        this.enemies.getChildren().forEach(child => {
          const e = child as Phaser.Physics.Arcade.Sprite;
          if (!e.active) return;
          const dist = Phaser.Math.Distance.Between(this.player.x, this.player.y, e.x, e.y);
          if (dist < auraDist) {
            e.setData('status_freeze', { until: time + 600 });
            e.setData('vulnerable', { until: time + 1200 });
            const lastAcid = e.getData('lastAcidTick') || 0;
            if (time - lastAcid > 600) {
              e.setData('lastAcidTick', time);
              this.applyDamageToEnemy(e, Math.round(3 * buffs.damageMul), false, 0, 0);
            }
          }
        });
      }
    }
  }

  // ============================================================
  //  ENEMY HP BARS
  // ============================================================

  private updateEnemyHealthBars(): void {
    for (const [enemy, hpBar] of this.enemyHealthBars.entries()) {
      if (!enemy.active) {
        hpBar.destroy();
        this.enemyHealthBars.delete(enemy);
      } else {
        const hp = enemy.getData('hp') as number;
        const maxHp = enemy.getData('maxHp') as number;
        hpBar.update(hp, maxHp);
      }
    }
  }

  // ============================================================
  //  ROOM CLEAR & TRANSITION
  // ============================================================

  private onRoomCleared(): void {
    this.roomCleared = true;

    // Reward chest: guaranteed on boss/elite carriages, otherwise 35% chance
    const rewardRoom =
      this.runState.isBossCarriage() || this.currentRoom.type === RoomType.ELITE;
    if (rewardRoom || this.rng.chance(0.35)) {
      this.spawnChest(this.player.x, Math.max(this.player.y - 48, ROOM_TILE_SIZE * 3));
    }

    // Unlock door
    this.doorSprites.forEach(d => {
      d.setTexture('door_open');
      // Remove from walls group so player can pass
      this.walls.remove(d, true, true);
    });
    this.doorSprites = [];

    // Room cleared text
    const clearedText = this.add.text(
      this.player.x, this.player.y - 40,
      'ROOM CLEARED!',
      {
        fontFamily: 'monospace',
        fontSize: '10px',
        color: '#44ff88',
        fontStyle: 'bold',
      }
    ).setOrigin(0.5).setDepth(20);

    this.tweens.add({
      targets: clearedText,
      y: clearedText.y - 20,
      alpha: 0,
      duration: 1500,
      onComplete: () => clearedText.destroy(),
    });

    // Enable exit collision
    if (this.exitCollider) {
      this.exitCollider.destroy();
      this.exitCollider = null;
    }
    this.exitCollider = this.physics.add.overlap(
      this.player,
      this.exitZone,
      this.onReachExit as Phaser.Types.Physics.Arcade.ArcadePhysicsCallback,
      undefined,
      this
    );
  }

  private onReachExit(): void {
    if (!this.roomCleared || this.isTransitioningCarriage) return;
    this.isTransitioningCarriage = true;

    if (this.exitCollider) {
      this.exitCollider.destroy();
      this.exitCollider = null;
    }

    // Advance to next carriage
    this.runState.advanceCarriage();

    if (DEBUG_MODE) {
      console.log(`[IDR] Entering carriage ${this.runState.data.currentCarriage}`);
    }

    // Flash UI
    const uiScene = this.scene.get('UIScene') as any;
    if (uiScene && uiScene.flashNewCarriage) uiScene.flashNewCarriage();

    // Rebuild room
    this.cleanupRoom();
    this.buildRoom();

    // Reposition player at entry
    const entry = this.currentRoom.entryPoint;
    this.player.setPosition(
      entry.x * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2,
      entry.y * ROOM_TILE_SIZE + ROOM_TILE_SIZE / 2
    );
    this.player.setVelocity(0, 0);

    // Spawn new enemies
    this.spawnEnemies();

    this.time.delayedCall(400, () => {
      this.isTransitioningCarriage = false;
    });
  }

  private cleanupRoom(): void {
    // Destroy all enemies, projectiles, pickups
    this.enemies.clear(true, true);
    this.projectiles.clear(true, true);
    if (this.enemyProjectiles) this.enemyProjectiles.clear(true, true);
    this.pickups.clear(true, true);
    this.destructibleObstacles.clear(true, true);
    this.indestructibleObstacles.clear(true, true);
    this.isWaveSpawning = false;
    this.enemiesAlive = 0;
    this.roomCleared = false;
    
    // Clear enemy HP bars
    for (const hpBar of this.enemyHealthBars.values()) {
      hpBar.destroy();
    }
    this.enemyHealthBars.clear();

    // Remove all floor tiles and decorations (everything at depth 0-1)
    this.children.getAll().forEach(child => {
      const go = child as Phaser.GameObjects.GameObject & { depth?: number };
      if (
        go.depth !== undefined &&
        go.depth <= 1 &&
        go !== this.player
      ) {
        go.destroy();
      }
    });
  }

  // ============================================================
  //  LEVEL-UP FLOW (MILESTONE BUFFS EVERY 5 LEVELS)
  // ============================================================

  private showLevelUpScreen(): void {
    if (this.pendingLevelUps <= 0 || this.scene.isActive('UpgradeScene')) return;

    this.isLevelingUp = true;
    this.player.setVelocity(0, 0);

    const isMilestone = (this.runState.data.level % 5 === 0);
    const choices = isMilestone
      ? UpgradeSystem.selectMilestoneBuffs(this.rng, this.runState)
      : UpgradeSystem.selectUpgrades(this.rng, this.runState);

    if (choices.length === 0) {
      this.pendingLevelUps = 0;
      this.isLevelingUp = false;
      return;
    }

    // Pause the physics and run scene
    this.physics.pause();
    this.scene.pause('RunScene');
    this.scene.launch('UpgradeScene', {
      isMilestone,
      level: this.runState.data.level,
      choices: choices.map(c => ({
        id: c.id,
        name: c.name,
        description: c.description,
        rarity: c.rarity,
        effectType: c.effectType,
        effectValue: c.effectValue,
      })),
    });
  }

  public processUpgradeChoice(data: {
    id: string;
    effectType: string;
    effectValue: number;
  }): { hasMore: boolean; isMilestone: boolean; level: number; choices: any[] } {
    this.runState.applyUpgrade(data.id, data.effectType, data.effectValue);
    this.pendingLevelUps = Math.max(0, this.pendingLevelUps - 1);

    if (DEBUG_MODE) {
      console.log(`[IDR] Upgrade applied: ${data.id}, pending: ${this.pendingLevelUps}`, this.runState.data.playerStats);
    }

    if (this.pendingLevelUps > 0) {
      const isMilestone = (this.runState.data.level % 5 === 0);
      const choices = isMilestone
        ? UpgradeSystem.selectMilestoneBuffs(this.rng, this.runState)
        : UpgradeSystem.selectUpgrades(this.rng, this.runState);

      if (choices.length > 0) {
        return {
          hasMore: true,
          isMilestone,
          level: this.runState.data.level,
          choices: choices.map(c => ({
            id: c.id,
            name: c.name,
            description: c.description,
            rarity: c.rarity,
            effectType: c.effectType,
            effectValue: c.effectValue,
          })),
        };
      }
    }

    // All pending level-ups consumed: resume physics and game loop
    this.pendingLevelUps = 0;
    this.isLevelingUp = false;
    this.physics.resume();
    this.scene.resume('RunScene');
    return { hasMore: false, isMilestone: false, level: this.runState.data.level, choices: [] };
  }

  public onUpgradeSelected(data: {
    id: string;
    effectType: string;
    effectValue: number;
  }): void {
    this.processUpgradeChoice(data);
  }

  // ============================================================
  //  PAUSE
  // ============================================================

  private togglePause(): void {
    if (this.isPaused) {
      this.isPaused = false;
      this.physics.resume();
      this.pauseOverlay?.destroy();
      this.pauseText?.destroy();
      this.pauseOverlay = null;
      this.pauseText = null;
    } else {
      this.isPaused = true;
      this.physics.pause();
      this.player.setVelocity(0, 0);

      this.pauseOverlay = this.add.rectangle(
        this.cameras.main.scrollX + GAME_WIDTH / 4,
        this.cameras.main.scrollY + GAME_HEIGHT / 4,
        GAME_WIDTH,
        GAME_HEIGHT,
        0x000000,
        0.6
      ).setDepth(200);

      this.pauseText = this.add.text(
        this.cameras.main.scrollX + GAME_WIDTH / 4,
        this.cameras.main.scrollY + GAME_HEIGHT / 4,
        'PAUSED\n\nPress ESC to resume',
        {
          fontFamily: 'monospace',
          fontSize: '16px',
          color: '#cccccc',
          align: 'center',
        }
      ).setOrigin(0.5).setDepth(201);
    }
  }

  // ============================================================
  //  HUD
  // ============================================================

  private createHUD(): void {
    const cam = this.cameras.main;
    // Debug text
    if (DEBUG_MODE) {
      this.debugText = this.add.text(10, GAME_HEIGHT / cam.zoom - 30, '', {
        fontFamily: 'monospace',
        fontSize: '8px',
        color: '#666666',
      }).setDepth(100);
    } else {
      this.debugText = null;
    }
  }

  private updateHUD(): void {
    const stats = this.runState.data.playerStats;
    const data = this.runState.data;
    const cam = this.cameras.main;

    // Update floating HP
    this.playerHpText.setText(`${Math.ceil(stats.currentHp)}/${Math.ceil(stats.maxHp)}`);
    this.playerHpText.setPosition(this.player.x, this.player.y + 12);

    // Call UIScene update
    const uiScene = this.scene.get('UIScene') as any;
    if (uiScene && uiScene.updateHUD) {
      const isBoss = this.runState.isBossCarriage();
      const isElite = this.currentRoom.type === RoomType.ELITE;
      
      let bossHp: number | undefined;
      let bossMaxHp: number | undefined;
      let bossName: string | undefined;
      
      if (isBoss) {
        // Find the boss enemy
        const bossEnemy = this.enemies.getChildren().find(e => {
          const cfg = (e as Phaser.Physics.Arcade.Sprite).getData('config') as EnemyConfig;
          return cfg && BOSS_TYPES.includes(cfg.type);
        }) as Phaser.Physics.Arcade.Sprite;
        
        if (bossEnemy && bossEnemy.active) {
          bossHp = bossEnemy.getData('hp');
          bossMaxHp = bossEnemy.getData('maxHp');
          bossName = (bossEnemy.getData('config') as EnemyConfig).name;
        }
      }
      
      uiScene.updateHUD(
        data,
        stats,
        this.enemiesAlive,
        this.totalEnemiesInRoom,
        this.roomCleared,
        isBoss,
        isElite,
        bossHp,
        bossMaxHp,
        bossName,
        this.currentWave,
        this.totalWaves
      );
    }

    if (this.debugText) {
      this.debugText.setPosition(cam.scrollX + 10, cam.scrollY + GAME_HEIGHT / cam.zoom - 30);
    }

    // Debug overlay
    if (this.debugText && DEBUG_MODE) {
      this.debugText.setText(
        `FPS:${Math.round(this.game.loop.actualFps)} ` +
        `E:${this.enemiesAlive}/${this.totalEnemiesInRoom} ` +
        `P:${this.projectiles.getLength()} ` +
        `Lv:${data.level} ` +
        `Seed:${data.seed}`
      );
    }
  }

  // ============================================================
  //  CLEANUP
  // ============================================================

  shutdown(): void {
    this.isLevelingUp = false;
    this.pendingLevelUps = 0;
    this.events.off('upgrade-selected', this.onUpgradeSelected, this);
    this.events.off('weapon-selected', this.onWeaponSelected, this);
    this.scene.stop('WeaponSelectScene');
    this.scene.stop('UpgradeScene');
    this.scene.stop('InventoryScene');
    
    // Cleanup UI
    if (this.playerHpText) this.playerHpText.destroy();
    if (this.damageNumbers) this.damageNumbers.destroy();
    
    // Stop UIScene
    this.scene.stop('UIScene');
    
    for (const sprite of this.petCompanions.values()) {
      sprite.destroy();
    }
    this.petCompanions.clear();
    if (this.exitCollider) {
      this.exitCollider.destroy();
      this.exitCollider = null;
    }

    for (const hpBar of this.enemyHealthBars.values()) {
      hpBar.destroy();
    }
    this.enemyHealthBars.clear();
  }
}
