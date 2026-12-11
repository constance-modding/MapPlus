import { readdirSync, readFileSync, writeFileSync, mkdirSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Resvg } from '@resvg/resvg-js';

const root = join(dirname(fileURLToPath(import.meta.url)), '..', '..');
const source = join(root, 'art', 'icons');
const target = join(root, 'src', 'MapPlus', 'Resources', 'icons');
mkdirSync(target, { recursive: true });

for (const file of readdirSync(source).filter((f) => f.endsWith('.svg'))) {
  const svg = readFileSync(join(source, file));
  const png = new Resvg(svg, { fitTo: { mode: 'width', value: 104 } }).render().asPng();
  writeFileSync(join(target, file.replace(/\.svg$/, '.png')), png);
}
console.log('rendered icons to ' + target);
