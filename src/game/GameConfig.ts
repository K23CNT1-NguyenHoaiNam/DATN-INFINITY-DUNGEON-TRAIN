import { GAME_WIDTH, GAME_HEIGHT } from './GameConstants';

/**
 * Centralized game configuration values.
 * Use GameConstants for numeric constants; this file is for
 * structured config objects if needed.
 */
export const GAME_CONFIG = {
  display: {
    width: GAME_WIDTH,
    height: GAME_HEIGHT,
    tileSize: 16,
  },
  camera: {
    lerpX: 0.1,
    lerpY: 0.1,
    shakeIntensity: 0.005,
    shakeDuration: 100,
  },
  player: {
    invulnerabilityFlashRate: 100, // ms between flash toggles
  },
} as const;
