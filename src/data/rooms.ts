import { RoomType } from '../types/GameTypes';
import type { RoomTemplate } from '../types/GameTypes';

/**
 * Hand-authored room templates for procedural carriage generation.
 * Coordinates are in tile units (16px per tile).
 */

export const ROOM_TEMPLATES: RoomTemplate[] = [
  {
    id: 'carriage_standard_1',
    name: 'Standard Carriage A',
    type: RoomType.STANDARD,
    width: 16,
    height: 36,
    enemySlots: [
      { x: 8, y: 25 }, { x: 5, y: 20 },
      { x: 11, y: 20 }, { x: 8, y: 15 },
      { x: 5, y: 10 }, { x: 11, y: 10 }
    ],
    decorationSlots: [
      { x: 2, y: 30, type: 'crate' }, { x: 13, y: 30, type: 'crate' },
      { x: 3, y: 15, type: 'barrel' }, { x: 12, y: 15, type: 'barrel' }
    ],
    entryPoint: { x: 8, y: 34 },
    exitPoint: { x: 8, y: 0 }
  },
  {
    id: 'carriage_standard_2',
    name: 'Standard Carriage B',
    type: RoomType.STANDARD,
    width: 16,
    height: 40,
    enemySlots: [
      { x: 5, y: 30 }, { x: 11, y: 30 },
      { x: 5, y: 22 }, { x: 11, y: 22 },
      { x: 8, y: 14 }, { x: 8, y: 8 }
    ],
    decorationSlots: [
      { x: 8, y: 26, type: 'pillar' }, { x: 8, y: 18, type: 'pillar' }
    ],
    entryPoint: { x: 8, y: 38 },
    exitPoint: { x: 8, y: 0 }
  },
  {
    id: 'carriage_elite',
    name: 'Elite Carriage',
    type: RoomType.ELITE,
    width: 16,
    height: 40,
    enemySlots: [
      { x: 8, y: 25 },
      { x: 4, y: 20 }, { x: 12, y: 20 },
      { x: 4, y: 10 }, { x: 12, y: 10 }
    ],
    decorationSlots: [
      { x: 2, y: 25, type: 'warning_light' }, { x: 13, y: 25, type: 'warning_light' },
      { x: 2, y: 15, type: 'warning_light' }, { x: 13, y: 15, type: 'warning_light' }
    ],
    entryPoint: { x: 8, y: 38 },
    exitPoint: { x: 8, y: 0 }
  },
  {
    id: 'carriage_boss',
    name: 'Boss Carriage',
    type: RoomType.BOSS,
    width: 18,
    height: 42,
    enemySlots: [
      { x: 9, y: 15 }
    ],
    decorationSlots: [
      { x: 3, y: 20, type: 'pillar' }, { x: 14, y: 20, type: 'pillar' },
      { x: 3, y: 10, type: 'pillar' }, { x: 14, y: 10, type: 'pillar' }
    ],
    entryPoint: { x: 9, y: 40 },
    exitPoint: { x: 9, y: 0 }
  }
];
