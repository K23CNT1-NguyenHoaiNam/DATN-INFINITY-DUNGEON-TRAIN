import * as Phaser from 'phaser';

export type DamageNumberType = 'normal' | 'crit' | 'heal' | 'playerDamage';

interface DamageNumberEntry {
  text: Phaser.GameObjects.Text;
  startY: number;
  elapsed: number;
  duration: number;
  active: boolean;
}

/**
 * Pooled floating damage number system.
 * Renders through Phaser text objects, reused via object pool.
 */
export class DamageNumberManager {
  private scene: Phaser.Scene;
  private pool: DamageNumberEntry[] = [];
  private readonly POOL_SIZE = 30;
  private readonly FLOAT_DISTANCE = 24;

  // Style presets
  private readonly STYLES: Record<DamageNumberType, {
    fontSize: string;
    color: string;
    fontStyle: string;
    prefix: string;
    suffix: string;
    duration: number;
  }> = {
    normal: {
      fontSize: '9px',
      color: '#ffffff',
      fontStyle: 'normal',
      prefix: '',
      suffix: '',
      duration: 600,
    },
    crit: {
      fontSize: '13px',
      color: '#ffcc44',
      fontStyle: 'bold',
      prefix: '',
      suffix: '!',
      duration: 800,
    },
    heal: {
      fontSize: '10px',
      color: '#44ff88',
      fontStyle: 'bold',
      prefix: '+',
      suffix: '',
      duration: 700,
    },
    playerDamage: {
      fontSize: '10px',
      color: '#ff4444',
      fontStyle: 'bold',
      prefix: '-',
      suffix: '',
      duration: 700,
    },
  };

  constructor(scene: Phaser.Scene) {
    this.scene = scene;
    this.initPool();
  }

  private initPool(): void {
    for (let i = 0; i < this.POOL_SIZE; i++) {
      const text = this.scene.add.text(0, 0, '', {
        fontFamily: 'monospace',
        fontSize: '9px',
        color: '#ffffff',
      })
        .setOrigin(0.5)
        .setDepth(40)
        .setVisible(false);

      this.pool.push({
        text,
        startY: 0,
        elapsed: 0,
        duration: 600,
        active: false,
      });
    }
  }

  /**
   * Spawn a floating damage number at world position (x, y).
   */
  show(x: number, y: number, value: number, type: DamageNumberType = 'normal'): void {
    const entry = this.getInactive();
    if (!entry) return; // Pool exhausted, skip silently

    const style = this.STYLES[type];

    entry.text.setPosition(x + Phaser.Math.Between(-4, 4), y);
    entry.text.setText(`${style.prefix}${value}${style.suffix}`);
    entry.text.setStyle({
      fontFamily: 'monospace',
      fontSize: style.fontSize,
      color: style.color,
      fontStyle: style.fontStyle,
    });
    entry.text.setAlpha(1);
    entry.text.setScale(type === 'crit' ? 1.2 : 1.0);
    entry.text.setVisible(true);

    entry.startY = y;
    entry.elapsed = 0;
    entry.duration = style.duration;
    entry.active = true;
  }

  /**
   * Must be called every frame from RunScene.update().
   */
  update(delta: number): void {
    for (const entry of this.pool) {
      if (!entry.active) continue;

      entry.elapsed += delta;
      const progress = Math.min(entry.elapsed / entry.duration, 1);

      // Float upward
      entry.text.y = entry.startY - this.FLOAT_DISTANCE * progress;

      // Fade out in the second half
      if (progress > 0.5) {
        entry.text.setAlpha(1 - (progress - 0.5) * 2);
      }

      // Scale down for crits
      if (entry.text.scaleX > 1) {
        entry.text.setScale(Math.max(1, entry.text.scaleX - delta * 0.001));
      }

      // Recycle
      if (progress >= 1) {
        entry.active = false;
        entry.text.setVisible(false);
      }
    }
  }

  private getInactive(): DamageNumberEntry | null {
    for (const entry of this.pool) {
      if (!entry.active) return entry;
    }
    // Steal the oldest active entry
    let oldest: DamageNumberEntry | null = null;
    let maxElapsed = -1;
    for (const entry of this.pool) {
      if (entry.elapsed > maxElapsed) {
        maxElapsed = entry.elapsed;
        oldest = entry;
      }
    }
    return oldest;
  }

  destroy(): void {
    for (const entry of this.pool) {
      entry.text.destroy();
    }
    this.pool.length = 0;
  }
}
