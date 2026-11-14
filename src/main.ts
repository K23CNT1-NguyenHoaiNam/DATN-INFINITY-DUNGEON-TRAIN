import * as Phaser from 'phaser';
import { GAME_WIDTH, GAME_HEIGHT, DEBUG_MODE } from './game/GameConstants';
import { BootScene } from './scenes/BootScene';
import { PreloadScene } from './scenes/PreloadScene';
import { MenuScene } from './scenes/MenuScene';
import { RunScene } from './scenes/RunScene';
import { UIScene } from './scenes/UIScene';
import { WeaponSelectScene } from './scenes/WeaponSelectScene';
import { InventoryScene } from './scenes/InventoryScene';
import { UpgradeScene } from './scenes/UpgradeScene';
import { GameOverScene } from './scenes/GameOverScene';

/**
 * Infinite Dungeon Rail — main entry point.
 * Initializes Phaser 4 with pixel-art rendering config.
 */

const config: Phaser.Types.Core.GameConfig = {
  type: Phaser.AUTO,
  width: GAME_WIDTH,
  height: GAME_HEIGHT,
  parent: 'game-container',
  backgroundColor: '#1a1a2e',
  pixelArt: true,
  roundPixels: true,
  antialias: false,
  physics: {
    default: 'arcade',
    arcade: {
      gravity: { x: 0, y: 0 },
      debug: DEBUG_MODE,
    },
  },
  scale: {
    mode: Phaser.Scale.FIT,
    autoCenter: Phaser.Scale.CENTER_BOTH,
  },
  scene: [
    BootScene,
    PreloadScene,
    MenuScene,
    RunScene,
    UIScene,
    WeaponSelectScene,
    InventoryScene,
    UpgradeScene,
    GameOverScene,
  ],
};

const game = new Phaser.Game(config);

if (DEBUG_MODE) {
  console.log('[IDR] Debug mode enabled');
  console.log('[IDR] Game instance created', game);
}

export default game;
