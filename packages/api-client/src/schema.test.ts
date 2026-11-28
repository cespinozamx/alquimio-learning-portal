import { readFile } from 'node:fs/promises';
import { describe, expect, it } from 'vitest';
import { renderSchema, schemaUrl } from '../scripts/render-schema.ts';

// ST-1.09 / doc 16 §1: the TS client is generated from the OpenAPI contract, never written by hand.
describe('generated API client', () => {
  it('ST-1.09 the committed client types match the OpenAPI snapshot', async () => {
    const committed = await readFile(schemaUrl, 'utf8');

    expect(committed).toBe(await renderSchema());
  });
});
