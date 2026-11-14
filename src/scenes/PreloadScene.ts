import * as Phaser from 'phaser';
import { GAME_WIDTH, GAME_HEIGHT } from '../game/GameConstants';

/**
 * PreloadScene — loads all game assets and shows a loading bar.
 * For MVP, we generate placeholder textures programmatically
 * so the game is immediately playable without external art files.
 */
export class PreloadScene extends Phaser.Scene {
  constructor() {
    super({ key: 'PreloadScene' });
  }

  preload(): void {
    // === Loading bar ===
    const barWidth = 320;
    const barHeight = 20;
    const barX = (GAME_WIDTH - barWidth) / 2;
    const barY = GAME_HEIGHT / 2;

    const progressBox = this.add.rectangle(
      GAME_WIDTH / 2, barY, barWidth + 4, barHeight + 4, 0x333333
    );
    const progressBar = this.add.rectangle(
      barX + 2, barY, 0, barHeight, 0x44aacc
    );
    progressBar.setOrigin(0, 0.5);

    const loadingText = this.add.text(GAME_WIDTH / 2, barY - 30, 'Loading...', {
      fontFamily: 'monospace',
      fontSize: '14px',
      color: '#cccccc',
    }).setOrigin(0.5);

    this.load.on('progress', (value: number) => {
      progressBar.width = barWidth * value;
    });

    this.load.on('complete', () => {
      progressBox.destroy();
      progressBar.destroy();
      loadingText.destroy();
    });

    // === Generate placeholder textures ===
    this.generatePlaceholderTextures();
  }

  create(): void {
    this.scene.start('MenuScene');
  }

  private generatePlaceholderTextures(): void {
    // Player (24x24 blue-cyan character)
    this.createColoredRect('player', 24, 24, 0x44aacc, 0x225566);

    // Enemies
    this.createColoredRect('enemy_crawler', 20, 20, 0xcc4444, 0x662222);
    this.createColoredRect('enemy_dart_beetle', 18, 18, 0xccaa44, 0x665522);
    this.createColoredRect('enemy_charger', 22, 22, 0xcc6644, 0x663322);
    this.createColoredRect('enemy_wisp', 16, 16, 0xaaccee, 0x556677);
    this.createColoredRect('enemy_guard', 26, 26, 0x888888, 0x444444);
    // Minions
    this.createColoredRect('enemy_mini_slime', 16, 16, 0x44cc66, 0x228833);
    this.createColoredRect('enemy_skeleton', 16, 24, 0xdddddd, 0x888888);
    this.createColoredRect('enemy_bat', 16, 12, 0x444444, 0x222222);
    this.createColoredRect('enemy_spider', 18, 14, 0x331133, 0x110011);
    this.createColoredRect('enemy_mini_golem', 24, 24, 0x777766, 0x444433);
    this.createColoredRect('enemy_ghost', 16, 20, 0xaaaadd, 0x555577);
    this.createColoredRect('enemy_fire_wisp', 12, 12, 0xff6600, 0xcc2200);
    this.createColoredRect('enemy_sapling', 14, 20, 0x448822, 0x224411);
    this.createColoredRect('enemy_little_mimic', 16, 16, 0xccaa00, 0x886600);
    this.createColoredRect('enemy_crystal_shard', 12, 16, 0x44ffff, 0x118888);
    this.createColoredRect('enemy_shadow_clone', 20, 24, 0x222222, 0x000000);
    this.createColoredRect('enemy_void_spawn', 16, 16, 0x440088, 0x220044);

    this.createColoredRect('boss_slime_king', 48, 48, 0x44cc66, 0x228833);
    this.createColoredRect('boss_goblin_king', 40, 40, 0xccaa44, 0x885522);
    this.createColoredRect('boss_necromancer', 36, 44, 0x8844cc, 0x441188);
    this.createColoredRect('boss_vampire_lord', 32, 40, 0x990000, 0x440000);
    this.createColoredRect('boss_spider_queen', 48, 32, 0x663366, 0x331133);
    this.createColoredRect('boss_golem', 56, 56, 0x888877, 0x444433);
    this.createColoredRect('boss_phantom_knight', 36, 44, 0xaaaadd, 0x555577);
    this.createColoredRect('boss_dragon_whelp', 44, 44, 0xdd4433, 0x882211);
    this.createColoredRect('boss_corrupt_treant', 48, 64, 0x556633, 0x223311);
    this.createColoredRect('boss_mimic_king', 32, 32, 0xffcc00, 0x996600);
    this.createColoredRect('boss_crystal_behemoth', 50, 50, 0x44ffff, 0x118888);
    this.createColoredRect('boss_shadow_assassin', 24, 32, 0x222222, 0x000000);
    this.createColoredRect('boss_void_cultist', 32, 40, 0x330066, 0x110022);

    // Projectiles
    this.createColoredRect('projectile_pulse', 8, 8, 0x44ddff, 0x2288aa);
    this.createColoredRect('projectile_enemy', 6, 6, 0xff6644, 0xaa3322);

    // Pickups
    this.createColoredRect('pickup_xp', 8, 8, 0x44ff88, 0x228844);
    this.createColoredRect('pickup_health', 10, 10, 0xff4466, 0xaa2233);
    this.createColoredRect('chest', 16, 12, 0xddaa33, 0x8a5a14);

    // Weapon icons (tinted by rarity in-game) and weapon projectiles
    this.createColoredRect('icon_sword', 6, 16, 0xdddddd, 0x888888);
    this.createColoredRect('icon_bow', 10, 16, 0xcc9966, 0x7a5530);
    this.createColoredRect('icon_staff', 6, 16, 0xaa77ff, 0x5522aa);
    this.createColoredRect('icon_dagger', 6, 12, 0xaabbcc, 0x556677);
    this.createColoredRect('icon_spear', 4, 20, 0xddccaa, 0x887755);
    this.createColoredRect('icon_hammer', 12, 16, 0x8899aa, 0x445566);
    this.createColoredRect('icon_crossbow', 14, 14, 0x8b5a2b, 0x4a2a10);
    this.createColoredRect('icon_tome', 12, 14, 0x6644aa, 0x331166);
    this.createColoredRect('icon_scythe', 14, 18, 0x333344, 0x111122);
    this.createColoredRect('icon_whip', 14, 10, 0xaa3322, 0x551111);

    this.createColoredRect('projectile_arrow', 12, 3, 0xeeddaa, 0x886644);
    this.createColoredRect('projectile_orb', 9, 9, 0xcc88ff, 0x6622aa);
    this.createColoredRect('projectile_dagger', 8, 3, 0xeeffff, 0x88aacc);
    this.createColoredRect('projectile_spear', 20, 3, 0xffeedd, 0xaa8866);
    this.createColoredRect('projectile_hammer', 14, 14, 0x99aacc, 0x446688);
    this.createColoredRect('projectile_bolt', 14, 4, 0xffddaa, 0xaa6622);
    this.createColoredRect('projectile_tome', 10, 10, 0x9955ff, 0x4411aa);
    this.createColoredRect('projectile_scythe', 16, 10, 0xaa44ff, 0x551188);
    this.createColoredRect('projectile_whip', 18, 6, 0xff5533, 0xaa1100);
    this.createColoredRect('projectile_dragon_fire', 10, 10, 0xff7722, 0xcc2200);
    
    // Equipment
    this.createColoredRect('equip_cloth_hood', 12, 12, 0x888877, 0x555544);
    this.createColoredRect('equip_iron_helm', 12, 12, 0xaaaaaa, 0x666666);
    this.createColoredRect('equip_future_glasses', 12, 12, 0x88ccff, 0x4488cc);
    this.createColoredRect('equip_crystal_crown', 12, 12, 0xffaaff, 0xaa44aa);
    this.createColoredRect('equip_crown_of_light', 14, 14, 0xffea70, 0xbfa010);
    this.createColoredRect('equip_demon_crown', 12, 12, 0xff2222, 0x880000);

    this.createColoredRect('equip_leather_vest', 14, 14, 0x7c4e28, 0x4a2a10);
    this.createColoredRect('equip_scarab_shell', 14, 14, 0x448822, 0x224411);
    this.createColoredRect('equip_chainmail', 14, 14, 0x8899aa, 0x445566);
    this.createColoredRect('equip_dragon_scale', 14, 14, 0xcc3322, 0x771111);
    this.createColoredRect('equip_knights_mantle', 14, 14, 0xcccccc, 0x888888);

    this.createColoredRect('equip_worn_boots', 12, 12, 0x554433, 0x332211);
    this.createColoredRect('equip_traveler_boots', 12, 12, 0x776655, 0x443322);
    this.createColoredRect('equip_wind_boots', 12, 12, 0xaaffaa, 0x55aa55);
    this.createColoredRect('equip_phantom_treads', 12, 12, 0x7755aa, 0x442266);
    this.createColoredRect('equip_magma_boots', 12, 12, 0xff6600, 0x882200);

    this.createColoredRect('equip_copper_ring', 10, 10, 0xcc7744, 0x773311);
    this.createColoredRect('equip_wooden_amulet', 10, 10, 0x88aa44, 0x446622);
    this.createColoredRect('equip_energy_amulet', 10, 10, 0xffff44, 0xaaaa22);
    this.createColoredRect('equip_shadow_ring', 10, 10, 0x443355, 0x221133);
    this.createColoredRect('equip_berserker_ring', 10, 10, 0xcc2244, 0x661122);

    // Replaceable Bags
    this.createColoredRect('icon_bag_pouch', 14, 14, 0x887755, 0x443322);
    this.createColoredRect('icon_bag_adventurer', 16, 16, 0x558855, 0x224422);
    this.createColoredRect('icon_bag_quiver', 16, 16, 0x4477aa, 0x224466);
    this.createColoredRect('icon_bag_ironclad', 16, 16, 0x8866aa, 0x442266);
    this.createColoredRect('icon_bag_void', 16, 16, 0xaa33aa, 0x551155);

    // Runes
    this.createColoredRect('rune_ruby', 10, 10, 0xff3344, 0xaa1122);
    this.createColoredRect('rune_sapphire', 10, 10, 0x3399ff, 0x1144aa);
    this.createColoredRect('rune_emerald', 10, 10, 0x33dd66, 0x117733);
    this.createColoredRect('rune_topaz', 10, 10, 0xffcc33, 0xaa7711);
    this.createColoredRect('rune_amethyst', 10, 10, 0xbb44ee, 0x6611aa);
    this.createColoredRect('rune_diamond', 10, 10, 0x77ffff, 0x2299aa);

    // Pets
    this.createColoredRect('pet_baby_dragon', 16, 16, 0xff5522, 0xaa2200);
    this.createColoredRect('pet_ghost_wisp', 14, 14, 0x66e0ff, 0x2288cc);
    this.createColoredRect('pet_slime_buddy', 14, 14, 0x55dd55, 0x228822);
    this.createColoredRect('pet_skeleton_hound', 18, 14, 0xcccccc, 0x777777);

    // Pet Foods
    this.createColoredRect('food_meat', 12, 12, 0xdd4433, 0x882211);
    this.createColoredRect('food_fish', 12, 12, 0x33aadd, 0x116688);
    this.createColoredRect('food_berry', 10, 10, 0xee55bb, 0x992277);
    this.createColoredRect('food_bone', 14, 10, 0xeeeeee, 0x999999);
    this.createColoredRect('food_elixir', 10, 14, 0xffbb22, 0x996611);

    // Tiles
    this.createColoredRect('tile_floor', 16, 16, 0x2a2a3e, 0x222233);
    this.createColoredRect('tile_wall', 16, 16, 0x4a4a5e, 0x333344);

    // Generic Room Obstacles
    this.createColoredRect('obstacle_crate', 16, 16, 0x996633, 0x553311);
    this.createColoredRect('obstacle_barrel', 16, 16, 0x664422, 0x332211);
    this.createColoredRect('obstacle_pillar', 16, 24, 0x666677, 0x333344);

    // Boss Concept Themed Obstacles (Indestructible pillars + Destructible thematic elements)
    // 1. Golem: Giant stone monoliths + boulders
    this.createColoredRect('boss_obs_golem_pillar', 24, 36, 0x777788, 0x333344);
    this.createColoredRect('boss_obs_golem_rock', 18, 18, 0x888877, 0x444433);
    // 2. Slime King: Acid gel pillars + slime blocks
    this.createColoredRect('boss_obs_slime_pillar', 20, 30, 0x33aa55, 0x115522);
    this.createColoredRect('boss_obs_slime_blob', 18, 18, 0x55dd77, 0x228844);
    // 3. Necromancer: Ancient crypt pillars + cursed bone urns
    this.createColoredRect('boss_obs_necro_tomb', 18, 30, 0x665577, 0x332244);
    this.createColoredRect('boss_obs_necro_bones', 16, 16, 0xcccccc, 0x777777);
    // 4. Vampire Lord: Gothic blood pillars + vampire coffins
    this.createColoredRect('boss_obs_vamp_pillar', 18, 32, 0x771122, 0x330011);
    this.createColoredRect('boss_obs_vamp_coffin', 16, 24, 0x441111, 0x220000);
    // 5. Spider Queen: Webbed monoliths + spider egg sacs
    this.createColoredRect('boss_obs_spider_pillar', 20, 30, 0x443355, 0x221133);
    this.createColoredRect('boss_obs_spider_egg', 16, 16, 0xddccaa, 0x887755);
    // 6. Phantom Knight: Spectral statues + cursed armor stands
    this.createColoredRect('boss_obs_phantom_statue', 20, 32, 0x8899bb, 0x445566);
    this.createColoredRect('boss_obs_phantom_armor', 16, 22, 0x667799, 0x334455);
    // 7. Dragon Whelp: Volcanic basalt pillars + obsidian chunks
    this.createColoredRect('boss_obs_dragon_basalt', 20, 32, 0x552211, 0x220500);
    this.createColoredRect('boss_obs_dragon_obsidian', 16, 16, 0x221111, 0xdd4400);
    // 8. Corrupt Treant: Gnarled ancient trunks + toxic spore mushrooms
    this.createColoredRect('boss_obs_treant_trunk', 22, 34, 0x443322, 0x221100);
    this.createColoredRect('boss_obs_treant_mushroom', 16, 16, 0x77aa22, 0x335511);
    // 9. Mimic King: Ornate gold pillars + decoy treasure chests
    this.createColoredRect('boss_obs_mimic_pillar', 18, 30, 0xddaa22, 0x886611);
    this.createColoredRect('boss_obs_mimic_chest', 18, 18, 0xcc9922, 0x664411);
    // 10. Crystal Behemoth: Giant crystal spires + crystal clusters
    this.createColoredRect('boss_obs_crystal_giant', 20, 34, 0x33ddff, 0x116688);
    this.createColoredRect('boss_obs_crystal_shard', 16, 18, 0x88eeff, 0x3399aa);
    // 11. Shadow Assassin: Shadow void obelisks + shadow lanterns
    this.createColoredRect('boss_obs_shadow_obelisk', 18, 32, 0x222233, 0x111118);
    this.createColoredRect('boss_obs_shadow_lantern', 16, 20, 0x333344, 0x111122);
    // 12. Void Cultist: Cosmic void spires + unstable rift cores
    this.createColoredRect('boss_obs_void_spire', 18, 32, 0x441166, 0x220033);
    this.createColoredRect('boss_obs_void_rift', 16, 16, 0x7722aa, 0x330055);
    // 13. Goblin King: Spiked barricades + goblin supply crates
    this.createColoredRect('boss_obs_goblin_barricade', 20, 24, 0x775533, 0x442211);
    this.createColoredRect('boss_obs_goblin_crate', 16, 16, 0x886644, 0x443322);

    // Door
    this.createColoredRect('door_locked', 16, 32, 0x886644, 0x553322);
    this.createColoredRect('door_open', 16, 32, 0x44aa66, 0x226633);

    // UI placeholders
    this.createColoredRect('ui_button', 160, 40, 0x334455, 0x223344);
    this.createColoredRect('ui_button_hover', 160, 40, 0x445566, 0x334455);

    // Upgrade card backgrounds by rarity
    this.createColoredRect('card_common', 140, 180, 0x3a3a4e, 0x2a2a3e);
    this.createColoredRect('card_uncommon', 140, 180, 0x2a4a3e, 0x1a3a2e);
    this.createColoredRect('card_rare', 140, 180, 0x2a3a5e, 0x1a2a4e);
    this.createColoredRect('card_epic', 140, 180, 0x4a2a5e, 0x3a1a4e);
    this.createColoredRect('card_legendary', 140, 180, 0x6a4a1e, 0x5a3a0e);
  }

  /**
   * Generate a simple colored rectangle texture with an outline.
   */
  private createColoredRect(
    key: string,
    width: number,
    height: number,
    fillColor: number,
    outlineColor: number
  ): void {
    const graphics = this.add.graphics();

    // Outline
    graphics.fillStyle(outlineColor, 1);
    graphics.fillRect(0, 0, width, height);

    // Inner fill
    graphics.fillStyle(fillColor, 1);
    graphics.fillRect(1, 1, width - 2, height - 2);

    // A small highlight pixel for character readability
    graphics.fillStyle(0xffffff, 0.15);
    graphics.fillRect(2, 2, width - 4, 2);

    graphics.generateTexture(key, width, height);
    graphics.destroy();
  }
}
