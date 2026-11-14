const fs = require('fs');
const path = require('path');
const zlib = require('zlib');

// --- PNG ENCODER ---
function createPNG(width, height, getPixel) {
  const rawData = Buffer.alloc(height * (1 + width * 4));
  let offset = 0;
  for (let y = 0; y < height; y++) {
    rawData[offset++] = 0; // Filter: None
    for (let x = 0; x < width; x++) {
      const [r, g, b, a] = getPixel(x, y);
      rawData[offset++] = r;
      rawData[offset++] = g;
      rawData[offset++] = b;
      rawData[offset++] = a !== undefined ? a : 255;
    }
  }

  const idatData = zlib.deflateSync(rawData, { level: 9 });

  const crcTable = new Uint32Array(256);
  for (let i = 0; i < 256; i++) {
    let c = i;
    for (let k = 0; k < 8; k++) {
      c = (c & 1) ? (0xedb88320 ^ (c >>> 1)) : (c >>> 1);
    }
    crcTable[i] = c;
  }
  function crc32(buf) {
    let crc = 0xffffffff;
    for (let i = 0; i < buf.length; i++) {
      crc = crcTable[(crc ^ buf[i]) & 0xff] ^ (crc >>> 8);
    }
    return (crc ^ 0xffffffff) >>> 0;
  }

  function makeChunk(type, data) {
    const len = data.length;
    const buf = Buffer.alloc(12 + len);
    buf.writeUInt32BE(len, 0);
    buf.write(type, 4, 4, 'ascii');
    data.copy(buf, 8);
    const crc = crc32(buf.subarray(4, 8 + len));
    buf.writeUInt32BE(crc, 8 + len);
    return buf;
  }

  const sig = Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]);
  const ihdr = Buffer.alloc(13);
  ihdr.writeUInt32BE(width, 0);
  ihdr.writeUInt32BE(height, 4);
  ihdr[8] = 8;
  ihdr[9] = 6; // RGBA
  ihdr[10] = 0;
  ihdr[11] = 0;
  ihdr[12] = 0;

  return Buffer.concat([
    sig,
    makeChunk('IHDR', ihdr),
    makeChunk('IDAT', idatData),
    makeChunk('IEND', Buffer.alloc(0))
  ]);
}

// Canvas helper
class PixelCanvas {
  constructor(w, h) {
    this.w = w;
    this.h = h;
    this.grid = Array(h).fill(null).map(() => Array(w).fill(null).map(() => [0, 0, 0, 0]));
  }

  hex(str, alpha = 255) {
    const clean = str.replace('#', '');
    const num = parseInt(clean, 16);
    return [(num >> 16) & 255, (num >> 8) & 255, num & 255, alpha];
  }

  set(x, y, col) {
    if (x >= 0 && x < this.w && y >= 0 && y < this.h) {
      if (typeof col === 'string') col = this.hex(col);
      this.grid[y][x] = col;
    }
  }

  get(x, y) {
    if (x >= 0 && x < this.w && y >= 0 && y < this.h) return this.grid[y][x];
    return [0, 0, 0, 0];
  }

  rect(x1, y1, w, h, col) {
    for (let y = y1; y < y1 + h; y++) {
      for (let x = x1; x < x1 + w; x++) {
        this.set(x, y, col);
      }
    }
  }

  frame(x1, y1, w, h, col) {
    for (let x = x1; x < x1 + w; x++) { this.set(x, y1, col); this.set(x, y1 + h - 1, col); }
    for (let y = y1; y < y1 + h; y++) { this.set(x1, y, col); this.set(x1 + w - 1, y, col); }
  }

  circle(cx, cy, r, col) {
    for (let y = Math.floor(cy - r); y <= Math.ceil(cy + r); y++) {
      for (let x = Math.floor(cx - r); x <= Math.ceil(cx + r); x++) {
        const d = (x - cx) * (x - cx) + (y - cy) * (y - cy);
        if (d <= r * r) {
          this.set(x, y, col);
        }
      }
    }
  }

  line(x0, y0, x1, y1, col) {
    const dx = Math.abs(x1 - x0);
    const dy = Math.abs(y1 - y0);
    const sx = (x0 < x1) ? 1 : -1;
    const sy = (y0 < y1) ? 1 : -1;
    let err = dx - dy;
    let curX = x0, curY = y0;
    while (true) {
      this.set(curX, curY, col);
      if (curX === x1 && curY === y1) break;
      const e2 = 2 * err;
      if (e2 > -dy) { err -= dy; curX += sx; }
      if (e2 < dx) { err += dx; curY += sy; }
    }
  }

  toPNG() {
    return createPNG(this.w, this.h, (x, y) => this.grid[y][x]);
  }
}

// Ensure target directories exist
const resDir = path.resolve(__dirname, '../Resources/Sprites');
const artDir = path.resolve(__dirname, '../Art/Sprites');
[resDir, artDir].forEach(d => { if (!fs.existsSync(d)) fs.mkdirSync(d, { recursive: true }); });

function saveSprite(name, canvas) {
  const buf = canvas.toPNG();
  fs.writeFileSync(path.join(resDir, `${name}.png`), buf);
  fs.writeFileSync(path.join(artDir, `${name}.png`), buf);
  console.log(`Saved sprite: ${name} (${canvas.w}x${canvas.h})`);
}

// ==========================================
// 1. TILE FLOOR (16x16 Seamless Dungeon Train)
// ==========================================
function genTileFloor() {
  const c = new PixelCanvas(16, 16);
  // Base train wood planks (dark mahogany / treated oak)
  for (let y = 0; y < 16; y++) {
    for (let x = 0; x < 16; x++) {
      const plank = Math.floor(y / 4);
      let col = plank % 2 === 0 ? '#3b261b' : '#452e22';
      // subtle wood grain
      if ((x * 3 + y * 7) % 5 === 0) col = '#332016';
      if ((x * 2 + y * 3) % 7 === 0) col = '#52372a';
      c.set(x, y, col);
    }
  }
  // Plank seam lines
  for (let p = 0; p < 16; p += 4) {
    for (let x = 0; x < 16; x++) c.set(x, p, '#1c120c');
  }
  // Steel railway reinforcement bands & rivets
  for (let y = 0; y < 16; y++) {
    c.set(2, y, '#2b313d'); c.set(3, y, '#3c4454'); c.set(4, y, '#232833');
    c.set(11, y, '#2b313d'); c.set(12, y, '#3c4454'); c.set(13, y, '#232833');
  }
  // Brass hex bolts on the metal bands
  [2, 7, 10, 15].forEach(y => {
    c.set(3, y, '#d49b39'); c.set(12, y, '#d49b39');
    c.set(3, y - 1 >= 0 ? y - 1 : 0, '#ffe88a');
  });
  return c;
}

// ==========================================
// 2. TILE WALL (16x16 Dungeon Train Bulkhead)
// ==========================================
function genTileWall() {
  const c = new PixelCanvas(16, 16);
  // Heavy cast-iron steel plates
  c.rect(0, 0, 16, 16, '#232833');
  for (let y = 1; y < 15; y++) {
    for (let x = 1; x < 15; x++) {
      let col = '#2c3340';
      if ((x + y) % 3 === 0) col = '#343c4d';
      c.set(x, y, col);
    }
  }
  // Outer frame outline & highlight bevel
  for (let i = 0; i < 16; i++) {
    c.set(i, 0, '#4a576e'); // top bevel
    c.set(i, 15, '#12151b'); // bottom shadow
    c.set(0, i, '#404c61'); // left bevel
    c.set(15, i, '#12151b'); // right shadow
  }
  // Steam pipe running down center
  for (let y = 0; y < 16; y++) {
    c.set(7, y, '#5e381b'); c.set(8, y, '#9c602d'); c.set(9, y, '#e39e5b'); c.set(10, y, '#3d2410');
  }
  // Pipe connector bands
  [3, 11].forEach(y => {
    c.rect(6, y, 6, 2, '#d49b39');
    c.set(8, y, '#ffe88a');
  });
  // Corner rivets
  [[2, 2], [13, 2], [2, 13], [13, 13]].forEach(([rx, ry]) => {
    c.set(rx, ry, '#7d8da6'); c.set(rx + 1, ry, '#12151b');
  });
  return c;
}

// ==========================================
// 3. DOOR LOCKED (32x16 Pneumatic Blast Gate)
// ==========================================
function genDoorLocked() {
  const c = new PixelCanvas(32, 16);
  // Outer frame
  c.rect(0, 0, 32, 16, '#181b22');
  c.frame(0, 0, 32, 16, '#3a4454');
  // Two sliding door leaves
  c.rect(2, 2, 13, 12, '#282e3b');
  c.rect(17, 2, 13, 12, '#282e3b');
  // Diagonal hazard stripes on door panels
  for (let i = 0; i < 12; i++) {
    c.set(3 + (i % 10), 2 + i, '#404b5e');
    c.set(28 - (i % 10), 2 + i, '#404b5e');
  }
  // Center seam
  for (let y = 0; y < 16; y++) { c.set(15, y, '#0e1014'); c.set(16, y, '#12151a'); }
  // Glowing crimson lock core in the center
  c.circle(15.5, 7.5, 4, '#5e111a');
  c.circle(15.5, 7.5, 3, '#9e1b2b');
  c.circle(15.5, 7.5, 2, '#e62e45');
  c.circle(15.5, 7.5, 1, '#ffffff');
  // Steam pressure pipes
  for (let y = 3; y < 13; y++) { c.set(1, y, '#b87c28'); c.set(30, y, '#b87c28'); }
  return c;
}

// ==========================================
// 4. DOOR OPEN (32x16 Unlocked Train Gangway)
// ==========================================
function genDoorOpen() {
  const c = new PixelCanvas(32, 16);
  c.rect(0, 0, 32, 16, '#181b22');
  c.frame(0, 0, 32, 16, '#3a4454');
  // Parted door leaves at sides
  c.rect(1, 2, 6, 12, '#282e3b');
  c.rect(25, 2, 6, 12, '#282e3b');
  // Open gangway in center filled with emerald/cyan radiance
  c.rect(7, 1, 18, 14, '#0e2b1d');
  c.rect(9, 2, 14, 12, '#185438');
  c.rect(11, 3, 10, 10, '#2bb576');
  c.rect(13, 5, 6, 6, '#7affc0');
  c.rect(14, 6, 4, 4, '#ffffff');
  // Green safety lights
  c.set(5, 4, '#45ff90'); c.set(5, 11, '#45ff90');
  c.set(26, 4, '#45ff90'); c.set(26, 11, '#45ff90');
  return c;
}

// ==========================================
// 5. PLAYER (32x32 Fantasy Soul Knight Hero)
// ==========================================
function genPlayer() {
  const c = new PixelCanvas(32, 32);
  // Shadow underneath
  for (let x = 10; x <= 21; x++) { c.set(x, 29, '#000000', 120); c.set(x, 28, '#000000', 160); }

  // Flowing hooded cloak & cape (midnight navy / dark sapphire)
  c.rect(9, 13, 14, 13, '#141d2e');
  c.rect(8, 15, 16, 11, '#1b273d');
  c.rect(7, 18, 18, 8, '#141d2e');

  // Armored Boots
  c.rect(11, 25, 4, 4, '#2d3747'); c.rect(17, 25, 4, 4, '#2d3747');
  c.set(12, 28, '#4a5973'); c.set(13, 28, '#4a5973');
  c.set(18, 28, '#4a5973'); c.set(19, 28, '#4a5973');

  // Steel Breastplate & Runed Core
  c.rect(11, 14, 10, 8, '#33445e');
  c.rect(12, 15, 8, 6, '#485e82');
  c.rect(13, 16, 6, 4, '#607aa8');
  // Glowing cyan soul rune core
  c.rect(14, 16, 4, 3, '#2ee6d3');
  c.set(15, 17, '#ffffff'); c.set(16, 17, '#ffffff');

  // Gold belt & pouches
  for (let x = 11; x <= 20; x++) c.set(x, 22, '#54361c');
  c.rect(14, 21, 4, 3, '#d49b28');
  c.set(15, 22, '#fff1a8');
  c.rect(10, 21, 3, 3, '#822830'); // red potion flask on hip
  c.set(11, 21, '#ff6675');

  // Shoulder Pauldrons (Spiked Knight)
  c.rect(8, 13, 4, 4, '#65799c'); c.rect(20, 13, 4, 4, '#65799c');
  c.set(9, 12, '#91a5c7'); c.set(22, 12, '#91a5c7');
  c.set(7, 13, '#212a38'); c.set(24, 13, '#212a38');

  // Knight Hood & Helm
  c.rect(11, 4, 10, 10, '#192438');
  c.rect(12, 3, 8, 11, '#24324d');
  c.rect(13, 2, 6, 12, '#314469');
  c.set(14, 2, '#486396'); c.set(17, 2, '#486396');

  // Shadowed Face opening
  c.rect(12, 7, 8, 5, '#0b0e14');
  c.rect(13, 8, 6, 4, '#07090d');

  // Piercing Glowing Cyan Eyes (Soul Knight style!)
  c.set(13, 9, '#2ee6d3'); c.set(14, 9, '#e0ffff');
  c.set(17, 9, '#2ee6d3'); c.set(18, 9, '#e0ffff');

  // Knight Gauntlets
  c.rect(7, 19, 3, 4, '#485e82'); c.set(7, 20, '#829ec7');
  c.rect(22, 19, 3, 4, '#485e82'); c.set(24, 20, '#829ec7');

  return c;
}

// ==========================================
// 6. ENEMY CRAWLER (24x24 Toxic Train Arachnid)
// ==========================================
function genEnemyCrawler() {
  const c = new PixelCanvas(24, 24);
  // Shadow
  c.rect(6, 20, 12, 3, [0, 0, 0, 100]);

  // Jointed spidery legs
  [[3, 6, 7, 12], [2, 12, 7, 14], [3, 18, 7, 16],
   [20, 6, 16, 12], [21, 12, 16, 14], [20, 18, 16, 16]].forEach(([x0, y0, x1, y1]) => {
     c.line(x0, y0, x1, y1, '#1b3b27');
     c.set(x0, y0, '#429e63');
  });

  // Segmented armored abdomen & carapace
  c.circle(11.5, 12.5, 6, '#183824');
  c.circle(11.5, 12.5, 5, '#26593a');
  c.circle(11.5, 12.5, 4, '#398254');
  // Chitinous armor ridges
  c.rect(8, 10, 8, 2, '#50ab72');
  c.rect(9, 13, 6, 2, '#50ab72');

  // Head & Mandibles
  c.rect(9, 6, 6, 5, '#1e472e');
  c.set(8, 5, '#6ee698'); c.set(8, 6, '#398254');
  c.set(15, 5, '#6ee698'); c.set(15, 6, '#398254');

  // Glowing Compound Eyes (Toxic yellow/lime)
  c.set(10, 7, '#eaff3b'); c.set(11, 7, '#ffffff');
  c.set(12, 7, '#eaff3b'); c.set(13, 7, '#ffffff');
  c.set(10, 8, '#6ee639'); c.set(13, 8, '#6ee639');

  return c;
}

// ==========================================
// 7. ENEMY CHARGER (32x32 Boiler Boar Rammer)
// ==========================================
function genEnemyCharger() {
  const c = new PixelCanvas(32, 32);
  // Shadow
  for (let x = 6; x < 26; x++) c.set(x, 29, '#000000', 140);

  // Muscular hulking body
  c.circle(15.5, 17.5, 10, '#381c1c');
  c.circle(15.5, 17.5, 8, '#592929');
  c.circle(15.5, 17.5, 6, '#823b3b');

  // Spiked steel shoulder plates & exhaust pipe
  c.rect(6, 12, 6, 8, '#3d4454');
  c.set(5, 11, '#66748f'); c.set(5, 12, '#a1b3d9');
  c.rect(20, 12, 6, 8, '#3d4454');
  c.set(26, 11, '#66748f'); c.set(26, 12, '#a1b3d9');

  // Steam boiler vent on back
  c.rect(13, 6, 6, 4, '#242933');
  c.set(14, 5, '#859bb8'); c.set(17, 5, '#859bb8');
  // Steam puff
  c.set(15, 4, '#ffffff', 180); c.set(16, 3, '#ffffff', 130);

  // Heavy Iron Horned Helm Face
  c.rect(10, 12, 12, 11, '#2b2323');
  c.rect(11, 13, 10, 9, '#453232');
  // Blazing red furious eyes
  c.rect(12, 16, 3, 2, '#ff2e44'); c.set(13, 16, '#ffffff');
  c.rect(17, 16, 3, 2, '#ff2e44'); c.set(18, 16, '#ffffff');

  // Massive brass ramming tusks
  c.set(8, 23, '#e0aa38'); c.set(9, 22, '#e0aa38'); c.set(9, 21, '#a6771c');
  c.set(7, 24, '#fff2a8');
  c.set(23, 23, '#e0aa38'); c.set(22, 22, '#e0aa38'); c.set(22, 21, '#a6771c');
  c.set(24, 24, '#fff2a8');

  // Hooves
  c.rect(9, 26, 5, 4, '#26282e'); c.rect(18, 26, 5, 4, '#26282e');
  return c;
}

// ==========================================
// 8. ENEMY DART BEETLE (24x24 Crystal Scarab)
// ==========================================
function genEnemyDartBeetle() {
  const c = new PixelCanvas(24, 24);
  c.rect(6, 21, 12, 2, [0, 0, 0, 100]);

  // Cobalt / Sapphire iridescent shell
  c.circle(11.5, 11.5, 6, '#141d3d');
  c.circle(11.5, 11.5, 5, '#1e2e63');
  c.circle(11.5, 11.5, 4, '#2a4494');
  c.rect(9, 9, 6, 2, '#4871de');

  // Translucent fluttering wings
  c.rect(2, 6, 6, 4, [100, 200, 255, 160]);
  c.rect(16, 6, 6, 4, [100, 200, 255, 160]);

  // Glowing Crystal Tail Cannon (Shooter)
  c.rect(10, 17, 4, 5, '#1c769e');
  c.rect(11, 18, 2, 4, '#42d4f5');
  c.set(11, 21, '#ffffff'); c.set(12, 21, '#ffffff');

  // Head & Antennas
  c.rect(10, 4, 4, 4, '#1b2342');
  c.set(9, 2, '#42d4f5'); c.set(14, 2, '#42d4f5');
  // Cyan glowing eyes
  c.set(10, 5, '#3bffff'); c.set(13, 5, '#3bffff');

  return c;
}

// ==========================================
// 9. PICKUP XP (16x16 Minecraft Dungeons Emerald)
// ==========================================
function genPickupXP() {
  const c = new PixelCanvas(16, 16);
  // Diamond emerald polygon
  const coords = [
    [7, 1], [8, 1],
    [5, 2], [6, 2], [7, 2], [8, 2], [9, 2], [10, 2],
    [3, 4], [4, 4], [11, 4], [12, 4],
    [2, 7], [13, 7],
    [3, 11], [12, 11],
    [7, 14], [8, 14]
  ];
  // Outer shadow & glow
  c.circle(7.5, 7.5, 6, [46, 204, 113, 90]);

  // Fill Emerald Core
  for (let y = 2; y <= 13; y++) {
    const halfWidth = y <= 7 ? (y - 1) * 1.0 + 2 : (14 - y) * 1.0 + 2;
    for (let x = Math.floor(7.5 - halfWidth); x <= Math.ceil(7.5 + halfWidth); x++) {
      let col = '#1b7d44';
      if (x < 7.5 && y < 7.5) col = '#38e07b';
      else if (x >= 7.5 && y < 7.5) col = '#29b862';
      else if (x < 7.5 && y >= 7.5) col = '#229951';
      else col = '#145c32';
      c.set(x, y, col);
    }
  }

  // Facet seam lines
  c.line(7, 2, 7, 13, '#54ff98');
  c.line(3, 7, 12, 7, '#54ff98');

  // Specular Star Glint on top-left
  c.set(5, 4, '#ffffff'); c.set(4, 4, '#ffffff'); c.set(5, 5, '#ffffff');
  c.set(6, 4, '#c7ffde'); c.set(5, 3, '#c7ffde');

  return c;
}

// ==========================================
// 10. PICKUP HEALTH (16x16 Soul Knight Potion)
// ==========================================
function genPickupHealth() {
  const c = new PixelCanvas(16, 16);
  // Ambient glow
  c.circle(7.5, 8.5, 6, [231, 76, 60, 80]);

  // Cork Stopper & Neck
  c.rect(6, 1, 4, 2, '#82542a'); c.set(7, 1, '#b57a43');
  c.rect(6, 3, 4, 2, '#e0aa38'); // gold rim

  // Spherical Glass Flask with Ruby Liquid
  c.circle(7.5, 9.5, 5, '#2b0c13'); // glass outline
  c.circle(7.5, 9.5, 4, '#801326'); // liquid dark
  c.circle(7.5, 9.5, 3, '#bf1d39'); // liquid mid
  c.circle(7.5, 10.5, 2, '#ff3b5c'); // glowing liquid base

  // Bubbles
  c.set(6, 10, '#ffffff'); c.set(9, 8, '#ffffff');
  // Glass Specular Curve
  c.set(5, 7, '#ffffff'); c.set(6, 6, '#ffffff'); c.set(5, 8, [255, 255, 255, 160]);

  return c;
}

// ==========================================
// 11. PICKUP ITEM (16x16 Dungeon Train Relic Token)
// ==========================================
function genPickupItem() {
  const c = new PixelCanvas(16, 16);
  c.circle(7.5, 7.5, 6, [241, 196, 15, 90]);

  // Golden Cog Token / Coin
  c.circle(7.5, 7.5, 5, '#694a11');
  c.circle(7.5, 7.5, 4, '#b88623');
  c.circle(7.5, 7.5, 3, '#f5ba38');

  // Cog teeth
  [[7, 2], [8, 2], [7, 13], [8, 13], [2, 7], [2, 8], [13, 7], [13, 8]].forEach(([x, y]) => {
    c.set(x, y, '#f5ba38');
  });

  // Center Train Locomotive Emblem
  c.rect(6, 6, 4, 3, '#ffffff');
  c.set(5, 7, '#fff1a8'); c.set(10, 7, '#fff1a8');
  c.set(7, 5, '#ffffff');
  // Gleam
  c.set(5, 4, '#ffffff'); c.set(4, 5, '#ffffff');
  return c;
}

// ==========================================
// 12. CHEST CLOSED (24x24 Dungeon Train Chest)
// ==========================================
function genChestClosed() {
  const c = new PixelCanvas(24, 24);
  c.rect(3, 20, 18, 3, [0, 0, 0, 140]);

  // Mahogany chest body
  c.rect(3, 8, 18, 12, '#3b1c10');
  c.rect(4, 9, 16, 10, '#572b19');
  c.rect(5, 10, 14, 8, '#783e25');

  // Wrought Iron bands & Corner brackets
  c.rect(3, 8, 3, 12, '#21252e'); c.rect(18, 8, 3, 12, '#21252e');
  c.rect(10, 8, 4, 12, '#2b313d'); // center band
  // Bevel highlights
  c.rect(4, 9, 1, 10, '#4e5a70'); c.rect(11, 9, 1, 10, '#4e5a70');

  // Gilded Brass Latch & Ruby Lock
  c.rect(10, 11, 4, 5, '#d49b28');
  c.rect(11, 12, 2, 3, '#ff2e47');
  c.set(11, 13, '#ffffff');

  // Arched lid edge
  for (let x = 3; x < 21; x++) c.set(x, 8, '#59657d');
  for (let x = 3; x < 21; x++) c.set(x, 14, '#1a1412'); // lid seam

  return c;
}

// ==========================================
// 13. CHEST OPEN (24x24 Overflowing Treasure)
// ==========================================
function genChestOpen() {
  const c = new PixelCanvas(24, 24);
  c.rect(3, 21, 18, 2, [0, 0, 0, 140]);

  // Flipped open lid at back
  c.rect(4, 2, 16, 6, '#402115');
  c.rect(5, 3, 14, 4, '#5c311f');
  c.rect(4, 2, 3, 6, '#282f3b'); c.rect(17, 2, 3, 6, '#282f3b');

  // Open chest base
  c.rect(3, 12, 18, 9, '#3b1c10');
  c.rect(4, 13, 16, 7, '#572b19');
  c.rect(3, 12, 3, 9, '#21252e'); c.rect(18, 12, 3, 9, '#21252e');

  // Overflowing gold coins & radiant gems!
  c.rect(5, 8, 14, 6, '#e0aa2b');
  for (let y = 8; y <= 13; y++) {
    for (let x = 6; x <= 17; x++) {
      if ((x + y) % 2 === 0) c.set(x, y, '#ffe366');
      if ((x * 3 + y) % 5 === 0) c.set(x, y, '#ffffff'); // glint
      if ((x + y * 2) % 7 === 0) c.set(x, y, '#38e3d6'); // cyan gem
      if ((x * 2 + y) % 9 === 0) c.set(x, y, '#e02b48'); // ruby gem
    }
  }

  // Magical sparkles floating up
  c.set(6, 4, '#fff5a3'); c.set(7, 3, '#ffffff');
  c.set(16, 4, '#fff5a3'); c.set(15, 3, '#ffffff');
  c.set(11, 2, '#38e3d6'); c.set(12, 1, '#ffffff');

  return c;
}

// ==========================================
// 14. COMPANION PET (24x24 Steam Mecha-Familiar)
// ==========================================
function genCompanionPet() {
  const c = new PixelCanvas(24, 24);
  c.circle(11.5, 21.5, 5, [0, 0, 0, 100]);

  // Round mechanical brass & slate chassis
  c.circle(11.5, 12.5, 6, '#242b3b');
  c.circle(11.5, 12.5, 5, '#354057');
  c.circle(11.5, 12.5, 4, '#485878');

  // Pointed Brass Ears (Mecha Cat/Fox)
  c.rect(6, 4, 3, 4, '#b88a32'); c.set(7, 3, '#ffd466');
  c.rect(15, 4, 3, 4, '#b88a32'); c.set(16, 3, '#ffd466');
  // Inner ear glowing cyan
  c.set(7, 5, '#38e3d6'); c.set(16, 5, '#38e3d6');

  // Visor with adorable glowing cyan eyes
  c.rect(8, 10, 8, 4, '#0d131f');
  c.set(9, 11, '#38e3d6'); c.set(10, 11, '#ffffff');
  c.set(13, 11, '#38e3d6'); c.set(14, 11, '#ffffff');

  // Golden collar with steam bell
  c.rect(8, 15, 8, 2, '#d49b28');
  c.set(11, 16, '#ffe885'); c.set(12, 16, '#ffe885');

  // Little paws
  c.rect(8, 17, 3, 3, '#242b3b'); c.rect(13, 17, 3, 3, '#242b3b');

  // Tiny backpack steam chimney with smoke
  c.rect(17, 8, 3, 4, '#9e6724');
  c.set(18, 6, '#e0e0e0', 180); c.set(19, 5, '#ffffff', 140);

  return c;
}

// ==========================================
// 15. OBSTACLE CRATE (16x16 Train Cargo Crate)
// ==========================================
function genObstacleCrate() {
  const c = new PixelCanvas(16, 16);
  // Wood face
  c.rect(0, 0, 16, 16, '#5e3c23');
  c.rect(1, 1, 14, 14, '#784d2d');
  c.rect(2, 2, 12, 12, '#96633b');

  // Heavy Iron corner caps
  [[0, 0], [12, 0], [0, 12], [12, 12]].forEach(([cx, cy]) => {
    c.rect(cx, cy, 4, 4, '#262c38');
    c.set(cx + 1, cy + 1, '#56647d');
  });

  // Cross slats
  for (let i = 2; i < 14; i++) {
    c.set(i, i, '#5e3c23');
    c.set(15 - i, i, '#5e3c23');
  }

  // Stenciled locomotive star
  c.set(7, 7, '#d49b28'); c.set(8, 7, '#d49b28');
  c.set(7, 8, '#d49b28'); c.set(8, 8, '#d49b28');
  c.set(7, 6, '#ffd466'); c.set(8, 9, '#ffd466');

  return c;
}

// ==========================================
// 16. OBSTACLE PILLAR (16x16 Steam Boiler Column)
// ==========================================
function genObstaclePillar() {
  const c = new PixelCanvas(16, 16);
  // Cast iron cylindrical column
  c.rect(2, 0, 12, 16, '#1f242e');
  c.rect(3, 0, 10, 16, '#303847');
  c.rect(5, 0, 6, 16, '#49556b');
  c.rect(6, 0, 3, 16, '#64738f'); // specular cylinder shine

  // Copper compression bands
  [2, 13].forEach(y => {
    c.rect(2, y, 12, 2, '#9c5a23');
    c.rect(4, y, 6, 1, '#d98c48');
  });

  // Steam pressure dial in center
  c.circle(7.5, 7.5, 4, '#141821');
  c.circle(7.5, 7.5, 3, '#c29232');
  c.circle(7.5, 7.5, 2, '#ffffff');
  // Red dial needle
  c.set(7, 7, '#d62234'); c.set(8, 6, '#d62234');

  return c;
}

// ==========================================
// 17. PROJECTILE PULSE (16x16 Plasma Energy Arrow)
// ==========================================
function genProjectilePulse() {
  const c = new PixelCanvas(16, 16);
  // Aerodynamic magic arrow heading right / diagonal
  c.line(2, 8, 13, 8, '#24a0d9');
  c.line(3, 7, 12, 7, '#38e3d6');
  c.line(3, 9, 12, 9, '#38e3d6');
  c.line(5, 8, 14, 8, '#ffffff');

  // Arrowhead tip
  c.set(15, 8, '#ffffff');
  c.set(13, 6, '#a8fffa'); c.set(14, 7, '#ffffff');
  c.set(13, 10, '#a8fffa'); c.set(14, 9, '#ffffff');

  // Trailing energy sparks
  c.set(1, 8, [56, 227, 214, 160]);
  c.set(0, 6, [56, 227, 214, 120]);
  c.set(0, 10, [56, 227, 214, 120]);
  return c;
}

// ==========================================
// 18. PROJECTILE ENEMY (16x16 Void Fireball)
// ==========================================
function genProjectileEnemy() {
  const c = new PixelCanvas(16, 16);
  c.circle(7.5, 7.5, 6, [142, 68, 173, 90]);
  c.circle(7.5, 7.5, 4, '#3d0d57');
  c.circle(7.5, 7.5, 3, '#7819ad');
  c.circle(7.5, 7.5, 2, '#bc36fa');
  c.set(7, 7, '#ffffff'); c.set(8, 7, '#ffffff');

  // Trailing void flame tendrils
  [[2, 5], [1, 8], [3, 11], [13, 3], [14, 9]].forEach(([x, y]) => {
    c.set(x, y, '#e266ff');
  });
  return c;
}

// ==========================================
// 19. WEAPON SWORD (32x32 Knight's Broadsword)
// ==========================================
function genWeaponSword() {
  const c = new PixelCanvas(32, 32);
  // Diagonal blade from bottom-left to top-right
  for (let i = 10; i <= 24; i++) {
    c.set(i, 31 - i, '#b0c2de');
    c.set(i + 1, 31 - i, '#ffffff'); // sharp cutting edge
    c.set(i - 1, 31 - i, '#657594'); // darker fuller edge
  }
  // Sword tip
  c.set(25, 6, '#ffffff'); c.set(26, 5, '#ffffff');

  // Glowing blue runic fuller groove
  for (let i = 12; i <= 20; i++) {
    c.set(i, 32 - i, '#38e3d6');
  }

  // Crossguard (golden cruciform)
  c.line(6, 23, 12, 17, '#e0aa2b');
  c.set(9, 20, '#fff0a3');
  c.set(6, 23, '#8f6815'); c.set(12, 17, '#8f6815');

  // Leather hilt
  c.line(6, 26, 8, 24, '#543015');
  c.line(5, 27, 7, 25, '#784620');

  // Pommel with blue sapphire
  c.circle(4, 28, 2, '#2b3647');
  c.set(4, 28, '#2ee6d3');

  return c;
}

// ==========================================
// 20. WEAPON BOW (32x32 Hunter's Recurve Bow)
// ==========================================
function genWeaponBow() {
  const c = new PixelCanvas(32, 32);
  // Elegant curved bow stave (yew & brass)
  const arc = [
    [7, 6], [8, 7], [10, 9], [12, 12], [13, 15], [13, 17],
    [12, 20], [10, 23], [8, 25], [7, 26]
  ];
  arc.forEach(([x, y]) => {
    c.set(x, y, '#70421e');
    c.set(x + 1, y, '#9c5f2d');
    c.set(x - 1, y, '#42250e');
  });

  // Brass reinforced tips & grip
  c.rect(6, 5, 2, 3, '#e0aa2b');
  c.rect(6, 25, 2, 3, '#e0aa2b');
  c.rect(12, 14, 3, 4, '#e0aa2b'); // arrow shelf grip

  // Taut bowstring (glowing silver/cyan silk)
  c.line(7, 6, 7, 26, '#a8f5ff');

  // Arrow nocked
  c.line(7, 16, 24, 16, '#96704b');
  c.set(25, 16, '#ffffff'); // arrowhead
  c.set(24, 15, '#c2d7ed'); c.set(24, 17, '#c2d7ed');
  // Fletching feathers
  c.set(8, 15, '#38e3d6'); c.set(8, 17, '#38e3d6');

  return c;
}

// ==========================================
// 21. WEAPON WAND (32x32 Ancient Oak Wand)
// ==========================================
function genWeaponWand() {
  const c = new PixelCanvas(32, 32);
  // Gnarled wood staff shaft
  for (let i = 6; i <= 20; i++) {
    c.set(i, 32 - i, '#593920');
    c.set(i + 1, 32 - i, '#7d5231');
    c.set(i - 1, 32 - i, '#3b2311');
  }

  // Winding golden vine
  [9, 13, 17].forEach(i => {
    c.set(i, 33 - i, '#e0aa2b'); c.set(i + 1, 32 - i, '#fff1a8');
  });

  // Wand Head Crown (Brass claws)
  c.circle(23, 8, 4, '#241a0d');
  c.circle(23, 8, 3, '#a37722');
  c.set(20, 10, '#ffd966'); c.set(26, 6, '#ffd966');

  // Pulsating Emerald Mana Gem
  c.circle(23, 8, 2, '#1b8a47');
  c.circle(23, 8, 1, '#38e880');
  c.set(23, 8, '#ffffff'); // brilliant core

  // Radiating emerald sparkles
  c.set(23, 4, '#5cff9d'); c.set(27, 8, '#5cff9d');
  c.set(26, 5, '#ffffff');

  return c;
}

// ==========================================
// 22. ENEMY WISP (24x24 Arcane Steam Phantom)
// ==========================================
function genEnemyWisp() {
  const c = new PixelCanvas(24, 24);
  c.rect(7, 20, 10, 2, [0, 0, 0, 80]);
  // Outer vapor swirl
  c.circle(11.5, 10.5, 8, '#261238', 180);
  c.circle(11.5, 10.5, 6, '#461b6b');
  c.circle(11.5, 10.5, 4, '#7a29ba');
  c.circle(11.5, 10.5, 2, '#c05cf7');
  // Trailing ghost wisps
  c.rect(9, 17, 3, 4, '#3b1759', 200);
  c.rect(13, 16, 2, 5, '#4e1e75', 180);
  c.rect(11, 19, 2, 4, '#7a29ba', 160);
  // Burning ethereal eyes
  c.set(9, 9, '#ffffff'); c.set(10, 9, '#00ffff');
  c.set(13, 9, '#ffffff'); c.set(14, 9, '#00ffff');
  c.set(9, 10, '#bf55ec'); c.set(14, 10, '#bf55ec');
  return c;
}

// ==========================================
// 23. ENEMY GUARD (28x28 Clockwork Sentinel)
// ==========================================
function genEnemyGuard() {
  const c = new PixelCanvas(28, 28);
  for (let x = 6; x < 22; x++) c.set(x, 26, '#000000', 120);
  // Heavy armor torso & copper boiler
  c.rect(8, 10, 12, 12, '#333b47');
  c.rect(9, 11, 10, 10, '#535e6e');
  c.rect(10, 12, 8, 8, '#7b6238'); // brass breastplate
  c.set(12, 14, '#ffb833'); c.set(13, 14, '#ffe680'); c.set(14, 14, '#ffe680'); c.set(15, 14, '#ffb833');
  // Rivets
  c.set(9, 11, '#a6b8cc'); c.set(18, 11, '#a6b8cc');
  c.set(9, 20, '#a6b8cc'); c.set(18, 20, '#a6b8cc');
  // Heavy iron pauldrons
  c.rect(5, 9, 4, 6, '#424c5c'); c.set(6, 8, '#71839e');
  c.rect(19, 9, 4, 6, '#424c5c'); c.set(21, 8, '#71839e');
  // Cylindrical bucket helm
  c.rect(9, 3, 10, 7, '#2c333d');
  c.rect(10, 2, 8, 8, '#3d4754');
  c.rect(11, 2, 6, 8, '#59677a');
  // Furnace grill visor with glowing ember slits
  c.rect(11, 6, 6, 2, '#0f1114');
  c.set(12, 6, '#ff471a'); c.set(13, 6, '#ff9933');
  c.set(14, 6, '#ff9933'); c.set(15, 6, '#ff471a');
  // Armored legs
  c.rect(9, 22, 4, 4, '#242a33'); c.rect(15, 22, 4, 4, '#242a33');
  return c;
}

// ==========================================
// 24. ENEMY BOSS GOLEM (36x36 Locomotive Titan)
// ==========================================
function genEnemyBossGolem() {
  const c = new PixelCanvas(36, 36);
  // Colossal Shadow
  for (let x = 6; x < 30; x++) { c.set(x, 34, '#000000', 160); c.set(x, 33, '#000000', 190); }
  // Massive locomotive boiler torso
  c.rect(7, 10, 22, 18, '#1f2229');
  c.rect(8, 11, 20, 16, '#313742');
  c.rect(10, 12, 16, 14, '#495261');
  // Twin exhaust smokestacks
  c.rect(8, 3, 4, 8, '#262930'); c.rect(9, 2, 2, 2, '#667387');
  c.rect(24, 3, 4, 8, '#262930'); c.rect(25, 2, 2, 2, '#667387');
  // Billowing furnace smoke
  c.circle(10, 2, 2, '#8892a1', 180); c.circle(26, 2, 2, '#8892a1', 180);
  // Burning firebox boiler heart
  c.rect(12, 17, 12, 8, '#140c06');
  c.rect(13, 18, 10, 6, '#8f2207');
  c.rect(14, 19, 8, 4, '#e8590c');
  c.rect(15, 20, 6, 2, '#ffe066');
  // Steel furnace bars
  for (let x = 14; x <= 21; x += 2) {
    c.set(x, 18, '#1f2229'); c.set(x, 21, '#1f2229');
  }
  // Iron Cowcatcher Jaw & Skull Crown
  c.rect(11, 6, 14, 5, '#2b303b');
  c.rect(12, 7, 12, 3, '#4f5766');
  // Piercing molten core eyes
  c.set(14, 7, '#ff3300'); c.set(15, 7, '#ffff66');
  c.set(20, 7, '#ffff66'); c.set(21, 7, '#ff3300');
  // Massive steam fist pauldrons
  c.rect(3, 12, 6, 12, '#383f4c'); c.rect(4, 13, 4, 10, '#586375');
  c.rect(27, 12, 6, 12, '#383f4c'); c.rect(28, 13, 4, 10, '#586375');
  // Heavy locomotive treads/pillars
  c.rect(9, 28, 6, 6, '#181b21'); c.rect(21, 28, 6, 6, '#181b21');
  return c;
}

// ==========================================
// 25. ENEMY BONE MAGE (24x24 Skeleton Sorcerer)
// ==========================================
function genEnemyBoneMage() {
  const c = new PixelCanvas(24, 24);
  c.rect(6, 21, 12, 2, [0, 0, 0, 100]);
  // Tattered dark robes
  c.rect(8, 11, 8, 10, '#1a1824');
  c.rect(7, 14, 10, 7, '#29253b');
  c.set(8, 21, '#12101a'); c.set(15, 21, '#12101a');
  // Skeletal ribs & spine visible in robe gap
  c.set(11, 13, '#d6d3c8'); c.set(12, 13, '#d6d3c8');
  c.set(10, 15, '#d6d3c8'); c.set(13, 15, '#d6d3c8');
  // Skull Head & Brass Goggles
  c.rect(9, 4, 6, 6, '#ebe7db');
  c.rect(10, 5, 4, 5, '#ffffff');
  c.set(10, 9, '#302d27'); c.set(11, 9, '#ebe7db'); c.set(12, 9, '#302d27'); c.set(13, 9, '#ebe7db'); // teeth
  // Eye sockets with blazing soul fire
  c.set(10, 6, '#00ffcc'); c.set(13, 6, '#00ffcc');
  c.set(10, 7, '#008066'); c.set(13, 7, '#008066');
  // Rune Staff
  for (let y = 3; y <= 20; y++) c.set(18, y, '#593b22');
  // Staff crystal head
  c.rect(17, 1, 3, 3, '#00e6b8');
  c.set(18, 2, '#ffffff');
  return c;
}

// ==========================================
// 26. GEAR HEAD (24x24 Knight's Steel Barbute Visor)
// ==========================================
function genGearHead() {
  const c = new PixelCanvas(24, 24);
  c.rect(7, 3, 10, 14, '#202836');
  c.rect(8, 2, 8, 15, '#38465c');
  c.rect(9, 2, 6, 15, '#566a8a');
  // Golden crest plume on top
  c.rect(11, 0, 2, 4, '#e0a82b');
  c.set(11, 0, '#fff2a8');
  // Brass rivets & brow reinforcement
  c.rect(7, 7, 10, 2, '#d49b28');
  c.set(8, 7, '#fff1a8'); c.set(15, 7, '#fff1a8');
  // Piercing glowing cyan eye visor slit
  c.rect(8, 10, 8, 2, '#0c1017');
  c.set(9, 10, '#2ee6d3'); c.set(10, 10, '#ffffff');
  c.set(13, 10, '#2ee6d3'); c.set(14, 10, '#ffffff');
  // Lower jaw guard / breath vents
  c.rect(9, 13, 6, 4, '#242e3d');
  c.set(10, 14, '#0c1017'); c.set(13, 14, '#0c1017');
  return c;
}

// ==========================================
// 27. GEAR CHEST (24x24 Reinforced Locomotive Breastplate)
// ==========================================
function genGearChest() {
  const c = new PixelCanvas(24, 24);
  c.rect(3, 4, 5, 6, '#43546e'); c.set(3, 3, '#7590b8');
  c.rect(16, 4, 5, 6, '#43546e'); c.set(20, 3, '#7590b8');
  c.rect(6, 6, 12, 14, '#253042');
  c.rect(7, 7, 10, 12, '#3b4b66');
  c.rect(8, 8, 8, 10, '#546b91');
  // Runic steam boiler core
  c.circle(11.5, 11.5, 3, '#182436');
  c.circle(11.5, 11.5, 2, '#1fbda3');
  c.set(11, 11, '#ffffff'); c.set(12, 11, '#ffffff');
  // Brass pipes along ribs
  c.line(6, 14, 8, 17, '#d49b28');
  c.line(17, 14, 15, 17, '#d49b28');
  // Heavy buckled leather belt
  c.rect(7, 18, 10, 3, '#4a2c13');
  c.rect(10, 18, 4, 3, '#d49b28');
  return c;
}

// ==========================================
// 28. GEAR BOOTS (24x24 Spiked Greaves / Sabatons)
// ==========================================
function genGearBoots() {
  const c = new PixelCanvas(24, 24);
  // Left boot
  c.rect(4, 5, 6, 15, '#253040');
  c.rect(5, 6, 4, 13, '#42536e');
  c.set(5, 7, '#728db5');
  c.rect(4, 4, 6, 4, '#5e759c'); c.set(6, 3, '#94b3de');
  c.rect(2, 16, 8, 5, '#2b3647');
  c.rect(1, 18, 6, 3, '#42536e');
  c.set(1, 19, '#728db5');
  c.set(9, 18, '#d49b28'); c.set(10, 18, '#ffe88a');

  // Right boot
  c.rect(14, 5, 6, 15, '#253040');
  c.rect(15, 6, 4, 13, '#42536e');
  c.set(17, 7, '#728db5');
  c.rect(14, 4, 6, 4, '#5e759c'); c.set(16, 3, '#94b3de');
  c.rect(14, 16, 8, 5, '#2b3647');
  c.rect(17, 18, 6, 3, '#42536e');
  c.set(22, 19, '#728db5');
  c.set(13, 18, '#d49b28'); c.set(12, 18, '#ffe88a');
  return c;
}

// ==========================================
// 29. GEAR RING (24x24 Gyro Engine Signet Ring)
// ==========================================
function genGearRing() {
  const c = new PixelCanvas(24, 24);
  c.circle(11.5, 11.5, 8, '#734d13');
  c.circle(11.5, 11.5, 7, '#c28723');
  c.circle(11.5, 11.5, 5, [0, 0, 0, 0]);
  c.set(8, 5, '#fff1a8'); c.set(9, 4, '#fff1a8');
  [[11, 2], [12, 2], [11, 21], [12, 21], [2, 11], [2, 12], [21, 11], [21, 12]].forEach(([x, y]) => {
    c.set(x, y, '#e0a82b');
  });
  c.circle(11.5, 11.5, 3, '#8f1523');
  c.circle(11.5, 11.5, 2, '#e6273d');
  c.set(11, 11, '#ffffff');
  return c;
}

// ==========================================
// 30. PROJECTILE ARROW (20x20 Aerodynamic Steel Arrow)
// ==========================================
function genProjectileArrow() {
  const c = new PixelCanvas(20, 20);
  // Arrow pointing right
  c.line(4, 10, 16, 10, '#8c5826');
  c.line(4, 9, 16, 9, '#593614');
  c.set(10, 10, '#ffe066'); c.set(11, 10, '#ffe066'); // rune glow
  // Steel Broadhead Tip
  c.set(19, 10, '#ffffff');
  c.set(18, 9, '#d9e2ec'); c.set(18, 10, '#d9e2ec'); c.set(18, 11, '#d9e2ec');
  c.set(17, 8, '#9fb3c8'); c.set(17, 12, '#9fb3c8');
  c.set(16, 7, '#486581'); c.set(16, 13, '#486581');
  // Cyan Eagle Fletching
  c.set(3, 8, '#62b0e8'); c.set(4, 8, '#62b0e8'); c.set(2, 7, '#3b82f6');
  c.set(3, 11, '#62b0e8'); c.set(4, 11, '#62b0e8'); c.set(2, 12, '#3b82f6');
  c.set(1, 10, '#1d4ed8');
  return c;
}

// ==========================================
// 31. PROJECTILE MAGIC (20x20 Arcane Plasma Energy Orb)
// ==========================================
function genProjectileMagic() {
  const c = new PixelCanvas(20, 20);
  c.circle(10, 10, 7, [15, 185, 230, 70]);
  c.circle(10, 10, 5, [25, 215, 250, 160]);
  c.circle(10, 10, 3, '#00d2d3');
  c.circle(10, 10, 1.5, '#ffffff');
  c.set(3, 9, '#54a0ff'); c.set(4, 12, '#00d2d3');
  c.set(6, 6, '#48dbfb'); c.set(15, 5, '#c8d6e5');
  c.set(16, 13, '#48dbfb'); c.set(2, 10, '#2e86de');
  return c;
}

// ==========================================
// 32. PROJECTILE SLASH (24x24 Radiant Blade Wind Arc)
// ==========================================
function genProjectileSlash() {
  const c = new PixelCanvas(24, 24);
  const arcPoints = [
    [10, 3], [13, 5], [16, 8], [18, 12], [16, 16], [13, 19], [10, 21]
  ];
  arcPoints.forEach(([x, y]) => {
    c.set(x, y, '#ffffff');
    c.set(x - 1, y, '#c7ecee');
    c.set(x - 2, y, '#7ed6df');
    c.set(x - 3, y, '#22a6b3');
    c.set(x - 4, y, [48, 51, 107, 120]);
  });
  c.set(19, 12, '#ffffff');
  c.set(20, 12, '#ffffff');
  return c;
}

// ==========================================
// 33. PROJECTILE ACID DART (20x20 Venom Chitin Thorn)
// ==========================================
function genProjectileAcidDart() {
  const c = new PixelCanvas(20, 20);
  c.line(4, 10, 16, 10, '#1e3f20');
  c.line(6, 9, 15, 9, '#2ecc71');
  c.line(6, 11, 15, 11, '#27ae60');
  c.set(18, 10, '#a3e635'); c.set(19, 10, '#ffffff');
  c.set(17, 9, '#65a30d'); c.set(17, 11, '#65a30d');
  c.set(2, 11, '#84cc16'); c.set(3, 8, '#4d7c0f');
  c.set(1, 10, '#bef264');
  return c;
}

// ==========================================
// 34. PROJECTILE DARK SKULL (20x20 Necrotic Void Skull)
// ==========================================
function genProjectileDarkSkull() {
  const c = new PixelCanvas(20, 20);
  c.circle(10, 10, 7, [100, 20, 130, 80]);
  c.circle(10, 10, 5, [140, 40, 180, 180]);
  c.rect(7, 6, 8, 7, '#d1d5db');
  c.rect(8, 13, 6, 3, '#9ca3af');
  c.set(8, 7, '#f3f4f6'); c.set(9, 7, '#f3f4f6');
  c.set(9, 9, '#ef4444'); c.set(12, 9, '#ef4444');
  c.set(9, 14, '#1f2937'); c.set(11, 14, '#1f2937'); c.set(13, 14, '#1f2937');
  c.set(3, 8, '#7e22ce'); c.set(4, 12, '#6b21a8'); c.set(2, 10, '#3b0764');
  return c;
}

// ==========================================
// 35. PROJECTILE SPIRIT FLAME (20x20 Ethereal Wisp Spark)
// ==========================================
function genProjectileSpiritFlame() {
  const c = new PixelCanvas(20, 20);
  c.circle(10, 10, 7, [20, 180, 160, 90]);
  c.circle(10, 10, 5, '#14b8a6');
  c.circle(10, 10, 3, '#5eead4');
  c.circle(10, 10, 1.5, '#ffffff');
  c.set(4, 9, '#2dd4bf'); c.set(3, 10, '#0d9488');
  c.set(5, 12, '#99f6e4'); c.set(15, 8, '#ccfbf1');
  return c;
}

// ==========================================
// 36. OBSTACLE ROCK (24x24 Craggy Iron Ore Boulder)
// ==========================================
function genObstacleRock() {
  const c = new PixelCanvas(24, 24);
  c.circle(11.5, 12.5, 10, '#1e293b');
  c.circle(11.5, 12.5, 9, '#334155');
  c.circle(10.5, 10.5, 7, '#475569');
  c.circle(9.5, 8.5, 5, '#64748b');
  c.line(6, 6, 10, 10, '#94a3b8');
  c.line(11, 11, 16, 8, '#cbd5e1');
  c.set(11, 12, '#f59e0b'); c.set(12, 12, '#fbbf24');
  c.set(13, 13, '#fde68a'); c.set(8, 15, '#d97706');
  c.set(9, 15, '#fbbf24');
  c.rect(5, 19, 14, 3, '#0f172a');
  return c;
}

// ==========================================
// 37. TILE RAIL (24x24 Heavy Locomotive Rail & Ties)
// ==========================================
function genTileRail() {
  const c = new PixelCanvas(24, 24);
  c.rect(0, 0, 24, 24, '#1e1b18');
  for (let y = 0; y < 24; y += 3) {
    for (let x = 0; x < 24; x += 4) {
      if ((x + y) % 2 === 0) c.set(x, y, '#2d2722');
    }
  }
  c.rect(1, 4, 22, 5, '#452b1b');
  c.rect(2, 5, 20, 3, '#5c3a24');
  c.line(2, 4, 21, 4, '#7a4e31');

  c.rect(1, 15, 22, 5, '#452b1b');
  c.rect(2, 16, 20, 3, '#5c3a24');
  c.line(2, 15, 21, 15, '#7a4e31');

  c.rect(5, 0, 4, 24, '#1f2937');
  c.rect(6, 0, 2, 24, '#64748b');
  c.line(6, 0, 6, 23, '#94a3b8');

  c.rect(15, 0, 4, 24, '#1f2937');
  c.rect(16, 0, 2, 24, '#64748b');
  c.line(16, 0, 16, 23, '#94a3b8');

  [[5, 5], [7, 7], [15, 5], [17, 7], [5, 16], [7, 18], [15, 16], [17, 18]].forEach(([x, y]) => {
    c.set(x, y, '#111827');
  });
  return c;
}

// ==========================================
// GENERATE & SAVE ALL ASSETS
// ==========================================
console.log('--- Generating High-Quality Fantasy Pixel Art Assets ---');
saveSprite('tile_floor', genTileFloor());
saveSprite('tile_wall', genTileWall());
saveSprite('door_locked', genDoorLocked());
saveSprite('door_open', genDoorOpen());
saveSprite('player', genPlayer());
saveSprite('enemy_crawler', genEnemyCrawler());
saveSprite('enemy_charger', genEnemyCharger());
saveSprite('enemy_dart_beetle', genEnemyDartBeetle());
saveSprite('enemy_wisp', genEnemyWisp());
saveSprite('enemy_guard', genEnemyGuard());
saveSprite('enemy_boss_golem', genEnemyBossGolem());
saveSprite('enemy_bone_mage', genEnemyBoneMage());
saveSprite('pickup_xp', genPickupXP());
saveSprite('pickup_health', genPickupHealth());
saveSprite('pickup_item', genPickupItem());
saveSprite('chest_closed', genChestClosed());
saveSprite('chest_open', genChestOpen());
saveSprite('companion_pet', genCompanionPet());
saveSprite('obstacle_crate', genObstacleCrate());
saveSprite('obstacle_pillar', genObstaclePillar());
saveSprite('projectile_pulse', genProjectilePulse());
saveSprite('projectile_enemy', genProjectileEnemy());
saveSprite('weapon_sword', genWeaponSword());
saveSprite('weapon_bow', genWeaponBow());
saveSprite('weapon_wand', genWeaponWand());
saveSprite('gear_head', genGearHead());
saveSprite('gear_chest', genGearChest());
saveSprite('gear_boots', genGearBoots());
saveSprite('gear_ring', genGearRing());
saveSprite('projectile_arrow', genProjectileArrow());
saveSprite('projectile_magic', genProjectileMagic());
saveSprite('projectile_slash', genProjectileSlash());
saveSprite('projectile_acid_dart', genProjectileAcidDart());
saveSprite('projectile_dark_skull', genProjectileDarkSkull());
saveSprite('projectile_spirit_flame', genProjectileSpiritFlame());
saveSprite('obstacle_rock', genObstacleRock());
saveSprite('tile_rail', genTileRail());
console.log('--- All 37 Fantasy Pixel Art Assets Generated Successfully! ---');
