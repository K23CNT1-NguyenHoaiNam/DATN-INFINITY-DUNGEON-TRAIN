import * as Phaser from 'phaser';
import { EquipmentSlot, EquipmentConfig } from '../types/GameTypes';

export class EquipmentHUD {
  private scene: Phaser.Scene;
  private container: Phaser.GameObjects.Container;
  private slotImages: Record<string, Phaser.GameObjects.Image> = {};
  private hotkeyLabels: Record<string, Phaser.GameObjects.Text> = {};

  private readonly SLOTS = [
    EquipmentSlot.HEAD,
    EquipmentSlot.CHEST,
    EquipmentSlot.BOOTS,
    EquipmentSlot.ACCESSORY,
  ];

  constructor(scene: Phaser.Scene) {
    this.scene = scene;
    this.container = scene.add.container(8, 35).setDepth(100);

    const slotSize = 16;
    const spacing = 4;

    this.SLOTS.forEach((slot, index) => {
      const y = index * (slotSize + spacing);
      
      // Background slot
      const bg = scene.add.rectangle(0, y, slotSize, slotSize, 0x222233)
        .setOrigin(0, 0)
        .setStrokeStyle(1, 0x445566);
      this.container.add(bg);

      // Icon image (empty by default)
      const icon = scene.add.image(slotSize / 2, y + slotSize / 2, '')
        .setVisible(false);
      this.container.add(icon);
      
      this.slotImages[slot] = icon;

      // Hotkey badge (1, 2, 3, 4)
      const hotkeyBadge = scene.add.text(slotSize + 3, y + 3, `[${index + 1}]`, {
        fontFamily: 'monospace',
        fontSize: '7px',
        color: '#666677',
      });
      this.container.add(hotkeyBadge);
      this.hotkeyLabels[slot] = hotkeyBadge;
    });
  }

  update(equippedGear: Partial<Record<EquipmentSlot, EquipmentConfig>>): void {
    this.SLOTS.forEach(slot => {
      const gear = equippedGear[slot];
      const icon = this.slotImages[slot];
      const label = this.hotkeyLabels[slot];
      if (gear) {
        icon.setTexture(gear.spriteKey);
        icon.setVisible(true);
        if (gear.activeSkill && gear.rarity === 'LEGENDARY') {
          label.setColor('#ffcc44');
        } else {
          label.setColor('#888899');
        }
      } else {
        icon.setVisible(false);
        label.setColor('#555566');
      }
    });
  }

  destroy(): void {
    this.container.destroy();
  }

  getContainer(): Phaser.GameObjects.Container {
    return this.container;
  }
}
