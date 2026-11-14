import * as Phaser from 'phaser';
import { GAME_WIDTH } from '../game/GameConstants';

/**
 * XP bar displayed at the bottom center of the screen.
 * Shows current XP progress toward next level and level number.
 */
export class XPBar {
  private scene: Phaser.Scene;
  private container: Phaser.GameObjects.Container;

  private barBg: Phaser.GameObjects.Rectangle;
  private barFill: Phaser.GameObjects.Rectangle;
  private barBorder: Phaser.GameObjects.Rectangle;
  private levelLabel: Phaser.GameObjects.Text;

  private readonly BAR_WIDTH = 180;
  private readonly BAR_HEIGHT = 6;

  constructor(scene: Phaser.Scene) {
    this.scene = scene;
    const cam = scene.cameras.main;
    const viewW = GAME_WIDTH / cam.zoom;
    const viewH = scene.scale.height / cam.zoom;

    const centerX = viewW / 2;
    const barY = viewH - 12;

    this.container = scene.add.container(0, 0).setDepth(100);

    // Border
    this.barBorder = scene.add.rectangle(
      centerX, barY,
      this.BAR_WIDTH + 2, this.BAR_HEIGHT + 2,
      0x111122
    );
    this.container.add(this.barBorder);

    // Background
    this.barBg = scene.add.rectangle(
      centerX, barY,
      this.BAR_WIDTH, this.BAR_HEIGHT,
      0x112211
    );
    this.container.add(this.barBg);

    // Fill
    this.barFill = scene.add.rectangle(
      centerX - this.BAR_WIDTH / 2, barY,
      0, this.BAR_HEIGHT,
      0x44ff88
    ).setOrigin(0, 0.5);
    this.container.add(this.barFill);

    // Level label
    this.levelLabel = scene.add.text(centerX, barY - 9, 'Lv 1', {
      fontFamily: 'monospace',
      fontSize: '7px',
      color: '#66cc88',
    }).setOrigin(0.5);
    this.container.add(this.levelLabel);
  }

  update(xp: number, xpToNext: number, level: number): void {
    const progress = xpToNext > 0 ? Math.min(xp / xpToNext, 1) : 0;
    this.barFill.width = this.BAR_WIDTH * progress;
    this.levelLabel.setText(`Lv ${level}`);
  }

  /** Flash when leveling up */
  flashLevelUp(): void {
    this.barFill.fillColor = 0xffffff;
    this.scene.time.delayedCall(150, () => {
      this.barFill.fillColor = 0x44ff88;
    });
  }

  destroy(): void {
    this.container.destroy();
  }

  getContainer(): Phaser.GameObjects.Container {
    return this.container;
  }
}
