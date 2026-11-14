import fs from 'fs';

const eq = fs.readFileSync('src/data/equipment.ts', 'utf8');
const pr = fs.readFileSync('src/scenes/PreloadScene.ts', 'utf8');
const wp = fs.readFileSync('src/data/weapons.ts', 'utf8');
const en = fs.readFileSync('src/data/enemies.ts', 'utf8');

function checkKeys(source, pattern, name) {
  const matches = source.match(pattern) || [];
  const keys = matches.map(m => m.replace(/.*['"]([^'"]+)['"].*/, '$1'));
  const missing = keys.filter(k => !pr.includes(`'${k}'`) && !pr.includes(`"${k}"`));
  console.log(`${name} missing textures:`, missing);
}

checkKeys(eq, /spriteKey:\s*['"][^'"]+['"]/g, 'equipment');
checkKeys(wp, /projectile_[\w]+/g, 'weapons projectiles');
checkKeys(wp, /icon_[\w]+/g, 'weapons icons');
checkKeys(en, /spriteKey:\s*['"][^'"]+['"]/g, 'enemies');
