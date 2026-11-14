import * as Phaser from 'phaser';
import { GAME_WIDTH, GAME_HEIGHT } from '../game/GameConstants';

export interface UpgradeChoice {
  id: string;
  name: string;
  description: string;
  rarity: string;
  effectType: string;
  effectValue: number;
}

/**
 * UpgradeScene — displayed as an overlay when the player levels up.
 * Shows 3 random upgrade choices. Player picks one, then returns to RunScene.
 * Supports BOTH keyboard hotkeys [1] / [2] / [3] AND mouse clicks!
 * If multiple level-ups are queued, seamlessly refreshes choices in-place without freezing.
 * When level % 5 === 0, features special Soul Knight Milestone styling.
 */
export class UpgradeScene extends Phaser.Scene {
  private choices: UpgradeChoice[] = [];
  private isMilestone: boolean = false;
  private level: number = 1;
  private chosen: boolean = false;
  private contentContainer!: Phaser.GameObjects.Container;
  private keyCleanupFns: (() => void)[] = [];

  constructor() {
    super({ key: 'UpgradeScene' });
  }

  init(data: { choices: UpgradeChoice[]; isMilestone?: boolean; level?: number }): void {
    this.choices = data.choices || [];
    this.isMilestone = !!data.isMilestone;
    this.level = data.level || 1;
    this.chosen = false;
  }

  create(): void {
    this.chosen = false;
    this.scene.bringToTop();

    // Darken background
    this.add.rectangle(GAME_WIDTH / 2, GAME_HEIGHT / 2, GAME_WIDTH, GAME_HEIGHT, 0x000000, 0.85);

    this.contentContainer = this.add.container(0, 0);

    this.events.once(Phaser.Scenes.Events.SHUTDOWN, () => {
      this.clearKeyListeners();
    });

    this.renderCards();
  }

  private clearKeyListeners(): void {
    this.keyCleanupFns.forEach(fn => fn());
    this.keyCleanupFns = [];
  }

  private renderCards(): void {
    this.contentContainer.removeAll(true);
    this.clearKeyListeners();

    if (this.isMilestone) {
      // Soul Knight Milestone Header
      const header = this.add.text(GAME_WIDTH / 2, 45, '✨ SOUL KNIGHT MILESTONE BUFF ✨', {
        fontFamily: 'monospace',
        fontSize: '24px',
        color: '#ffdd44',
        fontStyle: 'bold',
        stroke: '#884400',
        strokeThickness: 3,
      }).setOrigin(0.5);

      const subHeader = this.add.text(GAME_WIDTH / 2, 75, `Cột mốc Cấp ${this.level} — Chọn 1 sức mạnh huyền thoại đặc biệt!`, {
        fontFamily: 'monospace',
        fontSize: '13px',
        color: '#ffd288',
      }).setOrigin(0.5);

      this.contentContainer.add([header, subHeader]);
    } else {
      // Normal Level-Up Header
      const header = this.add.text(GAME_WIDTH / 2, 50, '⭐ LEVEL UP! ⭐', {
        fontFamily: 'monospace',
        fontSize: '26px',
        color: '#ffcc44',
        fontStyle: 'bold',
      }).setOrigin(0.5);

      const subHeader = this.add.text(GAME_WIDTH / 2, 80, `Cấp ${this.level} — Chọn nâng cấp cho nhân vật`, {
        fontFamily: 'monospace',
        fontSize: '13px',
        color: '#cccccc',
      }).setOrigin(0.5);

      this.contentContainer.add([header, subHeader]);
    }

    // Helper text for controls
    const helperText = this.add.text(GAME_WIDTH / 2, 110, 'Bấm phím [1] / [2] / [3] hoặc Click chuột vào thẻ để chọn', {
      fontFamily: 'monospace',
      fontSize: '11px',
      color: '#44ffaa',
      fontStyle: 'bold',
    }).setOrigin(0.5);
    this.contentContainer.add(helperText);

    // Display upgrade cards
    const cardSpacing = 220;
    const startX = GAME_WIDTH / 2 - ((this.choices.length - 1) * cardSpacing) / 2;

    this.choices.forEach((choice, i) => {
      this.createUpgradeCard(startX + i * cardSpacing, 280, choice, i + 1);
    });

    // Setup keyboard shortcuts 1, 2, 3 and Numpad 1, 2, 3
    if (this.input.keyboard) {
      const numberKeys = [
        Phaser.Input.Keyboard.KeyCodes.ONE,
        Phaser.Input.Keyboard.KeyCodes.TWO,
        Phaser.Input.Keyboard.KeyCodes.THREE,
      ];
      const numpadKeys = [
        Phaser.Input.Keyboard.KeyCodes.NUMPAD_ONE,
        Phaser.Input.Keyboard.KeyCodes.NUMPAD_TWO,
        Phaser.Input.Keyboard.KeyCodes.NUMPAD_THREE,
      ];

      numberKeys.forEach((code, i) => {
        if (i < this.choices.length) {
          const keyObj = this.input.keyboard!.addKey(code);
          const onDown = () => this.selectUpgrade(this.choices[i]);
          keyObj.on('down', onDown);
          this.keyCleanupFns.push(() => keyObj.off('down', onDown));
        }
      });

      numpadKeys.forEach((code, i) => {
        if (i < this.choices.length) {
          const keyObj = this.input.keyboard!.addKey(code);
          const onDown = () => this.selectUpgrade(this.choices[i]);
          keyObj.on('down', onDown);
          this.keyCleanupFns.push(() => keyObj.off('down', onDown));
        }
      });
    }
  }

  private createUpgradeCard(
    x: number,
    y: number,
    choice: UpgradeChoice,
    hotkey: number
  ): void {
    const isLegendary = choice.rarity === 'LEGENDARY' || this.isMilestone;
    const cardW = 190;
    const cardH = 260;

    const rarityColors: Record<string, { hex: number; css: string }> = {
      COMMON: { hex: 0x556677, css: '#aaaaaa' },
      UNCOMMON: { hex: 0x228855, css: '#44cc88' },
      RARE: { hex: 0x2255aa, css: '#4488ff' },
      EPIC: { hex: 0x7722aa, css: '#cc44ff' },
      LEGENDARY: { hex: 0xcc8800, css: '#ffaa22' },
    };

    const colorConfig = rarityColors[choice.rarity] || rarityColors.COMMON;

    // Background card rectangle
    const cardBg = this.add.rectangle(x, y, cardW, cardH, 0x121220, 0.95)
      .setStrokeStyle(isLegendary ? 3 : 2, isLegendary ? 0xffcc44 : colorConfig.hex)
      .setInteractive({ useHandCursor: true });
    this.contentContainer.add(cardBg);

    if (isLegendary) {
      const glow = this.add.rectangle(x, y, cardW + 8, cardH + 8, 0xffaa22, 0.15)
        .setStrokeStyle(2, 0xffcc44);
      this.contentContainer.add(glow);
      this.tweens.add({
        targets: glow,
        alpha: 0.45,
        duration: 800,
        yoyo: true,
        repeat: -1,
      });
    }

    // Hotkey badge [1], [2], [3]
    const badgeBg = this.add.rectangle(x - cardW / 2 + 22, y - cardH / 2 + 18, 28, 20, isLegendary ? 0x884400 : 0x223344);
    badgeBg.setStrokeStyle(1, isLegendary ? 0xffcc44 : 0x557799);
    const badgeText = this.add.text(x - cardW / 2 + 22, y - cardH / 2 + 18, `[${hotkey}]`, {
      fontFamily: 'monospace',
      fontSize: '12px',
      color: isLegendary ? '#ffee66' : '#88ddff',
      fontStyle: 'bold',
    }).setOrigin(0.5);
    this.contentContainer.add([badgeBg, badgeText]);

    // Rarity label
    const rarityLabel = this.add.text(x + 18, y - cardH / 2 + 18, choice.rarity, {
      fontFamily: 'monospace',
      fontSize: '11px',
      color: colorConfig.css,
      fontStyle: 'bold',
    }).setOrigin(0.5);
    this.contentContainer.add(rarityLabel);

    // Separator line
    const sep = this.add.line(0, 0, x - cardW / 2 + 14, y - cardH / 2 + 36, x + cardW / 2 - 14, y - cardH / 2 + 36, isLegendary ? 0xaa7722 : 0x334455);
    this.contentContainer.add(sep);

    // Name
    const nameText = this.add.text(x, y - 50, choice.name, {
      fontFamily: 'monospace',
      fontSize: '14px',
      color: '#ffffff',
      fontStyle: 'bold',
      wordWrap: { width: cardW - 24 },
      align: 'center',
    }).setOrigin(0.5);
    this.contentContainer.add(nameText);

    // Description
    const descText = this.add.text(x, y + 25, choice.description, {
      fontFamily: 'monospace',
      fontSize: '11px',
      color: '#dddddd',
      wordWrap: { width: cardW - 28 },
      align: 'center',
      lineSpacing: 3,
    }).setOrigin(0.5);
    this.contentContainer.add(descText);

    // Click instruction button at bottom of card
    const selectBtn = this.add.rectangle(x, y + cardH / 2 - 25, cardW - 32, 26, isLegendary ? 0xaa6600 : 0x224433);
    selectBtn.setStrokeStyle(1, isLegendary ? 0xffcc44 : 0x44aa66);
    const selectBtnText = this.add.text(x, y + cardH / 2 - 25, `CHỌN [${hotkey}]`, {
      fontFamily: 'monospace',
      fontSize: '11px',
      color: '#ffffff',
      fontStyle: 'bold',
    }).setOrigin(0.5);
    this.contentContainer.add([selectBtn, selectBtnText]);

    // Hover effects on card
    cardBg.on('pointerover', () => {
      cardBg.setScale(1.05);
      cardBg.setStrokeStyle(3, 0xffffff);
    });

    cardBg.on('pointerout', () => {
      cardBg.setScale(1.0);
      cardBg.setStrokeStyle(isLegendary ? 3 : 2, isLegendary ? 0xffcc44 : colorConfig.hex);
    });

    // Mouse selection
    cardBg.on('pointerdown', () => {
      this.selectUpgrade(choice);
    });
  }

  private selectUpgrade(choice: UpgradeChoice): void {
    if (this.chosen) return;
    this.chosen = true;

    const runScene = this.scene.get('RunScene') as any;
    if (runScene && typeof runScene.processUpgradeChoice === 'function') {
      const result = runScene.processUpgradeChoice({
        id: choice.id,
        effectType: choice.effectType,
        effectValue: choice.effectValue,
      });

      if (result && result.hasMore) {
        // More level-ups queued: smoothly refresh cards in-place
        this.chosen = false;
        this.isMilestone = result.isMilestone;
        this.level = result.level;
        this.choices = result.choices;
        this.renderCards();
        return;
      }
    } else if (runScene && typeof runScene.onUpgradeSelected === 'function') {
      runScene.onUpgradeSelected({
        id: choice.id,
        effectType: choice.effectType,
        effectValue: choice.effectValue,
      });
    } else {
      this.scene.get('RunScene')?.events.emit('upgrade-selected', {
        id: choice.id,
        effectType: choice.effectType,
        effectValue: choice.effectValue,
      });
      this.scene.resume('RunScene');
    }

    this.scene.stop('UpgradeScene');
  }
}
