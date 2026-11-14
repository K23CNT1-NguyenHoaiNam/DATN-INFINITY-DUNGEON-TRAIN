import * as Phaser from 'phaser';

/**
 * Player HP bar HUD component.
 * Fixed to the camera (scrollFactor 0), displayed top-left.
 *
 * Layout:
 *   [Icon] HP ■■■■■■■■■■■■■■□□□
 *          85 / 100
 */
export class HealthBar {
  private scene: Phaser.Scene;

  // Visual elements
  private container: Phaser.GameObjects.Container;
  private barBg: Phaser.GameObjects.Rectangle;
  private barFill: Phaser.GameObjects.Rectangle;
  private barBorder: Phaser.GameObjects.Rectangle;
  private hpLabel: Phaser.GameObjects.Text;
  private hpNumbers: Phaser.GameObjects.Text;
  private playerIcon: Phaser.GameObjects.Image;

  // Damage flash
  private barDamageFill: Phaser.GameObjects.Rectangle;
  private displayedHpRatio: number = 1;

  // Config
  private readonly BAR_WIDTH = 100;
  private readonly BAR_HEIGHT = 8;
  private readonly X = 8;
  private readonly Y = 6;

  constructor(scene: Phaser.Scene) {
    this.scene = scene;

    this.container = scene.add.container(0, 0).setDepth(100);

    // Player icon
    this.playerIcon = scene.add.image(this.X + 8, this.Y + 8, 'player')
      .setScale(0.6)
      .setOrigin(0.5);
    this.container.add(this.playerIcon);

    // "HP" label
    this.hpLabel = scene.add.text(this.X + 20, this.Y, 'HP', {
      fontFamily: 'monospace',
      fontSize: '7px',
      color: '#cc6666',
    });
    this.container.add(this.hpLabel);

    // Bar border
    this.barBorder = scene.add.rectangle(
      this.X + 20, this.Y + 10,
      this.BAR_WIDTH + 2, this.BAR_HEIGHT + 2,
      0x111122
    ).setOrigin(0, 0);
    this.container.add(this.barBorder);

    // Bar background (dark)
    this.barBg = scene.add.rectangle(
      this.X + 21, this.Y + 11,
      this.BAR_WIDTH, this.BAR_HEIGHT,
      0x331111
    ).setOrigin(0, 0);
    this.container.add(this.barBg);

    // Damage trail fill (shows the "lost" HP briefly as a lighter color)
    this.barDamageFill = scene.add.rectangle(
      this.X + 21, this.Y + 11,
      this.BAR_WIDTH, this.BAR_HEIGHT,
      0xcc4444
    ).setOrigin(0, 0);
    this.container.add(this.barDamageFill);

    // Main HP fill
    this.barFill = scene.add.rectangle(
      this.X + 21, this.Y + 11,
      this.BAR_WIDTH, this.BAR_HEIGHT,
      0xdd3333
    ).setOrigin(0, 0);
    this.container.add(this.barFill);

    // HP numeric display
    this.hpNumbers = scene.add.text(this.X + 20, this.Y + 22, '100 / 100', {
      fontFamily: 'monospace',
      fontSize: '7px',
      color: '#aa8888',
    });
    this.container.add(this.hpNumbers);

    this.displayedHpRatio = 1;
  }

  /**
   * Update the HP bar display.
   * Call this every frame from RunScene.updateHUD().
   */
  update(currentHp: number, maxHp: number): void {
    const ratio = maxHp > 0 ? Math.max(0, currentHp / maxHp) : 0;

    // Immediate fill update
    this.barFill.width = this.BAR_WIDTH * ratio;

    // Trailing damage fill (smoothly catches up)
    if (this.displayedHpRatio > ratio) {
      // Lerp toward target
      this.displayedHpRatio = Math.max(ratio, this.displayedHpRatio - 0.02);
    } else {
      this.displayedHpRatio = ratio;
    }
    this.barDamageFill.width = this.BAR_WIDTH * this.displayedHpRatio;

    // Color coding based on HP level
    if (ratio > 0.6) {
      this.barFill.fillColor = 0xdd3333; // Normal red
    } else if (ratio > 0.3) {
      this.barFill.fillColor = 0xdd6633; // Orange warning
    } else {
      this.barFill.fillColor = 0xdd2222; // Critical dark red
    }

    // Number text
    this.hpNumbers.setText(`${Math.ceil(currentHp)} / ${Math.ceil(maxHp)}`);
  }

  /** Flash the HP bar when player takes damage */
  flashDamage(): void {
    this.barFill.fillColor = 0xffffff;
    this.scene.time.delayedCall(80, () => {
      this.barFill.fillColor = 0xdd3333;
    });
  }

  /** Full reset for new run */
  resetDisplay(): void {
    this.displayedHpRatio = 1;
  }

  destroy(): void {
    this.container.destroy();
  }

  getContainer(): Phaser.GameObjects.Container {
    return this.container;
  }
}
