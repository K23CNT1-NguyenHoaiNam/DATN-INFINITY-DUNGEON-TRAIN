import type { PersistentData, GameSettings } from '../types/GameTypes';

const STORAGE_KEY = 'infinite_dungeon_rail';

const DEFAULT_SETTINGS: GameSettings = {
  musicVolume: 0.7,
  sfxVolume: 0.8,
  screenShake: true,
};

const DEFAULT_DATA: PersistentData = {
  bestScore: 0,
  bestCarriage: 0,
  settings: { ...DEFAULT_SETTINGS },
};

/** Load persistent data from localStorage */
export function loadPersistentData(): PersistentData {
  try {
    const raw = localStorage.getItem(STORAGE_KEY);
    if (raw) {
      const parsed = JSON.parse(raw) as Partial<PersistentData>;
      return {
        bestScore: parsed.bestScore ?? DEFAULT_DATA.bestScore,
        bestCarriage: parsed.bestCarriage ?? DEFAULT_DATA.bestCarriage,
        settings: {
          ...DEFAULT_SETTINGS,
          ...(parsed.settings ?? {}),
        },
      };
    }
  } catch (e) {
    console.error('Failed to load persistent data:', e);
  }
  return { ...DEFAULT_DATA, settings: { ...DEFAULT_SETTINGS } };
}

/** Save persistent data to localStorage */
export function savePersistentData(data: PersistentData): void {
  try {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(data));
  } catch (e) {
    console.error('Failed to save persistent data:', e);
  }
}

/** Update best score if new score is higher */
export function updateBestScore(score: number, carriage: number): void {
  const data = loadPersistentData();
  let changed = false;
  if (score > data.bestScore) {
    data.bestScore = score;
    changed = true;
  }
  if (carriage > data.bestCarriage) {
    data.bestCarriage = carriage;
    changed = true;
  }
  if (changed) {
    savePersistentData(data);
  }
}

/** Save settings only */
export function saveSettings(settings: GameSettings): void {
  const data = loadPersistentData();
  data.settings = settings;
  savePersistentData(data);
}
