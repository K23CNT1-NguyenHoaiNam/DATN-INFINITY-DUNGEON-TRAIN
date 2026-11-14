import * as Phaser from 'phaser';

/**
 * Small HP bar that floats above an enemy sprite.
 * Only visible when the enemy has taken damage (not at full HP).
 * Uses world coordinates (moves with the enemy).
 */
export class EnemyHealthBar {
  private scene: Phaser.Scene;
  private barBg: Phaser.GameObjects.Rectangle;
  private barFill: Phaser.GameObjects.Rectangle;
  private barBorder: Phaser.GameObjects.Rectangle;

  private readonly BAR_WIDTH: number;
  private readonly BAR_HEIGHT = 3;
  private readonly Y_OFFSET: number;

  private visible: boolean = false;
  private hideTimer: Phaser.Time.TimerEvent | null = null;

  constructor(
    scene: Phaser.Scene,
    public owner: Phaser.Physics.Arcade.Sprite,
    barWidth: number = 20,
    yOffset: number = -14,
  ) {
    this.scene = scene;
    this.BAR_WIDTH = barWidth;
    this.Y_OFFSET = yOffset;

    // Border
    this.barBorder = scene.add.rectangle(
      owner.x, owner.y + this.Y_OFFSET,
      this.BAR_WIDTH + 2, this.BAR_HEIGHT + 2,
      0x000000
    ).setDepth(15).setVisible(false);

    // Background
    this.barBg = scene.add.rectangle(
      owner.x, owner.y + this.Y_OFFSET,
      this.BAR_WIDTH, this.BAR_HEIGHT,
      0x220000
    ).setDepth(16).setVisible(false);

    // Fill
    this.barFill = scene.add.rectangle(
      owner.x - this.BAR_WIDTH / 2, owner.y + this.Y_OFFSET,
      this.BAR_WIDTH, this.BAR_HEIGHT,
      0xcc2222
    ).setOrigin(0, 0.5).setDepth(17).setVisible(false);

    this.visible = false;
  }

  /**
   * Update position and fill. Call every frame for active enemies.
   */
  update(currentHp: number, maxHp: number): void {
    if (!this.owner.active) {
      this.setVisible(false);
      return;
    }

    const ratio = maxHp > 0 ? Math.max(0, currentHp / maxHp) : 0;
    const atFull = ratio >= 1;

    // Only show when damaged
    if (atFull && this.visible) {
      this.setVisible(false);
    } else if (!atFull && !this.visible) {
      this.setVisible(true);
    }

    if (!this.visible) return;

    // Position tracking
    const x = this.owner.x;
    const y = this.owner.y + this.Y_OFFSET;

    this.barBorder.setPosition(x, y);
    this.barBg.setPosition(x, y);
    this.barFill.setPosition(x - this.BAR_WIDTH / 2, y);
    this.barFill.width = this.BAR_WIDTH * ratio;

    // Color based on HP ratio
    if (ratio > 0.5) {
      this.barFill.fillColor = 0xcc2222;
    } else if (ratio > 0.25) {
      this.barFill.fillColor = 0xcc6622;
    } else {
      this.barFill.fillColor = 0xcc1111;
    }
  }

  private setVisible(v: boolean): void {
    this.visible = v;
    this.barBorder.setVisible(v);
    this.barBg.setVisible(v);
    this.barFill.setVisible(v);
  }

  /** Show briefly after death, then hide */
  fadeOutAndDestroy(delay: number = 300): void {
    this.scene.time.delayedCall(delay, () => {
      this.destroy();
    });
  }

  destroy(): void {
    if (this.hideTimer) {
      this.hideTimer.destroy();
    }
    this.barBorder.destroy();
    this.barBg.destroy();
    this.barFill.destroy();
  }
}
