import * as Phaser from 'phaser';
import { GAME_WIDTH } from '../game/GameConstants';

/**
 * Carriage HUD — displays the current carriage number at the top center.
 * Fixed to camera. Shows special labels for boss/elite rooms.
 *
 * Layout:
 *   ┌─────────────────────┐
 *   │    CARRIAGE 07       │
 *   └─────────────────────┘
 *
 * Boss variant:
 *   ┌─────────────────────┐
 *   │  ⚔ CARRIAGE 10 ⚔    │
 *   │       BOSS           │
 *   └─────────────────────┘
 */
export class CarriageHUD {
  private scene: Phaser.Scene;
  private container: Phaser.GameObjects.Container;

  private bgPanel: Phaser.GameObjects.Rectangle;
  private carriageLabel: Phaser.GameObjects.Text;
  private subtitleLabel: Phaser.GameObjects.Text;
  private enemyCountLabel: Phaser.GameObjects.Text;

  // Computed position (respects camera zoom)
  private readonly centerX: number;

  constructor(scene: Phaser.Scene) {
    this.scene = scene;
    const cam = scene.cameras.main;
    this.centerX = GAME_WIDTH / cam.zoom / 2;

    this.container = scene.add.container(0, 0).setDepth(100);

    // Background panel
    this.bgPanel = scene.add.rectangle(
      this.centerX, 25,
      160, 24,
      0x111122, 0.85
    ).setOrigin(0.5, 0.5);
    this.bgPanel.setStrokeStyle(1, 0x445566);
    this.container.add(this.bgPanel);

    // Main carriage label
    this.carriageLabel = scene.add.text(this.centerX, 20, 'ĐANG Ở TOA SỐ: 1', {
      fontFamily: 'monospace',
      fontSize: '11px',
      color: '#ffffff',
      fontStyle: 'bold',
    }).setOrigin(0.5, 0.5);
    this.container.add(this.carriageLabel);

    // Subtitle (BOSS, ELITE, etc.)
    this.subtitleLabel = scene.add.text(this.centerX, 34, '', {
      fontFamily: 'monospace',
      fontSize: '9px',
      color: '#ff6644',
      fontStyle: 'bold',
    }).setOrigin(0.5, 0).setVisible(false);
    this.container.add(this.subtitleLabel);

    // Enemy count (compact)
    this.enemyCountLabel = scene.add.text(this.centerX, 28, '', {
      fontFamily: 'monospace',
      fontSize: '7px',
      color: '#888899',
    }).setOrigin(0.5, 0);
    this.container.add(this.enemyCountLabel);
  }

  /**
   * Update the carriage display.
   */
  update(
    carriageNumber: number,
    enemiesRemaining: number,
    totalEnemies: number,
    roomCleared: boolean,
    isBoss: boolean = false,
    isElite: boolean = false,
    currentWave: number = 1,
    totalWaves: number = 1,
  ): void {
    // Carriage number (pad to 2 digits)
    const numStr = carriageNumber.toString().padStart(2, '0');

    if (isBoss) {
      this.carriageLabel.setText(`⚔ TOA TÀU ĐÃ QUA: ${numStr} ⚔`);
      this.carriageLabel.setColor('#ff4444');
      this.subtitleLabel.setText('BOSS');
      this.subtitleLabel.setColor('#ff4444');
      this.subtitleLabel.setVisible(true);
      this.bgPanel.setSize(180, 42);
      this.bgPanel.setStrokeStyle(1, 0x882222);
    } else if (isElite) {
      this.carriageLabel.setText(`TOA TÀU ĐÃ QUA: ${numStr}`);
      this.carriageLabel.setColor('#ffaa44');
      this.subtitleLabel.setText(totalWaves > 1 ? `ELITE • ĐỢT ${currentWave}/${totalWaves}` : 'ELITE');
      this.subtitleLabel.setColor('#ffaa44');
      this.subtitleLabel.setVisible(true);
      this.bgPanel.setSize(180, 38);
      this.bgPanel.setStrokeStyle(1, 0x886633);
    } else {
      this.carriageLabel.setText(`TOA TÀU ĐÃ QUA: ${numStr}`);
      this.carriageLabel.setColor('#ffffff');
      if (totalWaves > 1) {
        this.subtitleLabel.setText(`ĐỢT ${currentWave}/${totalWaves}`);
        this.subtitleLabel.setColor('#66ccff');
        this.subtitleLabel.setVisible(true);
        this.bgPanel.setSize(160, 36);
      } else {
        this.subtitleLabel.setVisible(false);
        this.bgPanel.setSize(160, 24);
      }
      this.bgPanel.setStrokeStyle(1, 0x445566);
    }

    // Enemy count indicator
    if (roomCleared) {
      this.enemyCountLabel.setText('CLEARED');
      this.enemyCountLabel.setColor('#44ff88');
    } else if (totalEnemies > 0) {
      const defeated = Math.max(0, totalEnemies - enemiesRemaining);
      this.enemyCountLabel.setText(`${defeated}/${totalEnemies} tiêu diệt`);
      this.enemyCountLabel.setColor('#888899');
    } else {
      this.enemyCountLabel.setText('');
    }

    // Adjust enemy count position based on subtitle visibility
    this.enemyCountLabel.setY(this.subtitleLabel.visible ? 44 : 34);
  }

  /** Play a flash animation when entering a new carriage */
  flashNewCarriage(): void {
    this.carriageLabel.setColor('#ffffff');
    this.scene.time.delayedCall(200, () => {
      this.carriageLabel.setColor('#ccccdd');
    });
  }

  destroy(): void {
    this.container.destroy();
  }

  getContainer(): Phaser.GameObjects.Container {
    return this.container;
  }
}
