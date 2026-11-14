import * as Phaser from 'phaser';
import { GAME_WIDTH, GAME_HEIGHT } from '../game/GameConstants';
import { loadPersistentData } from '../utils/Storage';

/**
 * MenuScene — main menu with Start Run, How To Play, etc.
 */
export class MenuScene extends Phaser.Scene {
  constructor() {
    super({ key: 'MenuScene' });
  }

  create(): void {
    const persistentData = loadPersistentData();

    // === Title ===
    this.add.text(GAME_WIDTH / 2, 100, 'INFINITE DUNGEON RAIL', {
      fontFamily: 'monospace',
      fontSize: '32px',
      color: '#44aacc',
      fontStyle: 'bold',
    }).setOrigin(0.5);

    // === Subtitle ===
    this.add.text(GAME_WIDTH / 2, 145, 'An Impossible Train Awaits', {
      fontFamily: 'monospace',
      fontSize: '12px',
      color: '#888899',
    }).setOrigin(0.5);

    // === Best records ===
    if (persistentData.bestCarriage > 0) {
      this.add.text(GAME_WIDTH / 2, 180, `Best: Carriage ${persistentData.bestCarriage} | Score ${persistentData.bestScore}`, {
        fontFamily: 'monospace',
        fontSize: '11px',
        color: '#666677',
      }).setOrigin(0.5);
    }

    // === Buttons ===
    this.createButton(GAME_WIDTH / 2, 260, 'START RUN', () => {
      this.scene.start('RunScene');
    });

    this.createButton(GAME_WIDTH / 2, 320, 'HOW TO PLAY', () => {
      this.showHowToPlay();
    });

    this.createButton(GAME_WIDTH / 2, 380, 'CREDITS', () => {
      this.showCredits();
    });

    // === Version ===
    this.add.text(GAME_WIDTH - 10, GAME_HEIGHT - 10, 'v0.1.0-dev', {
      fontFamily: 'monospace',
      fontSize: '9px',
      color: '#444455',
    }).setOrigin(1, 1);
  }

  private createButton(x: number, y: number, label: string, callback: () => void): void {
    const bg = this.add.image(x, y, 'ui_button').setInteractive({ useHandCursor: true });
    const text = this.add.text(x, y, label, {
      fontFamily: 'monospace',
      fontSize: '14px',
      color: '#cccccc',
    }).setOrigin(0.5);

    bg.on('pointerover', () => {
      bg.setTexture('ui_button_hover');
      text.setColor('#ffffff');
    });

    bg.on('pointerout', () => {
      bg.setTexture('ui_button');
      text.setColor('#cccccc');
    });

    bg.on('pointerdown', callback);
  }

  private showHowToPlay(): void {
    // Simple overlay
    const overlay = this.add.rectangle(
      GAME_WIDTH / 2, GAME_HEIGHT / 2,
      GAME_WIDTH, GAME_HEIGHT,
      0x000000, 0.85
    ).setInteractive();

    const lines = [
      'HOW TO PLAY',
      '',
      'WASD or Arrow Keys — Move',
      'Stop moving — Auto-attack nearest enemy',
      'ESC — Pause',
      '',
      'Survive as many train carriages as possible!',
      'Defeat all enemies to unlock the exit.',
      'Level up to choose temporary upgrades.',
      'All progress is lost on death.',
      '',
      'Click anywhere to close.',
    ];

    const helpText = this.add.text(GAME_WIDTH / 2, GAME_HEIGHT / 2, lines.join('\n'), {
      fontFamily: 'monospace',
      fontSize: '12px',
      color: '#cccccc',
      align: 'center',
      lineSpacing: 4,
    }).setOrigin(0.5);

    overlay.on('pointerdown', () => {
      overlay.destroy();
      helpText.destroy();
    });
  }

  private showCredits(): void {
    const overlay = this.add.rectangle(
      GAME_WIDTH / 2, GAME_HEIGHT / 2,
      GAME_WIDTH, GAME_HEIGHT,
      0x000000, 0.85
    ).setInteractive();

    const lines = [
      'CREDITS',
      '',
      'Infinite Dungeon Rail',
      'A student game project',
      '',
      'Built with Phaser 4 + TypeScript + Vite',
      '',
      'All art, code, and design are original.',
      '',
      'Click anywhere to close.',
    ];

    const creditsText = this.add.text(GAME_WIDTH / 2, GAME_HEIGHT / 2, lines.join('\n'), {
      fontFamily: 'monospace',
      fontSize: '12px',
      color: '#cccccc',
      align: 'center',
      lineSpacing: 4,
    }).setOrigin(0.5);

    overlay.on('pointerdown', () => {
      overlay.destroy();
      creditsText.destroy();
    });
  }
}
