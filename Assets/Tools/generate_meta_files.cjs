const fs = require('fs');
const crypto = require('crypto');

const template = fs.readFileSync('Assets/Art/Sprites/weapon_sword.png.meta', 'utf8');
const files = [
  'enemy_wisp.png', 'enemy_guard.png', 'enemy_boss_golem.png', 'enemy_bone_mage.png',
  'gear_head.png', 'gear_chest.png', 'gear_boots.png', 'gear_ring.png',
  'projectile_arrow.png', 'projectile_magic.png', 'projectile_slash.png',
  'projectile_acid_dart.png', 'projectile_dark_skull.png', 'projectile_spirit_flame.png',
  'obstacle_rock.png', 'tile_rail.png'
];
const dirs = ['Assets/Art/Sprites', 'Assets/Resources/Sprites'];

files.forEach(file => {
  const hash = crypto.createHash('md5').update('fantasy_pixel_art_' + file).digest('hex');
  const meta = template.replace(/guid: [0-9a-f]+/, 'guid: ' + hash);
  dirs.forEach(dir => {
    fs.writeFileSync(dir + '/' + file + '.meta', meta, 'utf8');
    console.log('Created ' + dir + '/' + file + '.meta');
  });
});
