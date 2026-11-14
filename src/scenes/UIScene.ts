import * as Phaser from 'phaser';
import { HealthBar } from '../ui/HealthBar';
import { CarriageHUD } from '../ui/CarriageHUD';
import { XPBar } from '../ui/XPBar';
import { EquipmentHUD } from '../ui/EquipmentHUD';
import { GAME_WIDTH, GAME_HEIGHT } from '../game/GameConstants';
import { RARITY_COLOR_CSS } from '../data/weapons';
import type { Rarity } from '../types/GameTypes';

export class UIScene extends Phaser.Scene {
  private healthBar!: HealthBar;
  private carriageHUD!: CarriageHUD;
  private xpBar!: XPBar;
  private equipmentHUD!: EquipmentHUD;
  private scoreText!: Phaser.GameObjects.Text;
  private weaponText!: Phaser.GameObjects.Text;

  constructor() {
    super('UIScene');
  }

  create(): void {
    // Zoom 2x to match the RunScene scaling for UI
    // Zoom 2x, then shift scroll so the visible area maps to world coords (0,0)-(480,270).
    // Phaser zooms around the camera center, so without this the HUD is pushed off-screen.
    this.cameras.main.setZoom(2);
    this.cameras.main.setScroll(-GAME_WIDTH / 4, -GAME_HEIGHT / 4);

    this.healthBar = new HealthBar(this);
    this.carriageHUD = new CarriageHUD(this);
    this.xpBar = new XPBar(this);
    this.equipmentHUD = new EquipmentHUD(this);

    // Score and Carriages Passed (Top Right)
    this.scoreText = this.add.text(GAME_WIDTH / 2 - 10, 10, '', {
      fontFamily: 'monospace',
      fontSize: '11px',
      color: '#ffcc44',
    }).setOrigin(1, 0);

    // Wielded weapon + durability + active skill indicator (below equipment icons)
    this.weaponText = this.add.text(8, 120, '', {
      fontFamily: 'monospace',
      fontSize: '8px',
      color: '#ffffff',
      stroke: '#000000',
      strokeThickness: 2,
    });

    // Hint for controls
    this.add.text(GAME_WIDTH / 2 - 10, GAME_HEIGHT / 2 - 12, '[L-Click] Đánh thường • [R-Click] Skill Vũ khí • [1-4] Skill Trang bị • [B] Túi đồ • [E] Nhặt', {
      fontFamily: 'monospace',
      fontSize: '7px',
      color: '#888899',
    }).setOrigin(1, 1);
  }

  updateHUD(
    data: any, 
    stats: any, 
    enemiesAlive: number, 
    totalEnemies: number, 
    roomCleared: boolean, 
    isBoss: boolean, 
    isElite: boolean,
    bossHp?: number,
    bossMaxHp?: number,
    bossName?: string,
    currentWave: number = 1,
    totalWaves: number = 1
  ): void {
    if (!this.healthBar) return;

    this.healthBar.update(stats.currentHp, stats.maxHp);
    this.carriageHUD.update(data.carriagesCleared, enemiesAlive, totalEnemies, roomCleared, isBoss, isElite, currentWave, totalWaves);
    this.xpBar.update(data.xp, data.xpToNextLevel, data.level);
    this.equipmentHUD.update(data.equippedGear);
    this.scoreText.setText(`Score: ${data.score}`);

    const w = data.equippedWeapon;
    if (w) {
      let text = `${w.name}  ${w.durability}/${w.maxDurability}`;
      if (w.activeSkill && w.rarity === 'LEGENDARY') {
        text += `\n[R-Click]: ${w.activeSkill.name}`;
      }
      this.weaponText.setText(text);
      this.weaponText.setColor(RARITY_COLOR_CSS[w.rarity as Rarity]);
    } else {
      this.weaponText.setText('Bare fists');
      this.weaponText.setColor('#888888');
    }
    
    this.updateBossUI(bossHp, bossMaxHp, bossName);
  }

  private bossBarContainer: Phaser.GameObjects.Container | null = null;
  private bossBarBg!: Phaser.GameObjects.Rectangle;
  private bossBarFill!: Phaser.GameObjects.Rectangle;
  private bossNameText!: Phaser.GameObjects.Text;

  private updateBossUI(bossHp?: number, bossMaxHp?: number, bossName?: string): void {
    if (bossHp !== undefined && bossMaxHp !== undefined && bossName) {
      if (!this.bossBarContainer) {
        // Create boss health bar at bottom center
        const width = 200;
        const height = 12;
        const x = GAME_WIDTH / 4;
        const y = GAME_HEIGHT / 2 - 15; // Bottom of the half screen
        
        this.bossBarContainer = this.add.container(x, y).setDepth(100);
        
        this.bossBarBg = this.add.rectangle(0, 0, width, height, 0x221111).setOrigin(0.5);
        this.bossBarBg.setStrokeStyle(2, 0x440000);
        
        this.bossBarFill = this.add.rectangle(-width/2 + 1, 0, width - 2, height - 2, 0xff2222).setOrigin(0, 0.5);
        
        this.bossNameText = this.add.text(0, -12, bossName, {
          fontFamily: 'monospace',
          fontSize: '10px',
          color: '#ffcccc',
          fontStyle: 'bold'
        }).setOrigin(0.5);
        
        this.bossBarContainer.add([this.bossBarBg, this.bossBarFill, this.bossNameText]);
      }
      
      this.bossBarContainer.setVisible(true);
      const width = 198;
      const ratio = Phaser.Math.Clamp(bossHp / bossMaxHp, 0, 1);
      this.bossBarFill.width = Math.max(1, width * ratio);
      this.bossNameText.setText(`${bossName} - ${Math.ceil(bossHp)}/${Math.ceil(bossMaxHp)}`);
    } else if (this.bossBarContainer) {
      this.bossBarContainer.setVisible(false);
    }
  }

  flashLevelUp(): void {
    if (this.xpBar) this.xpBar.flashLevelUp();
  }

  flashDamage(): void {
    if (this.healthBar) this.healthBar.flashDamage();
  }

  flashNewCarriage(): void {
    if (this.carriageHUD) this.carriageHUD.flashNewCarriage();
  }
}
