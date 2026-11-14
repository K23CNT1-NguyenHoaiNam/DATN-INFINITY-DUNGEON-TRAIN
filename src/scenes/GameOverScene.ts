import * as Phaser from 'phaser';
import { GAME_WIDTH, GAME_HEIGHT } from '../game/GameConstants';
import { loadPersistentData, updateBestScore } from '../utils/Storage';

/**
 * GameOverScene — shows run results and allows restarting.
 */
export class GameOverScene extends Phaser.Scene {
  private carriagesCleared: number = 0;
  private score: number = 0;

  constructor() {
    super({ key: 'GameOverScene' });
  }

  init(data: { carriagesCleared: number; score: number }): void {
    this.carriagesCleared = data.carriagesCleared || 0;
    this.score = data.score || 0;
  }

  create(): void {
    // Save best score
    updateBestScore(this.score, this.carriagesCleared);
    const best = loadPersistentData();

    // Darken background
    this.add.rectangle(GAME_WIDTH / 2, GAME_HEIGHT / 2, GAME_WIDTH, GAME_HEIGHT, 0x0a0a0a, 1);

    // Title
    this.add.text(GAME_WIDTH / 2, 100, 'RUN ENDED', {
      fontFamily: 'monospace',
      fontSize: '28px',
      color: '#cc4444',
      fontStyle: 'bold',
    }).setOrigin(0.5);

    // Stats
    this.add.text(GAME_WIDTH / 2, 180, `Carriages: ${this.carriagesCleared}`, {
      fontFamily: 'monospace',
      fontSize: '16px',
      color: '#cccccc',
    }).setOrigin(0.5);

    this.add.text(GAME_WIDTH / 2, 210, `Score: ${this.score}`, {
      fontFamily: 'monospace',
      fontSize: '16px',
      color: '#cccccc',
    }).setOrigin(0.5);

    this.add.text(GAME_WIDTH / 2, 260, `Best Carriage: ${best.bestCarriage}`, {
      fontFamily: 'monospace',
      fontSize: '12px',
      color: '#888899',
    }).setOrigin(0.5);

    this.add.text(GAME_WIDTH / 2, 285, `Best Score: ${best.bestScore}`, {
      fontFamily: 'monospace',
      fontSize: '12px',
      color: '#888899',
    }).setOrigin(0.5);

    // New Run button
    const btnBg = this.add.image(GAME_WIDTH / 2, 370, 'ui_button').setInteractive({ useHandCursor: true });
    const btnText = this.add.text(GAME_WIDTH / 2, 370, 'NEW RUN', {
      fontFamily: 'monospace',
      fontSize: '14px',
      color: '#cccccc',
    }).setOrigin(0.5);

    btnBg.on('pointerover', () => {
      btnBg.setTexture('ui_button_hover');
      btnText.setColor('#ffffff');
    });

    btnBg.on('pointerout', () => {
      btnBg.setTexture('ui_button');
      btnText.setColor('#cccccc');
    });

    btnBg.on('pointerdown', () => {
      this.scene.stop('InventoryScene');
      this.scene.stop('UpgradeScene');
      this.scene.stop('WeaponSelectScene');
      this.scene.stop('UIScene');
      this.scene.stop('GameOverScene');
      this.scene.start('RunScene');
    });

    // Main Menu button
    const menuBg = this.add.image(GAME_WIDTH / 2, 430, 'ui_button').setInteractive({ useHandCursor: true });
    const menuText = this.add.text(GAME_WIDTH / 2, 430, 'MAIN MENU', {
      fontFamily: 'monospace',
      fontSize: '14px',
      color: '#cccccc',
    }).setOrigin(0.5);

    menuBg.on('pointerover', () => {
      menuBg.setTexture('ui_button_hover');
      menuText.setColor('#ffffff');
    });

    menuBg.on('pointerout', () => {
      menuBg.setTexture('ui_button');
      menuText.setColor('#cccccc');
    });

    menuBg.on('pointerdown', () => {
      this.scene.stop('InventoryScene');
      this.scene.stop('UpgradeScene');
      this.scene.stop('WeaponSelectScene');
      this.scene.stop('UIScene');
      this.scene.stop('GameOverScene');
      this.scene.start('MenuScene');
    });
  }
}
