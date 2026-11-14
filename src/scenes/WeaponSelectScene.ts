import * as Phaser from 'phaser';
import { GAME_WIDTH, GAME_HEIGHT } from '../game/GameConstants';
import {
  STARTER_WEAPON_IDS,
  createStarterWeapon,
  getWeaponDescription,
  RARITY_COLOR_CSS,
} from '../data/weapons';
import type { WeaponItem } from '../types/GameTypes';

const KIND_LABEL: Record<string, string> = {
  SWORD: 'Melee — slashes every enemy in an arc',
  BOW: 'Ranged — fast piercing arrows',
  STAFF: 'Magic — orb with splash damage',
};

/**
 * WeaponSelectScene — shown at the start of every run.
 * The player picks 1 of 3 starter weapons (sword, bow, staff).
 */
export class WeaponSelectScene extends Phaser.Scene {
  private chosen = false;

  constructor() {
    super({ key: 'WeaponSelectScene' });
  }

  create(): void {
    this.chosen = false;
    this.scene.bringToTop();

    this.add.rectangle(GAME_WIDTH / 2, GAME_HEIGHT / 2, GAME_WIDTH, GAME_HEIGHT, 0x000000, 0.85);

    this.add.text(GAME_WIDTH / 2, 60, 'CHOOSE YOUR STARTING WEAPON', {
      fontFamily: 'monospace',
      fontSize: '26px',
      color: '#ffcc44',
      fontStyle: 'bold',
    }).setOrigin(0.5);

    this.add.text(GAME_WIDTH / 2, 95, 'Click a card or press 1 / 2 / 3  —  weapons wear out, so keep an eye on durability', {
      fontFamily: 'monospace',
      fontSize: '12px',
      color: '#aaaaaa',
    }).setOrigin(0.5);

    const spacing = 260;
    const startX = GAME_WIDTH / 2 - spacing;
    STARTER_WEAPON_IDS.forEach((id, i) => {
      this.createCard(startX + i * spacing, 300, createStarterWeapon(id), i + 1);
    });

    if (this.input.keyboard) {
      const keys = [
        Phaser.Input.Keyboard.KeyCodes.ONE,
        Phaser.Input.Keyboard.KeyCodes.TWO,
        Phaser.Input.Keyboard.KeyCodes.THREE,
      ];
      const numpadKeys = [
        Phaser.Input.Keyboard.KeyCodes.NUMPAD_ONE,
        Phaser.Input.Keyboard.KeyCodes.NUMPAD_TWO,
        Phaser.Input.Keyboard.KeyCodes.NUMPAD_THREE,
      ];
      keys.forEach((code, i) => {
        const keyObj = this.input.keyboard!.addKey(code);
        const onDown = () => {
          this.choose(createStarterWeapon(STARTER_WEAPON_IDS[i]));
        };
        keyObj.on('down', onDown);
        this.events.once(Phaser.Scenes.Events.SHUTDOWN, () => {
          keyObj.off('down', onDown);
        });
      });
      numpadKeys.forEach((code, i) => {
        const keyObj = this.input.keyboard!.addKey(code);
        const onDown = () => {
          this.choose(createStarterWeapon(STARTER_WEAPON_IDS[i]));
        };
        keyObj.on('down', onDown);
        this.events.once(Phaser.Scenes.Events.SHUTDOWN, () => {
          keyObj.off('down', onDown);
        });
      });
    }
  }

  private createCard(x: number, y: number, weapon: WeaponItem, hotkey: number): void {
    const w = 220;
    const h = 320;
    const bg = this.add.rectangle(x, y, w, h, 0x1a1a2e, 0.95)
      .setStrokeStyle(2, 0x445566)
      .setInteractive({ useHandCursor: true });

    this.add.text(x - w / 2 + 10, y - h / 2 + 8, `[${hotkey}]`, {
      fontFamily: 'monospace', fontSize: '12px', color: '#888899',
    });

    this.add.image(x, y - 90, `icon_${weapon.kind.toLowerCase()}`).setScale(7);

    this.add.text(x, y - 20, weapon.name, {
      fontFamily: 'monospace', fontSize: '16px', color: '#ffffff', fontStyle: 'bold',
    }).setOrigin(0.5);

    this.add.text(x, y + 2, weapon.kind, {
      fontFamily: 'monospace', fontSize: '11px', color: RARITY_COLOR_CSS[weapon.rarity],
    }).setOrigin(0.5);

    this.add.text(x, y + 30, KIND_LABEL[weapon.kind], {
      fontFamily: 'monospace', fontSize: '11px', color: '#cccccc',
      wordWrap: { width: w - 24 }, align: 'center',
    }).setOrigin(0.5);

    this.add.text(x, y + 62, `"${getWeaponDescription(weapon.templateId)}"`, {
      fontFamily: 'monospace', fontSize: '10px', color: '#888899', fontStyle: 'italic',
      wordWrap: { width: w - 24 }, align: 'center',
    }).setOrigin(0.5);

    const s = weapon.stats;
    const attacksPerSec = (1000 / s.cooldown).toFixed(1);
    this.add.text(x, y + 112,
      `DMG ${s.damage}   SPD ${attacksPerSec}/s\nRANGE ${s.range}   DUR ${weapon.maxDurability}`, {
        fontFamily: 'monospace', fontSize: '11px', color: '#88ddaa', align: 'center',
      }).setOrigin(0.5);

    bg.on('pointerover', () => bg.setStrokeStyle(3, 0xffcc44));
    bg.on('pointerout', () => bg.setStrokeStyle(2, 0x445566));
    bg.on('pointerdown', () => this.choose(weapon));
  }

  private choose(weapon: WeaponItem): void {
    if (this.chosen) return;
    this.chosen = true;
    const runScene = this.scene.get('RunScene') as any;
    if (runScene) {
      if (typeof runScene.onWeaponSelected === 'function') {
        runScene.onWeaponSelected(weapon);
      } else {
        runScene.events.emit('weapon-selected', weapon);
      }
    }
    this.scene.resume('RunScene');
    this.scene.stop('WeaponSelectScene');
  }
}
