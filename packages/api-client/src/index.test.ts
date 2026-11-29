import { describe, expect, it } from 'vitest';
import { createApiClient } from './index.ts';

// ST-1.09 / ADR-014: the BFF builds the client with the internal API address; requests go to that base URL.
describe('createApiClient', () => {
  it('ST-1.09 sends requests to the configured base URL', async () => {
    const requested: string[] = [];
    const client = createApiClient({
      baseUrl: 'http://api.internal',
      fetch: (request: Request) => {
        requested.push(request.url);
        return Promise.resolve(new Response('Healthy', { status: 200 }));
      },
    });

    // Any path of the contract works; the health probe needs no parameters.
    await client.GET('/health/live' as never, { parseAs: 'text' } as never);

    expect(requested).toEqual(['http://api.internal/health/live']);
  });
});
