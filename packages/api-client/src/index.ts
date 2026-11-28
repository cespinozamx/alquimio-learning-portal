import createClient, { type Client, type ClientOptions } from 'openapi-fetch';
import type { paths } from './schema';

export type { paths };

export type ApiClient = Client<paths>;

/**
 * Typed client for the Platform API (doc 16). Only the BFF calls it (ADR-014), so the base URL is the internal API
 * address and tokens are added server-side, never in the browser.
 */
export function createApiClient(options: ClientOptions & { baseUrl: string }): ApiClient {
  return createClient<paths>(options);
}
