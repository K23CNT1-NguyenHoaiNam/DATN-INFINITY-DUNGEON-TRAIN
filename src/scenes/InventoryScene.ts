import * as Phaser from 'phaser';
import { GAME_WIDTH, GAME_HEIGHT } from '../game/GameConstants';
import { EquipmentSlot } from '../types/GameTypes';
import type { InventoryItem, WeaponItem, EquipmentConfig, BagItem, PetItem, RuneItem, PetFoodItem, Rarity } from '../types/GameTypes';
import { RARITY_COLOR_HEX, RARITY_COLOR_CSS, getMaxRuneSockets, canFuseWeapons, fuseWeapons, getNextRarity } from '../data/weapons';
import { canFusePets, fusePets } from '../data/equipment';
import type { RunState } from '../systems/RunState';

const GEAR_SLOT_ROWS: { slot: EquipmentSlot; label: string }[] = [
  { slot: EquipmentSlot.WEAPON, label: 'WEAPON' },
  { slot: EquipmentSlot.HEAD, label: 'HEAD' },
  { slot: EquipmentSlot.CHEST, label: 'CHEST' },
  { slot: EquipmentSlot.BOOTS, label: 'BOOTS' },
  { slot: EquipmentSlot.ACCESSORY, label: 'ACCESSORY' },
  { slot: EquipmentSlot.BAG, label: 'BAG' },
];

const GEAR_HOTKEY_LABEL: Record<string, string> = {
  HEAD: 'Phím 1',
  CHEST: 'Phím 2',
  BOOTS: 'Phím 3',
  ACCESSORY: 'Phím 4',
};

interface InspectedTarget {
  kind: 'weapon' | 'gear' | 'pet';
  item: WeaponItem | EquipmentConfig | PetItem;
  invIndex?: number;
  slotIndex?: number;
}

interface DropZone {
  bounds: Phaser.Geom.Rectangle;
  type: 'weapon' | 'gear' | 'bag' | 'pet' | 'backpack';
  slot?: EquipmentSlot;
  slotIndex?: number;
  index?: number;
}

interface DragSource {
  type: 'weapon' | 'gear' | 'bag' | 'pet' | 'backpack';
  slot?: EquipmentSlot;
  slotIndex?: number;
  index?: number;
  item: InventoryItem;
}

/**
 * InventoryScene — backpack + character sheet overlay (opened with B).
 *  - Left:   character stats
 *  - Middle: equipped weapon, gear, bag, 3 pets
 *  - Right:  backpack grid (scales with bag capacity: 9, 12, 15, 18)
 *  - Drag & Drop: Left-click and drag any item into valid slots or outside to drop on floor
 *  - Sockets: socket / unsocket runes for weapons AND gear pieces
 *  - Stacking: runes and pet food stack up to 10
 *  - Fusion: fuse weapons or pets to upgrade rarity, transferring food buffs
 */
export class InventoryScene extends Phaser.Scene {
  private run!: RunState;
  private root!: Phaser.GameObjects.Container;
  private detailText!: Phaser.GameObjects.Text;
  private msgText!: Phaser.GameObjects.Text;
  private openedAt = 0;
  private inspectedTarget: InspectedTarget | null = null;

  // Drag & drop state
  private dropZones: DropZone[] = [];
  private dragCandidate: { source: DragSource; startX: number; startY: number } | null = null;
  private isDragging = false;
  private hasDraggedThisPress = false;
  private dragGhost: Phaser.GameObjects.Container | null = null;

  constructor() {
    super({ key: 'InventoryScene' });
  }

  create(): void {
    const runScene = this.scene.get('RunScene') as unknown as { getRunState(): RunState };
    this.run = runScene.getRunState();
    this.openedAt = this.time.now;

    this.input.mouse?.disableContextMenu();

    // Static chrome
    this.add.rectangle(GAME_WIDTH / 2, GAME_HEIGHT / 2, GAME_WIDTH, GAME_HEIGHT, 0x000000, 0.85);
    this.add.text(GAME_WIDTH / 2, 24, 'BACKPACK & EQUIPMENT', {
      fontFamily: 'monospace', fontSize: '20px', color: '#ffcc44', fontStyle: 'bold',
    }).setOrigin(0.5);
    this.add.text(GAME_WIDTH / 2, 46,
      '[B] / [ESC] đóng • Kéo thả chuột trái vào ô hợp lệ để trang bị/ghép • Chuột phải: Quản lý Rune & Ghép', {
        fontFamily: 'monospace', fontSize: '11px', color: '#888899',
      }).setOrigin(0.5);

    // Panels
    this.panel(24, 64, 256, 360);
    this.panel(290, 64, 310, 360);
    this.panel(610, 64, 326, 360);
    this.panel(24, 434, 912, 96);

    this.detailText = this.add.text(40, 444, 'Rê chuột lên vật phẩm để xem chi tiết.', {
      fontFamily: 'monospace', fontSize: '12px', color: '#cccccc',
      wordWrap: { width: 880 },
    });
    this.msgText = this.add.text(GAME_WIDTH / 2, 424, '', {
      fontFamily: 'monospace', fontSize: '12px', color: '#ff6644',
    }).setOrigin(0.5);

    this.root = this.add.container(0, 0);

    if (this.input.keyboard) {
      const close = () => this.close();
      this.input.keyboard.addKey(Phaser.Input.Keyboard.KeyCodes.B).on('down', close);
      this.input.keyboard.addKey(Phaser.Input.Keyboard.KeyCodes.ESC).on('down', close);
    }

    // Global drag pointer listeners
    this.input.on('pointermove', (pointer: Phaser.Input.Pointer) => {
      if (this.dragCandidate && !this.isDragging) {
        const dx = pointer.x - this.dragCandidate.startX;
        const dy = pointer.y - this.dragCandidate.startY;
        if (dx * dx + dy * dy > 36) {
          this.isDragging = true;
          this.hasDraggedThisPress = true;
          this.createDragGhost(this.dragCandidate.source.item);
        }
      }
      if (this.isDragging && this.dragGhost) {
        this.dragGhost.setPosition(pointer.x, pointer.y);
      }
    });

    this.input.on('pointerup', (pointer: Phaser.Input.Pointer) => {
      if (this.isDragging && this.dragCandidate) {
        this.handleDrop(this.dragCandidate.source, pointer.x, pointer.y);
        if (this.dragGhost) {
          this.dragGhost.destroy();
          this.dragGhost = null;
        }
        this.dragCandidate = null;
        this.isDragging = false;
        this.time.delayedCall(80, () => {
          this.hasDraggedThisPress = false;
        });
        this.refresh();
      } else if (this.dragCandidate) {
        if (this.dragGhost) {
          this.dragGhost.destroy();
          this.dragGhost = null;
        }
        this.dragCandidate = null;
        this.isDragging = false;
      }
    });

    this.refresh();
  }

  private panel(x: number, y: number, w: number, h: number): void {
    this.add.rectangle(x + w / 2, y + h / 2, w, h, 0x151525, 0.95).setStrokeStyle(1, 0x445566);
  }

  private close(): void {
    if (this.time.now - this.openedAt < 250) return;
    this.scene.resume('RunScene');
    this.scene.stop('InventoryScene');
  }

  private say(message: string): void {
    this.msgText.setText(message);
    this.time.delayedCall(1600, () => this.msgText.setText(''));
  }

  // ============================================================
  //  Drag & Drop Handling
  // ============================================================

  private findDropZone(x: number, y: number): DropZone | null {
    for (const zone of this.dropZones) {
      if (zone.bounds.contains(x, y)) {
        return zone;
      }
    }
    return null;
  }

  private createDragGhost(item: InventoryItem): void {
    if (this.dragGhost) {
      this.dragGhost.destroy();
    }
    this.dragGhost = this.add.container(0, 0).setDepth(200);

    const bg = this.add.rectangle(0, 0, 42, 42, 0x111122, 0.9)
      .setStrokeStyle(2, this.itemBorder(item));
    const icon = this.add.image(0, 0, this.itemIconKey(item)).setScale(1.8);
    this.dragGhost.add([bg, icon]);

    if (item.kind === 'petFood') {
      const countText = this.add.text(17, 17, `x${item.count}`, {
        fontFamily: 'monospace', fontSize: '9px', color: '#ffea44', fontStyle: 'bold'
      }).setOrigin(1, 1);
      this.dragGhost.add(countText);
    } else if (item.kind === 'rune' && item.count && item.count > 1) {
      const countText = this.add.text(17, 17, `x${item.count}`, {
        fontFamily: 'monospace', fontSize: '9px', color: '#44ffea', fontStyle: 'bold'
      }).setOrigin(1, 1);
      this.dragGhost.add(countText);
    }
  }

  private removeSourceItem(source: DragSource): void {
    if (source.type === 'backpack' && source.index !== undefined) {
      this.run.data.inventory[source.index] = null;
    } else if (source.type === 'weapon') {
      this.run.setWeapon(null);
    } else if (source.type === 'gear' && source.slot) {
      delete this.run.data.equippedGear[source.slot];
    } else if (source.type === 'bag') {
      this.run.data.equippedBag = null;
    } else if (source.type === 'pet' && source.slotIndex !== undefined) {
      if (this.run.data.equippedPets) {
        this.run.data.equippedPets[source.slotIndex] = null;
        this.run.data.equippedPet = this.run.data.equippedPets[0];
      }
    }
    this.run.recalculateStats();
  }

  private setSourceItem(source: DragSource, item: InventoryItem): void {
    if (source.type === 'backpack' && source.index !== undefined) {
      this.run.data.inventory[source.index] = item;
    } else if (source.type === 'weapon' && item.kind === 'weapon') {
      this.run.setWeapon(item.weapon);
    } else if (source.type === 'gear' && item.kind === 'gear') {
      this.run.equipGear(item.gear);
    } else if (source.type === 'bag' && item.kind === 'bag') {
      this.run.equipBag(item.bag);
    } else if (source.type === 'pet' && item.kind === 'pet' && source.slotIndex !== undefined) {
      if (this.run.data.equippedPets) {
        this.run.data.equippedPets[source.slotIndex] = item.pet;
        this.run.data.equippedPet = this.run.data.equippedPets[0];
      }
    }
    this.run.recalculateStats();
  }

  private consumeRuneFromSource(source: DragSource): void {
    if (source.type === 'backpack' && source.index !== undefined) {
      const invItem = this.run.data.inventory[source.index];
      if (invItem && invItem.kind === 'rune') {
        const c = invItem.count ?? 1;
        if (c > 1) {
          invItem.count = c - 1;
        } else {
          this.run.data.inventory[source.index] = null;
        }
      }
    }
  }

  private feedPetWithFood(pet: PetItem, foodItem: { kind: 'petFood'; food: PetFoodItem; count: number }, invIndex?: number): void {
    if (!pet.buffs) {
      pet.buffs = { damageMul: 1.0, cooldownMul: 1.0, rangeBonus: 0, critBonus: 0 };
    }
    const food = foodItem.food;
    switch (food.effectType) {
      case 'damage':
        pet.buffs.damageMul = Number((pet.buffs.damageMul + food.effectValue).toFixed(2));
        break;
      case 'cooldown':
        pet.buffs.cooldownMul = Number(Math.max(0.2, pet.buffs.cooldownMul - food.effectValue).toFixed(2));
        break;
      case 'range':
        pet.buffs.rangeBonus += food.effectValue;
        break;
      case 'crit':
        pet.buffs.critBonus += food.effectValue;
        break;
    }
    foodItem.count--;
    if (foodItem.count <= 0 && invIndex !== undefined) {
      this.run.data.inventory[invIndex] = null;
    }
    this.say(`🍗 Đã cho ${pet.name} ăn ${food.name}! Sức mạnh thú cưng đã tăng.`);
  }

  private handleDrop(source: DragSource, x: number, y: number): void {
    // Check if dropped outside all panels -> drop onto floor
    if (x < 20 || x > 940 || y < 60 || y > 540) {
      const runScene = this.scene.get('RunScene') as any;
      if (runScene && runScene.dropItemOnFloor) {
        runScene.dropItemOnFloor(source.item);
      }
      this.removeSourceItem(source);
      this.say(`Đã ném ${this.itemName(source.item)} xuống sàn tàu!`);
      return;
    }

    const zone = this.findDropZone(x, y);
    if (!zone) {
      this.say('Huỷ kéo vật phẩm.');
      return;
    }

    // 1. Drop onto Equipped Weapon Slot
    if (zone.type === 'weapon') {
      if (source.item.kind === 'weapon') {
        if (source.type === 'weapon') return;
        const eqW = this.run.data.equippedWeapon;
        if (eqW && canFuseWeapons(source.item.weapon, eqW)) {
          const res = fuseWeapons(source.item.weapon, eqW);
          if (res) {
            this.run.data.equippedWeapon = res.newWeapon;
            this.removeSourceItem(source);
            const runScene = this.scene.get('RunScene') as any;
            res.leftoverRunes.forEach(r => {
              const ok = this.run.addToInventory({ kind: 'rune', rune: r });
              if (!ok && runScene && runScene.dropItemOnFloor) runScene.dropItemOnFloor({ kind: 'rune', rune: r });
            });
            this.run.recalculateStats();
            this.say(`✨ Ghép thành công! Vũ khí đã nâng lên bậc ${res.newWeapon.rarity}!`);
            return;
          }
        }
        const old = this.run.setWeapon(source.item.weapon);
        this.setSourceItem(source, old ? { kind: 'weapon', weapon: old } : (null as any));
        if (!old) this.removeSourceItem(source);
        this.say(`Đã trang bị vũ khí ${source.item.weapon.name}!`);
        return;
      }
      if (source.item.kind === 'rune') {
        const eqW = this.run.data.equippedWeapon;
        if (!eqW) {
          this.say('⚠️ Chưa trang bị vũ khí để gắn Rune!');
          return;
        }
        if (!this.run.canSocketRuneToWeapon(eqW)) {
          this.say('⚠️ Vũ khí đã đầy ô Rune!');
          return;
        }
        if (this.run.socketRuneToWeaponInstance(eqW, source.item.rune)) {
          this.consumeRuneFromSource(source);
          this.say(`✨ Đã gắn ${source.item.rune.name} vào ${eqW.name}!`);
        }
        return;
      }
      this.say('⚠️ Ô này chỉ dành cho Vũ khí hoặc Rune!');
      return;
    }

    // 2. Drop onto Equipped Gear Slot
    if (zone.type === 'gear' && zone.slot) {
      if (source.item.kind === 'gear' && source.item.gear.slot === zone.slot) {
        if (source.type === 'gear' && source.slot === zone.slot) return;
        const old = this.run.equipGear(source.item.gear);
        this.setSourceItem(source, old ? { kind: 'gear', gear: old } : (null as any));
        if (!old) this.removeSourceItem(source);
        this.say(`Đã trang bị ${source.item.gear.name}!`);
        return;
      }
      if (source.item.kind === 'rune') {
        const g = this.run.data.equippedGear[zone.slot];
        if (!g) {
          this.say('⚠️ Chưa có trang bị ở ô này để gắn Rune!');
          return;
        }
        if (!this.run.canSocketRuneToGear(g)) {
          this.say('⚠️ Trang bị đã đầy ô Rune!');
          return;
        }
        if (this.run.socketRuneToGearInstance(g, source.item.rune)) {
          this.consumeRuneFromSource(source);
          this.say(`✨ Đã gắn ${source.item.rune.name} vào ${g.name}!`);
        }
        return;
      }
      this.say(`⚠️ Ô này chỉ nhận trang bị ${zone.slot} hoặc Rune!`);
      return;
    }

    // 3. Drop onto Equipped Bag Slot
    if (zone.type === 'bag') {
      if (source.item.kind === 'bag') {
        if (source.type === 'bag') return;
        const old = this.run.equipBag(source.item.bag);
        this.setSourceItem(source, old ? { kind: 'bag', bag: old } : (null as any));
        if (!old) this.removeSourceItem(source);
        this.say(`Đã trang bị túi ${source.item.bag.name}!`);
        return;
      }
      this.say('⚠️ Ô này chỉ dành cho Túi đồ!');
      return;
    }

    // 4. Drop onto Equipped Pet Slot
    if (zone.type === 'pet' && zone.slotIndex !== undefined) {
      const targetPet = (this.run.data.equippedPets || [])[zone.slotIndex] || null;

      if (source.item.kind === 'pet') {
        if (source.type === 'pet' && source.slotIndex === zone.slotIndex) return;
        if (targetPet) {
          if (canFusePets(source.item.pet, targetPet)) {
            const fused = fusePets(source.item.pet, targetPet);
            if (fused) {
              this.run.data.equippedPets[zone.slotIndex] = fused;
              this.run.data.equippedPet = this.run.data.equippedPets[0];
              this.removeSourceItem(source);
              this.say(`✨ Ghép thành công! Thú cưng ${fused.name} đã nâng lên bậc ${fused.rarity} và thừa kế toàn bộ thức ăn!`);
              return;
            }
          }
          // Swap pets
          this.run.data.equippedPets[zone.slotIndex] = source.item.pet;
          this.setSourceItem(source, { kind: 'pet', pet: targetPet });
          this.run.data.equippedPet = this.run.data.equippedPets[0];
          this.say(`🐾 Đã xuất trận thú cưng ${source.item.pet.name}!`);
          return;
        } else {
          if (!this.run.data.equippedPets) this.run.data.equippedPets = [null, null, null];
          this.run.data.equippedPets[zone.slotIndex] = source.item.pet;
          this.run.data.equippedPet = this.run.data.equippedPets[0];
          this.removeSourceItem(source);
          this.say(`🐾 Đã xuất trận thú cưng ${source.item.pet.name}!`);
          return;
        }
      }

      if (source.item.kind === 'petFood') {
        if (targetPet) {
          this.feedPetWithFood(targetPet, source.item, source.index);
          return;
        } else {
          this.say('⚠️ Ô này chưa có thú cưng để cho ăn!');
          return;
        }
      }

      this.say('⚠️ Ô này chỉ dành cho Thú cưng hoặc Thức ăn!');
      return;
    }

    // 5. Drop onto Backpack Slot
    if (zone.type === 'backpack' && zone.index !== undefined) {
      const destIndex = zone.index;
      if (source.type === 'backpack' && source.index === destIndex) return;

      const destItem = this.run.data.inventory[destIndex];

      if (!destItem) {
        // Move into empty backpack slot
        this.run.data.inventory[destIndex] = source.item;
        this.removeSourceItem(source);
        if (source.type !== 'backpack') {
          this.say(`Đã tháo ${this.itemName(source.item)} vào túi đồ.`);
        }
        return;
      }

      // Occupied backpack slot: check feeding, fusion, socketing, stacking, or swapping
      if (source.item.kind === 'petFood' && destItem.kind === 'pet') {
        this.feedPetWithFood(destItem.pet, source.item, source.index);
        return;
      }

      if (source.item.kind === 'pet' && destItem.kind === 'pet') {
        if (canFusePets(source.item.pet, destItem.pet)) {
          const fused = fusePets(source.item.pet, destItem.pet);
          if (fused) {
            this.run.data.inventory[destIndex] = { kind: 'pet', pet: fused };
            this.removeSourceItem(source);
            this.say(`✨ Ghép thành công! Thú cưng ${fused.name} đã nâng lên bậc ${fused.rarity} và thừa kế toàn bộ thức ăn!`);
            return;
          }
        }
      }

      if (source.item.kind === 'weapon' && destItem.kind === 'weapon') {
        if (canFuseWeapons(source.item.weapon, destItem.weapon)) {
          const res = fuseWeapons(source.item.weapon, destItem.weapon);
          if (res) {
            this.run.data.inventory[destIndex] = { kind: 'weapon', weapon: res.newWeapon };
            this.removeSourceItem(source);
            const runScene = this.scene.get('RunScene') as any;
            res.leftoverRunes.forEach(r => {
              const ok = this.run.addToInventory({ kind: 'rune', rune: r });
              if (!ok && runScene && runScene.dropItemOnFloor) runScene.dropItemOnFloor({ kind: 'rune', rune: r });
            });
            this.run.recalculateStats();
            this.say(`✨ Ghép thành công! Vũ khí đã nâng lên bậc ${res.newWeapon.rarity}!`);
            return;
          }
        }
      }

      if (source.item.kind === 'rune' && destItem.kind === 'weapon') {
        if (!this.run.canSocketRuneToWeapon(destItem.weapon)) {
          this.say('⚠️ Ô rune của vũ khí đã đầy!');
          return;
        }
        if (this.run.socketRuneToWeaponInstance(destItem.weapon, source.item.rune)) {
          this.consumeRuneFromSource(source);
          this.say(`✨ Đã gắn ${source.item.rune.name} vào ${destItem.weapon.name}!`);
          return;
        }
      }

      if (source.item.kind === 'rune' && destItem.kind === 'gear') {
        if (!this.run.canSocketRuneToGear(destItem.gear)) {
          this.say('⚠️ Ô rune của trang bị đã đầy!');
          return;
        }
        if (this.run.socketRuneToGearInstance(destItem.gear, source.item.rune)) {
          this.consumeRuneFromSource(source);
          this.say(`✨ Đã gắn ${source.item.rune.name} vào ${destItem.gear.name}!`);
          return;
        }
      }

      if (source.item.kind === 'rune' && destItem.kind === 'rune' && source.item.rune.id === destItem.rune.id && source.item.rune.rarity === destItem.rune.rarity) {
        const sCount = source.item.count ?? 1;
        const dCount = destItem.count ?? 1;
        const canAdd = Math.min(sCount, 10 - dCount);
        if (canAdd > 0) {
          destItem.count = dCount + canAdd;
          const remainder = sCount - canAdd;
          if (remainder <= 0) {
            this.removeSourceItem(source);
          } else {
            source.item.count = remainder;
          }
          this.say(`✨ Đã cộng dồn ${destItem.rune.name} (x${destItem.count})!`);
          return;
        } else {
          this.say('⚠️ Ngăn chứa đã đầy stack (10)!');
        }
      }

      if (source.item.kind === 'petFood' && destItem.kind === 'petFood' && source.item.food.id === destItem.food.id) {
        const sCount = source.item.count;
        const dCount = destItem.count;
        const canAdd = Math.min(sCount, 10 - dCount);
        if (canAdd > 0) {
          destItem.count = dCount + canAdd;
          const remainder = sCount - canAdd;
          if (remainder <= 0) {
            this.removeSourceItem(source);
          } else {
            source.item.count = remainder;
          }
          this.say(`🍗 Đã cộng dồn ${destItem.food.name} (x${destItem.count})!`);
          return;
        } else {
          this.say('⚠️ Ngăn chứa đã đầy stack (10)!');
        }
      }

      // Swapping items
      if (source.type === 'backpack') {
        this.run.data.inventory[destIndex] = source.item;
        this.run.data.inventory[source.index!] = destItem;
        return;
      }

      if (source.type === 'weapon' && destItem.kind === 'weapon') {
        this.run.setWeapon(destItem.weapon);
        this.run.data.inventory[destIndex] = source.item;
        this.say(`Đã đổi vũ khí!`);
        return;
      }

      if (source.type === 'gear' && destItem.kind === 'gear' && destItem.gear.slot === source.slot) {
        this.run.equipGear(destItem.gear);
        this.run.data.inventory[destIndex] = source.item;
        this.say(`Đã đổi trang bị!`);
        return;
      }

      if (source.type === 'bag' && destItem.kind === 'bag') {
        this.run.equipBag(destItem.bag);
        this.run.data.inventory[destIndex] = source.item;
        this.say(`Đã đổi túi đồ!`);
        return;
      }

      if (source.type === 'pet' && destItem.kind === 'pet') {
        this.run.data.equippedPets[source.slotIndex!] = destItem.pet;
        this.run.data.inventory[destIndex] = source.item;
        this.run.data.equippedPet = this.run.data.equippedPets[0];
        this.say(`Đã đổi thú cưng!`);
        return;
      }

      this.say('⚠️ Không thể hoán đổi hai vật phẩm khác loại này!');
    }
  }

  // ============================================================
  //  Rendering
  // ============================================================

  private refresh(): void {
    this.root.removeAll(true);
    this.dropZones = [];

    if (this.inspectedTarget) {
      this.detailText.setStyle({ wordWrap: { width: 440 } });
    } else {
      this.detailText.setStyle({ wordWrap: { width: 880 } });
    }
    this.drawStats();
    this.drawEquipped();
    this.drawBackpack();
    this.drawRuneInspector();
  }

  private text(x: number, y: number, str: string, size: number, color: string, bold = false): Phaser.GameObjects.Text {
    const t = this.add.text(x, y, str, {
      fontFamily: 'monospace', fontSize: `${size}px`, color, fontStyle: bold ? 'bold' : 'normal',
    });
    this.root.add(t);
    return t;
  }

  private drawStats(): void {
    const d = this.run.data;
    const s = d.playerStats;
    const w = d.weaponStats;
    const perHit = Math.floor(w.damage * s.damage);
    const attacksPerSec = (1000 / (w.cooldown / s.attackSpeed)).toFixed(2);
    const crit = Math.round((s.critChance + w.critChance) * 100);

    this.text(38, 74, 'CHARACTER STATS', 13, '#ffcc44', true);
    const lines = [
      `Level          ${d.level}`,
      `Carriage       ${d.currentCarriage}`,
      `Cleared        ${d.carriagesCleared}`,
      '',
      `HP             ${Math.ceil(s.currentHp)} / ${s.maxHp}`,
      `Damage mult    x${s.damage.toFixed(2)}`,
      `Dmg per hit    ${perHit}`,
      `Attack speed   ${attacksPerSec}/s`,
      `Move speed     ${Math.round(s.speed)}`,
      `Crit chance    ${crit}%`,
      `Crit damage    x${s.critMultiplier.toFixed(2)}`,
      `Life steal     ${Math.round(s.lifeSteal * 100)}%`,
      `Projectiles    ${s.projectileCount}`,
      `Piercing       ${s.piercingCount + w.piercingCount}`,
    ];
    this.text(38, 98, lines.join('\n'), 11, '#dddddd').setLineSpacing(4);
  }

  private drawEquipped(): void {
    this.text(304, 72, 'EQUIPPED GEAR', 12, '#ffcc44', true);
    const d = this.run.data;

    GEAR_SLOT_ROWS.forEach((row, i) => {
      const cx = 328;
      const cy = 96 + i * 40;
      let item: InventoryItem | null = null;
      let dragSrc: DragSource | undefined;

      if (row.slot === EquipmentSlot.WEAPON) {
        if (d.equippedWeapon) {
          item = { kind: 'weapon', weapon: d.equippedWeapon };
          dragSrc = { type: 'weapon', item };
        }
      } else if (row.slot === EquipmentSlot.BAG) {
        if (d.equippedBag) {
          item = { kind: 'bag', bag: d.equippedBag };
          dragSrc = { type: 'bag', item };
        }
      } else {
        const g = d.equippedGear[row.slot];
        if (g) {
          item = { kind: 'gear', gear: g };
          dragSrc = { type: 'gear', slot: row.slot, item };
        }
      }

      this.dropZones.push({
        bounds: new Phaser.Geom.Rectangle(cx - 17, cy - 17, 34, 34),
        type: row.slot === EquipmentSlot.WEAPON ? 'weapon' : row.slot === EquipmentSlot.BAG ? 'bag' : 'gear',
        slot: row.slot,
      });

      this.text(cx + 28, cy - 14, row.label, 9, '#888899');
      const title = item ? this.itemName(item) : (row.slot === EquipmentSlot.WEAPON ? 'Bare fists' : '— empty —');
      this.text(cx + 28, cy - 3, title, 10, item ? this.itemColor(item) : '#666677', !!item);

      // Subtitle line (durability, runes, or skills)
      let sub = '';
      if (item?.kind === 'weapon') {
        const maxSockets = getMaxRuneSockets(item.weapon.rarity);
        const runes = item.weapon.socketedRunes ?? (item.weapon.socketedRune ? [item.weapon.socketedRune] : []);
        sub = `DUR ${item.weapon.durability}/${item.weapon.maxDurability} • Runes: ${runes.length}/${maxSockets}`;
        if (runes.length > 0) {
          sub += ` [${runes.map(r => r.name.split(' ')[0]).join(', ')}]`;
        }
        if (item.weapon.activeSkill) sub += ` • [R-Click Skill]`;
      } else if (item?.kind === 'gear') {
        const maxSockets = getMaxRuneSockets(item.gear.rarity ?? 'COMMON');
        const runes = item.gear.socketedRunes ?? (item.gear.socketedRune ? [item.gear.socketedRune] : []);
        const durPrefix = item.gear.durability !== undefined ? `DUR ${item.gear.durability}/${item.gear.maxDurability} • ` : '';
        sub = `${durPrefix}Runes: ${runes.length}/${maxSockets}`;
        if (runes.length > 0) {
          sub += ` [${runes.map(r => r.name.split(' ')[0]).join(', ')}]`;
        }
        if (item.gear.activeSkill) {
          const keyLabel = GEAR_HOTKEY_LABEL[item.gear.slot] || 'Skill';
          sub += ` • [${keyLabel}: ${item.gear.activeSkill.name}]`;
        }
      } else if (item?.kind === 'bag') {
        sub = `${item.bag.capacity} slots • ${item.bag.buffDesc}`;
      }
      if (sub) {
        this.text(cx + 28, cy + 9, sub, 8, '#88ddaa');
      }

      this.drawCell(cx, cy, 34, item, (pointer) => {
        if (!item) return;

        // Right-click: Inspect sockets for weapon or gear
        if (pointer.rightButtonDown() || pointer.button === 2) {
          if (item.kind === 'weapon') {
            this.inspectedTarget = this.inspectedTarget?.item === item.weapon ? null : { kind: 'weapon', item: item.weapon };
            this.refresh();
            return;
          }
          if (item.kind === 'gear') {
            this.inspectedTarget = this.inspectedTarget?.item === item.gear ? null : { kind: 'gear', item: item.gear };
            this.refresh();
            return;
          }
        }

        // Left-click: Unequip
        let ok = true;
        if (row.slot === EquipmentSlot.WEAPON) {
          if (this.inspectedTarget?.item === d.equippedWeapon) this.inspectedTarget = null;
          ok = this.run.unequipWeapon();
        } else if (row.slot === EquipmentSlot.BAG) {
          ok = this.run.unequipBag();
        } else {
          if (this.inspectedTarget?.item === d.equippedGear[row.slot]) this.inspectedTarget = null;
          ok = this.run.unequipGear(row.slot);
        }
        if (!ok) this.say('Backpack is full!');
        this.refresh();
      }, item, dragSrc);
    });

    // === 3 PET COMPANIONS SLOTS ===
    this.text(304, 340, 'PET COMPANIONS (TỐI ĐA 3 PET ĐỒNG HÀNH)', 10, '#ffcc44', true);
    const pets = this.run.data.equippedPets || [null, null, null];
    const petSlots = [
      { cx: 338, cy: 382, label: 'PET 1' },
      { cx: 440, cy: 382, label: 'PET 2' },
      { cx: 542, cy: 382, label: 'PET 3' },
    ];

    petSlots.forEach((slotInfo, sIdx) => {
      const pet = pets[sIdx] || null;
      const petItem: InventoryItem | null = pet ? { kind: 'pet', pet } : null;
      const dragSrc: DragSource | undefined = petItem ? { type: 'pet', slotIndex: sIdx, item: petItem } : undefined;

      this.dropZones.push({
        bounds: new Phaser.Geom.Rectangle(slotInfo.cx - 18, slotInfo.cy - 18, 36, 36),
        type: 'pet',
        slotIndex: sIdx,
      });

      this.text(slotInfo.cx - 16, slotInfo.cy - 24, slotInfo.label, 9, '#888899', true);

      this.drawCell(slotInfo.cx, slotInfo.cy, 36, petItem, (pointer) => {
        if (!pet) return;

        // Right-click: Inspect pet
        if (pointer.rightButtonDown() || pointer.button === 2) {
          this.inspectedTarget = this.inspectedTarget?.item === pet ? null : { kind: 'pet', item: pet, slotIndex: sIdx };
          this.refresh();
          return;
        }

        // Left-click: Unequip
        const ok = this.run.unequipPet(sIdx);
        if (!ok) {
          this.say('Backpack is full!');
        } else {
          this.say(`Đã tháo ${pet.name} về túi đồ!`);
        }
        this.refresh();
      }, petItem, dragSrc);

      const pName = pet ? pet.name : '— trống —';
      const pColor = pet ? ((RARITY_COLOR_CSS as Record<string, string>)[pet.rarity] || '#ffffff') : '#666677';
      const shortName = pName.length > 13 ? pName.substring(0, 11) + '..' : pName;
      this.text(slotInfo.cx - 20, slotInfo.cy + 20, shortName, 8, pColor);
      if (pet) {
        this.text(slotInfo.cx - 20, slotInfo.cy + 30, `[${pet.role}]`, 7, '#88ddaa');
      }
    });
  }

  private drawBackpack(): void {
    const d = this.run.data;
    const used = d.inventory.filter(s => s !== null).length;
    this.text(624, 74, `BACKPACK  (${used}/${d.inventoryCapacity})`, 13, '#ffcc44', true);

    const cap = d.inventoryCapacity;
    let cols = 3;
    let cell = 62;
    let gap = 8;

    if (cap > 12) {
      cols = 4;
      cell = 56;
      gap = 6;
    } else if (cap > 9) {
      cols = 3;
      cell = 60;
      gap = 7;
    }

    const originX = 626;
    const originY = 98;

    for (let i = 0; i < cap; i++) {
      const item = d.inventory[i] || null;
      const col = i % cols;
      const row = Math.floor(i / cols);
      const cx = originX + col * (cell + gap) + cell / 2;
      const cy = originY + row * (cell + gap) + cell / 2;
      const dragSrc: DragSource | undefined = item ? { type: 'backpack', index: i, item } : undefined;

      this.dropZones.push({
        bounds: new Phaser.Geom.Rectangle(cx - cell / 2, cy - cell / 2, cell, cell),
        type: 'backpack',
        index: i,
      });

      this.drawCell(cx, cy, cell, item, (pointer) => {
        if (!item) return;

        // 1. Shift + Right Click: Instantly discard item to floor
        if ((pointer.rightButtonDown() || pointer.button === 2) && pointer.event?.shiftKey) {
          const runScene = this.scene.get('RunScene') as any;
          if (runScene && runScene.dropItemOnFloor) {
            runScene.dropItemOnFloor(item);
          }
          this.run.discardFromInventory(i);
          this.say(`Đã ném ${this.itemName(item)} xuống sàn tàu!`);
          if (this.inspectedTarget?.invIndex === i) this.inspectedTarget = null;
          this.refresh();
          return;
        }

        // 2. Right Click: Open inspector for weapon, gear, or pet
        if (pointer.rightButtonDown() || pointer.button === 2) {
          if (item.kind === 'weapon') {
            this.inspectedTarget = (this.inspectedTarget?.item === item.weapon) ? null : { kind: 'weapon', item: item.weapon, invIndex: i };
            this.refresh();
            return;
          }
          if (item.kind === 'gear') {
            this.inspectedTarget = (this.inspectedTarget?.item === item.gear) ? null : { kind: 'gear', item: item.gear, invIndex: i };
            this.refresh();
            return;
          }
          if (item.kind === 'pet') {
            this.inspectedTarget = (this.inspectedTarget?.item === item.pet) ? null : { kind: 'pet', item: item.pet, invIndex: i };
            this.refresh();
            return;
          }

          // Non-socketable items (bag, rune, petFood): Discard to floor on right-click
          const runScene = this.scene.get('RunScene') as any;
          if (runScene && runScene.dropItemOnFloor) {
            runScene.dropItemOnFloor(item);
          }
          this.run.discardFromInventory(i);
          this.say(`Đã ném ${this.itemName(item)} xuống sàn tàu!`);
          this.refresh();
          return;
        }

        // 3. Left Click on petFood: Feed first equipped pet!
        if (item.kind === 'petFood') {
          const activePets = (this.run.data.equippedPets || []).filter((p: PetItem | null): p is PetItem => p !== null);
          if (activePets.length === 0) {
            this.say('⚠️ Chưa trang bị Thú cưng nào để cho ăn! Kéo vào thú cưng trong túi hoặc xuất trận trước.');
            return;
          }
          this.feedPetWithFood(activePets[0], item, i);
          this.refresh();
          return;
        }

        // 4. Left Click on Rune: socket into inspected target OR default directly to equipped weapon!
        if (item.kind === 'rune') {
          if (this.inspectedTarget) {
            if (this.inspectedTarget.kind === 'weapon') {
              const w = this.inspectedTarget.item as WeaponItem;
              if (!this.run.canSocketRuneToWeapon(w)) {
                const max = getMaxRuneSockets(w.rarity);
                this.say(`⚠️ Vũ khí ${w.name} đã đầy ô Rune (${max}/${max})! Chuột phải để tháo.`);
                return;
              }
              const ok = this.run.socketRuneToWeaponInstance(w, item.rune);
              if (ok) {
                const c = item.count ?? 1;
                if (c > 1) {
                  item.count = c - 1;
                } else {
                  this.run.data.inventory[i] = null;
                }
                this.say(`✨ Đã gắn ${item.rune.name} vào ${w.name}!`);
                this.refresh();
                return;
              }
            } else if (this.inspectedTarget.kind === 'gear') {
              const g = this.inspectedTarget.item as EquipmentConfig;
              if (!this.run.canSocketRuneToGear(g)) {
                const max = getMaxRuneSockets(g.rarity ?? 'COMMON');
                this.say(`⚠️ Trang bị ${g.name} đã đầy ô Rune (${max}/${max})! Chuột phải để tháo.`);
                return;
              }
              const ok = this.run.socketRuneToGearInstance(g, item.rune);
              if (ok) {
                const c = item.count ?? 1;
                if (c > 1) {
                  item.count = c - 1;
                } else {
                  this.run.data.inventory[i] = null;
                }
                this.say(`✨ Đã gắn ${item.rune.name} vào ${g.name}!`);
                this.refresh();
                return;
              }
            }
          }

          // If NO target is inspected, default directly to the equipped weapon!
          const eqW = this.run.data.equippedWeapon;
          if (!eqW) {
            this.say('⚠️ Chưa trang bị vũ khí để gắn Rune! Hãy trang bị vũ khí trước.');
            return;
          }
          if (!this.run.canSocketRuneToWeapon(eqW)) {
            const max = getMaxRuneSockets(eqW.rarity);
            this.say(`⚠️ Vũ khí ${eqW.name} đã đầy ô Rune (${max}/${max})! Chuột phải vũ khí để tháo.`);
            return;
          }
          const ok = this.run.socketRuneToWeaponInstance(eqW, item.rune);
          if (ok) {
            const c = item.count ?? 1;
            if (c > 1) {
              item.count = c - 1;
            } else {
              this.run.data.inventory[i] = null;
            }
            this.inspectedTarget = { kind: 'weapon', item: eqW };
            this.say(`✨ Đã gắn ${item.rune.name} vào ${eqW.name}!`);
            this.refresh();
            return;
          }
          return;
        }

        // 5. Left Click on pet: Equip to first open slot or slot 0 (duplicate pets allowed!)
        if (item.kind === 'pet') {
          this.run.equipFromInventory(i);
          this.say(`🐾 Đã xuất trận thú cưng ${item.pet.name}!`);
          this.refresh();
          return;
        }

        // Default Left Click: Equip item (weapon, gear, bag)
        this.run.equipFromInventory(i);
        this.refresh();
      }, item, dragSrc);
    }
  }

  /** One square slot. `hoverItem` drives the detail panel. */
  private drawCell(
    cx: number,
    cy: number,
    size: number,
    item: InventoryItem | null,
    onClick: (pointer: Phaser.Input.Pointer) => void,
    hoverItem: InventoryItem | null,
    dragSrc?: DragSource
  ): void {
    const isInspected = item && this.inspectedTarget && (
      (item.kind === 'weapon' && this.inspectedTarget.item === item.weapon) ||
      (item.kind === 'gear' && this.inspectedTarget.item === item.gear) ||
      (item.kind === 'pet' && this.inspectedTarget.item === item.pet)
    );

    const border = isInspected ? 0xffea44 : (item ? this.itemBorder(item) : 0x2a2a3e);
    const bg = this.add.rectangle(cx, cy, size, size, 0x111120, 0.95)
      .setStrokeStyle(isInspected ? 2.5 : 1.5, border)
      .setInteractive({ useHandCursor: !!item });
    this.root.add(bg);

    if (item) {
      const scale = size > 45 ? 2.2 : 1.7;
      const icon = this.add.image(cx, cy, this.itemIconKey(item)).setScale(scale);
      this.root.add(icon);

      // Stack count for pet food and runes
      if (item.kind === 'petFood') {
        const countText = this.add.text(cx + size / 2 - 4, cy + size / 2 - 4, `x${item.count}`, {
          fontFamily: 'monospace', fontSize: '9px', color: '#ffea44', fontStyle: 'bold'
        }).setOrigin(1, 1);
        this.root.add(countText);
      } else if (item.kind === 'rune' && item.count && item.count > 1) {
        const countText = this.add.text(cx + size / 2 - 4, cy + size / 2 - 4, `x${item.count}`, {
          fontFamily: 'monospace', fontSize: '9px', color: '#44ffea', fontStyle: 'bold'
        }).setOrigin(1, 1);
        this.root.add(countText);
      }

      // Durability bar for weapons and gear
      if (item.kind === 'weapon' || (item.kind === 'gear' && item.gear.durability !== undefined)) {
        const dur = item.kind === 'weapon' ? item.weapon.durability : item.gear.durability!;
        const maxDur = item.kind === 'weapon' ? item.weapon.maxDurability : (item.gear.maxDurability || dur);
        const barW = size - 8;
        const barH = 3;
        const barX = cx - barW / 2;
        const barY = cy + size / 2 - 5;
        const ratio = Math.max(0, Math.min(1, dur / maxDur));
        const color = ratio > 0.5 ? 0x44dd88 : ratio > 0.2 ? 0xffcc44 : 0xff4444;

        const barBg = this.add.rectangle(barX + barW / 2, barY, barW, barH, 0x000000, 0.8);
        const barFill = this.add.rectangle(barX, barY, barW * ratio, barH, color).setOrigin(0, 0.5);
        this.root.add([barBg, barFill]);
      }

      // Socketed runes indicator gem pips
      const socketedRunes = (item.kind === 'weapon')
        ? (item.weapon.socketedRunes ?? (item.weapon.socketedRune ? [item.weapon.socketedRune] : []))
        : (item.kind === 'gear')
          ? (item.gear.socketedRunes ?? (item.gear.socketedRune ? [item.gear.socketedRune] : []))
          : [];
      if (socketedRunes.length > 0) {
        socketedRunes.forEach((r, rIdx) => {
          const pipX = cx - size / 2 + 7 + rIdx * 8;
          const pipY = cy - size / 2 + 7;
          const pipColor = RARITY_COLOR_HEX[r.rarity] || 0x44ffaa;
          const pip = this.add.circle(pipX, pipY, 2.5, pipColor).setStrokeStyle(1, 0xffffff);
          this.root.add(pip);
        });
      }
    }

    bg.on('pointerover', () => {
      bg.setStrokeStyle(2.5, isInspected ? 0xffea44 : 0xffffff);
      if (hoverItem) {
        this.detailText.setText(this.describe(hoverItem));
      }
    });
    bg.on('pointerout', () => bg.setStrokeStyle(isInspected ? 2.5 : 1.5, border));

    bg.on('pointerdown', (pointer: Phaser.Input.Pointer) => {
      if (pointer.rightButtonDown() || pointer.button === 2) {
        onClick(pointer);
        return;
      }
      if (item && dragSrc) {
        this.dragCandidate = { source: dragSrc, startX: pointer.x, startY: pointer.y };
        this.isDragging = false;
        this.hasDraggedThisPress = false;
      }
    });

    bg.on('pointerup', (pointer: Phaser.Input.Pointer) => {
      if (this.hasDraggedThisPress) return;
      if (pointer.button === 0) {
        onClick(pointer);
      }
    });
  }

  private findFusionCandidate(targetWeapon: WeaponItem): { weapon: WeaponItem; location: 'equipped' | 'inventory'; invIndex?: number } | null {
    const d = this.run.data;
    if (d.equippedWeapon && d.equippedWeapon.uid !== targetWeapon.uid && canFuseWeapons(targetWeapon, d.equippedWeapon)) {
      return { weapon: d.equippedWeapon, location: 'equipped' };
    }
    for (let idx = 0; idx < d.inventory.length; idx++) {
      const item = d.inventory[idx];
      if (item && item.kind === 'weapon' && item.weapon.uid !== targetWeapon.uid && canFuseWeapons(targetWeapon, item.weapon)) {
        return { weapon: item.weapon, location: 'inventory', invIndex: idx };
      }
    }
    return null;
  }

  private findPetFusionCandidate(targetPet: PetItem): { pet: PetItem; location: 'equipped' | 'inventory'; invIndex?: number; slotIndex?: number } | null {
    const d = this.run.data;
    const pets = d.equippedPets || [];
    for (let s = 0; s < pets.length; s++) {
      const p = pets[s];
      if (p && p.uid !== targetPet.uid && canFusePets(targetPet, p)) {
        return { pet: p, location: 'equipped', slotIndex: s };
      }
    }
    for (let idx = 0; idx < d.inventory.length; idx++) {
      const item = d.inventory[idx];
      if (item && item.kind === 'pet' && item.pet.uid !== targetPet.uid && canFusePets(targetPet, item.pet)) {
        return { pet: item.pet, location: 'inventory', invIndex: idx };
      }
    }
    return null;
  }

  private drawRuneInspector(): void {
    if (!this.inspectedTarget) return;

    const target = this.inspectedTarget;
    const startX = 480;
    const startY = 438;

    // === PET INSPECTOR ===
    if (target.kind === 'pet') {
      const p = target.item as PetItem;
      const name = p.name;
      const rarity = p.rarity;

      this.text(startX, startY + 4, `THÚ CƯNG: ${name} [${rarity}] (${p.role})`, 11, '#ffcc44', true);

      if (target.invIndex !== undefined) {
        const discardBtn = this.text(startX + 285, startY + 4, '[🗑️ Vứt bỏ]', 10, '#ff4444', true);
        discardBtn.setInteractive({ useHandCursor: true });
        discardBtn.on('pointerover', () => discardBtn.setColor('#ff9999'));
        discardBtn.on('pointerout', () => discardBtn.setColor('#ff4444'));
        discardBtn.on('pointerdown', () => {
          const discardedItem = this.run.data.inventory[target.invIndex!];
          if (discardedItem) {
            const runScene = this.scene.get('RunScene') as any;
            if (runScene && runScene.dropItemOnFloor) {
              runScene.dropItemOnFloor(discardedItem);
            }
          }
          this.run.discardFromInventory(target.invIndex!);
          this.say(`Đã ném ${name} xuống sàn tàu!`);
          this.inspectedTarget = null;
          this.refresh();
        });
      }

      const closeBtn = this.text(startX + 380, startY + 4, '[X Đóng]', 10, '#aaaaaa', true);
      closeBtn.setInteractive({ useHandCursor: true });
      closeBtn.on('pointerdown', () => {
        this.inspectedTarget = null;
        this.refresh();
      });

      let extraY = 18;
      const petCandidate = this.findPetFusionCandidate(p);
      if (petCandidate) {
        const nextRarity = getNextRarity(p.rarity);
        const fuseBtn = this.text(startX, startY + extraY, `[✨ GHÉP LÊN BẬC ${nextRarity}!]`, 10, '#00ffcc', true);
        fuseBtn.setInteractive({ useHandCursor: true });
        fuseBtn.on('pointerover', () => fuseBtn.setColor('#ffffff'));
        fuseBtn.on('pointerout', () => fuseBtn.setColor('#00ffcc'));
        fuseBtn.on('pointerdown', () => {
          const fused = fusePets(p, petCandidate.pet);
          if (!fused) return;

          if (petCandidate.location === 'equipped' && petCandidate.slotIndex !== undefined) {
            this.run.data.equippedPets[petCandidate.slotIndex] = null;
          } else if (petCandidate.invIndex !== undefined) {
            this.run.data.inventory[petCandidate.invIndex] = null;
          }

          if (target.invIndex !== undefined) {
            this.run.data.inventory[target.invIndex] = { kind: 'pet', pet: fused };
          } else if (target.slotIndex !== undefined) {
            this.run.data.equippedPets[target.slotIndex] = fused;
          }
          this.run.data.equippedPet = this.run.data.equippedPets[0];

          this.inspectedTarget = { kind: 'pet', item: fused, invIndex: target.invIndex, slotIndex: target.slotIndex };
          this.say(`✨ Ghép thành công! Thú cưng đã lên bậc ${fused.rarity} và thừa kế toàn bộ thức ăn!`);
          this.refresh();
        });
        extraY += 16;
      }

      const buffs = p.buffs || { damageMul: 1.0, cooldownMul: 1.0, rangeBonus: 0, critBonus: 0 };
      const buffText = `Chỉ số: Dmg x${buffs.damageMul.toFixed(2)} • CD x${buffs.cooldownMul.toFixed(2)} • Range +${buffs.rangeBonus} • Crit +${buffs.critBonus}%\nKéo Thức ăn vào đây hoặc kéo 2 Pet cùng loại để ghép!`;
      this.text(startX, startY + extraY, buffText, 9, '#88ddaa');
      return;
    }

    // === WEAPON OR GEAR INSPECTOR ===
    const isWeapon = target.kind === 'weapon';
    const item = target.item as (WeaponItem | EquipmentConfig);
    const name = item.name;
    const rarity = (item.rarity ?? 'COMMON');
    const max = getMaxRuneSockets(rarity);
    const runes = item.socketedRunes ?? (item.socketedRune ? [item.socketedRune] : []);

    this.text(startX, startY + 4, `SOCKETS: ${name} [${rarity}] (${runes.length}/${max})`, 11, '#ffcc44', true);

    // [🗑️ Vứt bỏ] button if item is in backpack
    if (target.invIndex !== undefined) {
      const discardBtn = this.text(startX + 285, startY + 4, '[🗑️ Vứt bỏ]', 10, '#ff4444', true);
      discardBtn.setInteractive({ useHandCursor: true });
      discardBtn.on('pointerover', () => discardBtn.setColor('#ff9999'));
      discardBtn.on('pointerout', () => discardBtn.setColor('#ff4444'));
      discardBtn.on('pointerdown', () => {
        const discardedItem = this.run.data.inventory[target.invIndex!];
        if (discardedItem) {
          const runScene = this.scene.get('RunScene') as any;
          if (runScene && runScene.dropItemOnFloor) {
            runScene.dropItemOnFloor(discardedItem);
          }
        }
        this.run.discardFromInventory(target.invIndex!);
        this.say(`Đã ném ${name} xuống sàn tàu!`);
        this.inspectedTarget = null;
        this.refresh();
      });
    }

    // [X Đóng] button
    const closeBtn = this.text(startX + 380, startY + 4, '[X Đóng]', 10, '#aaaaaa', true);
    closeBtn.setInteractive({ useHandCursor: true });
    closeBtn.on('pointerdown', () => {
      this.inspectedTarget = null;
      this.refresh();
    });

    let extraY = 18;
    // [✨ GHÉP VŨ KHÍ] button if weapon has duplicate match!
    if (isWeapon) {
      const w = item as WeaponItem;
      const candidate = this.findFusionCandidate(w);
      if (candidate) {
        const nextRarity = getNextRarity(w.rarity);
        const fuseBtn = this.text(startX, startY + extraY, `[✨ GHÉP LÊN BẬC ${nextRarity}!]`, 10, '#00ffcc', true);
        fuseBtn.setInteractive({ useHandCursor: true });
        fuseBtn.on('pointerover', () => fuseBtn.setColor('#ffffff'));
        fuseBtn.on('pointerout', () => fuseBtn.setColor('#00ffcc'));
        fuseBtn.on('pointerdown', () => {
          const res = fuseWeapons(w, candidate.weapon);
          if (!res) return;
          const { newWeapon, leftoverRunes } = res;

          // Remove candidate weapon
          if (candidate.location === 'equipped') {
            this.run.data.equippedWeapon = null;
          } else if (candidate.invIndex !== undefined) {
            this.run.data.inventory[candidate.invIndex] = null;
          }

          // Replace target weapon with newWeapon
          if (target.invIndex !== undefined) {
            this.run.data.inventory[target.invIndex] = { kind: 'weapon', weapon: newWeapon };
          } else {
            this.run.data.equippedWeapon = newWeapon;
          }

          // Handle leftover runes
          const runScene = this.scene.get('RunScene') as any;
          leftoverRunes.forEach(rune => {
            const added = this.run.addToInventory({ kind: 'rune', rune });
            if (!added && runScene && runScene.dropItemOnFloor) {
              runScene.dropItemOnFloor({ kind: 'rune', rune });
            }
          });

          this.run.recalculateStats();
          this.inspectedTarget = { kind: 'weapon', item: newWeapon, invIndex: target.invIndex };
          this.say(`✨ Ghép thành công! Vũ khí đã nâng lên bậc ${newWeapon.rarity}!`);
          this.refresh();
        });
        extraY += 15;
      }
    }

    this.text(startX, startY + extraY, 'Click rune để tháo ra túi đồ • Click hoặc Kéo rune vào ô để gắn:', 9, '#8888aa');

    for (let sIdx = 0; sIdx < max; sIdx++) {
      const socketX = startX + 22 + sIdx * 52;
      const socketY = startY + extraY + 26;
      const rune = runes[sIdx] || null;

      const border = rune ? RARITY_COLOR_HEX[rune.rarity] : 0x444455;
      const bg = this.add.rectangle(socketX, socketY, 36, 36, 0x0d0d18, 1).setStrokeStyle(1.5, border);
      this.root.add(bg);

      if (rune) {
        const icon = this.add.image(socketX, socketY, rune.spriteKey).setScale(1.7);
        this.root.add(icon);

        bg.setInteractive({ useHandCursor: true });
        bg.on('pointerover', () => {
          bg.setStrokeStyle(2.5, 0xffffff);
          this.detailText.setText(`[SOCKETED RUNE ${sIdx + 1}/${max}]: ${rune.name} [${rune.rarity}]\n${rune.description}\nClick để tháo rune về túi đồ.`);
        });
        bg.on('pointerout', () => bg.setStrokeStyle(1.5, border));
        bg.on('pointerdown', () => {
          let ok = false;
          if (isWeapon) {
            ok = this.run.unsocketRuneFromWeaponInstance(item as WeaponItem, sIdx);
          } else {
            ok = this.run.unsocketRuneFromGearInstance(item as EquipmentConfig, sIdx);
          }
          if (ok) {
            this.say(`Đã tháo ${rune.name} về túi đồ!`);
          } else {
            this.say('Túi đồ đã đầy! Không thể tháo rune.');
          }
          this.refresh();
        });
      } else {
        const plus = this.text(socketX - 4, socketY - 8, '+', 14, '#555566', true);
        this.root.add(plus);
        bg.setInteractive({ useHandCursor: false });
        bg.on('pointerover', () => {
          bg.setStrokeStyle(2, 0x888899);
          this.detailText.setText(`[Ô RUNE TRỐNG ${sIdx + 1}/${max}]: Nhấp chuột trái hoặc kéo Rune vào để ép vào ${name}.`);
        });
        bg.on('pointerout', () => bg.setStrokeStyle(1.5, border));
      }
    }
  }

  // ============================================================
  //  Item helpers
  // ============================================================

  private itemName(item: InventoryItem): string {
    switch (item.kind) {
      case 'weapon': return item.weapon.name;
      case 'gear': return item.gear.name;
      case 'rune': return item.count && item.count > 1 ? `${item.rune.name} (x${item.count})` : item.rune.name;
      case 'bag': return item.bag.name;
      case 'pet': return item.pet.name;
      case 'petFood': return `${item.food.name} (x${item.count})`;
    }
  }

  private itemColor(item: InventoryItem): string {
    switch (item.kind) {
      case 'weapon': return RARITY_COLOR_CSS[item.weapon.rarity];
      case 'gear': return item.gear.rarity ? RARITY_COLOR_CSS[item.gear.rarity] : '#ffffff';
      case 'rune': return RARITY_COLOR_CSS[item.rune.rarity];
      case 'bag': return RARITY_COLOR_CSS[item.bag.rarity];
      case 'pet': return RARITY_COLOR_CSS[item.pet.rarity];
      case 'petFood': return RARITY_COLOR_CSS[item.food.rarity];
    }
  }

  private itemBorder(item: InventoryItem): number {
    switch (item.kind) {
      case 'weapon': return RARITY_COLOR_HEX[item.weapon.rarity];
      case 'gear': return item.gear.rarity ? RARITY_COLOR_HEX[item.gear.rarity] : 0x667788;
      case 'rune': return RARITY_COLOR_HEX[item.rune.rarity];
      case 'bag': return RARITY_COLOR_HEX[item.bag.rarity];
      case 'pet': return RARITY_COLOR_HEX[item.pet.rarity];
      case 'petFood': return RARITY_COLOR_HEX[item.food.rarity];
    }
  }

  private itemIconKey(item: InventoryItem): string {
    switch (item.kind) {
      case 'weapon': return `icon_${item.weapon.kind.toLowerCase()}`;
      case 'gear': return item.gear.spriteKey;
      case 'rune': return item.rune.spriteKey;
      case 'bag': return item.bag.spriteKey;
      case 'pet': return item.pet.spriteKey;
      case 'petFood': return item.food.spriteKey;
    }
  }

  private describe(item: InventoryItem): string {
    switch (item.kind) {
      case 'weapon': return this.describeWeapon(item.weapon);
      case 'gear': return this.describeGear(item.gear);
      case 'rune': return this.describeRune(item.rune, item.count);
      case 'bag': return this.describeBag(item.bag);
      case 'pet': return this.describePet(item.pet);
      case 'petFood': return this.describePetFood(item.food, item.count);
    }
  }

  private describeWeapon(w: WeaponItem): string {
    const s = w.stats;
    const perSec = (1000 / s.cooldown).toFixed(2);
    let extra = '';
    if (s.splashRadius) extra += `   SPLASH ${s.splashRadius}`;
    if (s.piercingCount > 0) extra += `   PIERCE ${s.piercingCount}`;
    if (s.arcDegrees) extra += `   ARC ${s.arcDegrees}°`;

    let statusLine = '';
    if (w.statusEffects && w.statusEffects.length > 0) {
      statusLine = '\n[HIỆU ỨNG]: ' + w.statusEffects.map(e => `${Math.round(e.chance * 100)}% ${e.type}`).join(', ');
    }

    let activeSkillLine = '';
    if (w.activeSkill) {
      activeSkillLine = `\n[KỸ NĂNG CHỦ ĐỘNG - CHUỘT PHẢI]: ${w.activeSkill.name} - ${w.activeSkill.description} (${(w.activeSkill.cooldown / 1000).toFixed(1)}s CD)`;
    }

    const maxSockets = getMaxRuneSockets(w.rarity);
    const runes = w.socketedRunes ?? (w.socketedRune ? [w.socketedRune] : []);
    let runeLine = `\n[RUNES (${runes.length}/${maxSockets})]: `;
    if (runes.length === 0) {
      runeLine += 'Chưa gắn rune. (Kéo hoặc Click chuột trái vào Rune để gắn vào vũ khí)';
    } else {
      runeLine += runes.map(r => `${r.name} [${r.description}]`).join(' • ');
      runeLine += '\n(Chuột phải vào vũ khí để mở bảng tháo Rune, Ghép & Vứt bỏ)';
    }

    let fusionLine = '';
    const candidate = this.findFusionCandidate(w);
    if (candidate) {
      const next = getNextRarity(w.rarity);
      fusionLine = `\n✨ Có sẵn vũ khí cùng loại! Kéo đè lên hoặc chuột phải để bấm [✨ GHÉP LÊN BẬC ${next}]!`;
    }

    return (
      `${w.name}  [${w.rarity}]  (${w.kind})\n` +
      `SÁT THƯƠNG ${s.damage}   TỐC ĐÁNH ${perSec}/s   TẦM ${s.range}   CHÍ MẠNG +${Math.round(s.critChance * 100)}%${extra}\n` +
      `Độ bền ${w.durability}/${w.maxDurability}` +
      statusLine + activeSkillLine + runeLine + fusionLine
    );
  }

  private describeGear(g: EquipmentConfig): string {
    const mods: string[] = [];
    if (g.modMaxHp) mods.push(`Max HP ${g.modMaxHp > 0 ? '+' : ''}${g.modMaxHp}`);
    if (g.modSpeed) mods.push(`Speed ${g.modSpeed > 0 ? '+' : ''}${g.modSpeed}`);
    if (g.modDamage) mods.push(`Damage +${Math.round(g.modDamage * 100)}%`);
    if (g.modAttackSpeed) mods.push(`Atk Spd +${Math.round(g.modAttackSpeed * 100)}%`);
    if (g.modCritChance) mods.push(`Crit +${Math.round(g.modCritChance * 100)}%`);
    if (g.modLifeSteal) mods.push(`Lifesteal +${Math.round(g.modLifeSteal * 100)}%`);

    let activeLine = '';
    if (g.activeSkill) {
      const keyLabel = GEAR_HOTKEY_LABEL[g.slot] || 'Skill';
      activeLine = `\n[KỸ NĂNG CHỦ ĐỘNG - ${keyLabel}]: ${g.activeSkill.name} - ${g.activeSkill.description} (${(g.activeSkill.cooldown / 1000).toFixed(0)}s CD)`;
    }

    const maxSockets = getMaxRuneSockets(g.rarity ?? 'COMMON');
    const runes = g.socketedRunes ?? (g.socketedRune ? [g.socketedRune] : []);
    let runeLine = '';
    if (g.slot !== EquipmentSlot.PET) {
      runeLine = `\n[RUNES (${runes.length}/${maxSockets})]: `;
      if (runes.length === 0) {
        runeLine += 'Chưa gắn rune. (Kéo Rune vào hoặc Chuột phải trang bị này rồi click Rune để gắn)';
      } else {
        runeLine += runes.map(r => `${r.name} [${r.description}]`).join(' • ');
      }
    }

    const durLine = (g.durability !== undefined && g.maxDurability !== undefined)
      ? `\nĐộ bền: ${g.durability}/${g.maxDurability}`
      : '';

    return `${g.name} [${g.rarity || 'COMMON'}] (${g.slot})\n${g.description}\n${mods.join('   ')}${durLine}${activeLine}${runeLine}`;
  }

  private describeRune(r: RuneItem, count?: number): string {
    const stackInfo = (count && count > 1) ? ` (Stack: ${count}/10)` : '';
    return `${r.name} [${r.rarity}] (RUNE${stackInfo})\n${r.description}\n👉 Kéo hoặc click chuột trái để ép vào Vũ khí hoặc Trang bị! (Tối đa cộng dồn 10/ô)`;
  }

  private describeBag(b: BagItem): string {
    return `${b.name} [${b.rarity}] (TÚI ĐỒ)\nSức chứa: ${b.capacity} ô\n[BUFF]: ${b.buffDesc}\n[DEBUFF]: ${b.debuffDesc}\nNhấp chuột trái hoặc kéo vào ô BAG để trang bị mở rộng sức chứa túi đồ!`;
  }

  private describePet(p: PetItem): string {
    const b = p.buffs || { damageMul: 1.0, cooldownMul: 1.0, rangeBonus: 0, critBonus: 0 };
    const buffLine = `\n[CHỈ SỐ ĐỒNG HÀNH]: Sát thương x${b.damageMul.toFixed(2)} • Hồi chiêu x${b.cooldownMul.toFixed(2)} • Tầm xa +${b.rangeBonus} • Chí mạng +${b.critBonus}%`;

    let fusionLine = '';
    const candidate = this.findPetFusionCandidate(p);
    if (candidate) {
      const next = getNextRarity(p.rarity);
      fusionLine = `\n✨ Có sẵn Pet cùng loại! Kéo đè lên hoặc chuột phải để bấm [✨ GHÉP LÊN BẬC ${next}]!`;
    }

    return (
      `${p.name} [${p.rarity}] (THÚ CƯNG ĐỒNG HÀNH - ${p.role})\n` +
      `${p.description}` + buffLine + fusionLine +
      `\n👉 Kéo Thức ăn bất kỳ vào Pet để tăng vĩnh viễn sức mạnh! Có thể trang bị nhiều Pet cùng lúc.`
    );
  }

  private describePetFood(f: PetFoodItem, count: number): string {
    return (
      `${f.name} [${f.rarity}] (THỨC ĂN THÚ CƯNG - Stack ${count}/10)\n` +
      `${f.description}\n` +
      `👉 Kéo hoặc click chuột trái vào bất kỳ Thú cưng nào để cho ăn nâng cấp vĩnh viễn sức mạnh!`
    );
  }
}
