import { writeFile } from 'node:fs/promises';
import { fileURLToPath } from 'node:url';
import { renderSchema, schemaUrl } from './render-schema.ts';

await writeFile(schemaUrl, await renderSchema(), 'utf8');
console.log(`Wrote ${fileURLToPath(schemaUrl)}`);
