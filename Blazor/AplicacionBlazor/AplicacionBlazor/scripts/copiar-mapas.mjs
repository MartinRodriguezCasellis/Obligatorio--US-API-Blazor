import { cp, mkdir, readFile, readdir, writeFile } from 'node:fs/promises';
import { createHash } from 'node:crypto';
import { dirname, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const lock = JSON.parse(await readFile(resolve(root, 'package-lock.json'), 'utf8'));
const copies = [
    ['leaflet/dist/leaflet.js', 'leaflet/leaflet.js'],
    ['leaflet/dist/leaflet.js.map', 'leaflet/leaflet.js.map'],
    ['leaflet/dist/leaflet.css', 'leaflet/leaflet.css'],
    ['leaflet/dist/images', 'leaflet/images'],
    ['leaflet/LICENSE', 'leaflet/LICENSE'],
    ['@geoman-io/leaflet-geoman-free/dist/leaflet-geoman.min.js', 'leaflet-geoman/leaflet-geoman.min.js'],
    ['@geoman-io/leaflet-geoman-free/dist/leaflet-geoman.min.js.map', 'leaflet-geoman/leaflet-geoman.min.js.map'],
    ['@geoman-io/leaflet-geoman-free/dist/leaflet-geoman.css', 'leaflet-geoman/leaflet-geoman.css'],
    ['@geoman-io/leaflet-geoman-free/dist/leaflet-geoman.css.map', 'leaflet-geoman/leaflet-geoman.css.map'],
    ['@geoman-io/leaflet-geoman-free/LICENSE', 'leaflet-geoman/LICENSE']
];
for (const [source, destination] of copies) {
    const target = resolve(root, 'wwwroot/lib', destination);
    await mkdir(dirname(target), { recursive: true });
    await cp(resolve(root, 'node_modules', source), target, { recursive: true });
}
let notices = '# Licencias y avisos de las dependencias de mapas\n\n';
const packages = [];
for (const [path, entry] of Object.entries(lock.packages)) {
    if (!path) continue;
    const directory = resolve(root, path);
    const metadata = JSON.parse(await readFile(resolve(directory, 'package.json'), 'utf8'));
    packages.push({ name: metadata.name, version: entry.version, license: metadata.license, integrity: entry.integrity });
    notices += `\n## ${metadata.name} ${entry.version} (${metadata.license})\n\n`;
    for (const file of (await readdir(directory)).filter(name => /^(licen[sc]e|copying|notice)(\.|$)/i.test(name)))
        notices += `\n${file}\n\n${await readFile(resolve(directory, file), 'utf8')}\n`;
}
await writeFile(resolve(root, 'wwwroot/lib/MAPAS-LICENCIAS.txt'), notices);
const hashes = [];
for (const [, destination] of copies.filter(([, target]) => /\.(js|css)$/.test(target))) {
    const bytes = await readFile(resolve(root, 'wwwroot/lib', destination));
    hashes.push({ file: destination, sha256: createHash('sha256').update(bytes).digest('hex') });
}
await writeFile(resolve(root, 'wwwroot/lib/mapas-manifest.json'), JSON.stringify({ packages, files: hashes }, null, 2) + '\n');
console.log('Leaflet 1.9.4 y Geoman Free 2.20.6 copiados localmente; licencias e integridad registradas.');
