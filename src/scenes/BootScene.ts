import * as Phaser from 'phaser';

/**
 * BootScene — the very first scene.
 * Sets up any global config and immediately moves to PreloadScene.
 */
export class BootScene extends Phaser.Scene {
  constructor() {
    super({ key: 'BootScene' });
  }

  create(): void {
    // pixelArt:true in GameConfig handles nearest-neighbor filtering globally.

    // Transition to preload
    this.scene.start('PreloadScene');
  }
}
