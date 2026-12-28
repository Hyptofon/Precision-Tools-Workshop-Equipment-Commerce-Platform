import type { APIRequestContext, APIResponse } from '@playwright/test';
import { authResponseSchema, type AuthResponseDto } from '../schemas/auth.schema';
import { extractCookieValue, getSetCookieHeaders, uniqueClientIp } from '../utils/testData';

export const REFRESH_COOKIE_NAME = 'torq_refresh_token';

export interface AuthSession {
  auth: AuthResponseDto;
  accessToken: string;
  refreshCookie: string;
}

/** Typed API helper over Playwright `APIRequestContext` for TORQ L3 tests. */
export class TorqApiClient {
  constructor(private readonly request: APIRequestContext) {}

  async register(email: string, password: string, fullName: string): Promise<APIResponse> {
    return this.request.post('/api/v1/auth/register', {
      data: { email, password, fullName },
    });
  }

  async registerAndGetSession(email: string, password: string, fullName: string): Promise<AuthSession> {
    const response = await this.register(email, password, fullName);
    if (response.status() !== 201) {
      throw new Error(`Expected 201 on register, got ${response.status()}: ${await response.text()}`);
    }
    return this.parseAuthSession(response);
  }

  async login(email: string, password: string, testClientIp: string = uniqueClientIp()): Promise<APIResponse> {
    return this.request.post('/api/v1/auth/login', {
      headers: { 'X-Test-Client-Ip': testClientIp },
      data: { email, password },
    });
  }

  async loginAndGetSession(email: string, password: string, testClientIp: string = uniqueClientIp()): Promise<AuthSession> {
    const response = await this.login(email, password, testClientIp);
    if (response.status() !== 200) {
      throw new Error(`Expected 200 on login, got ${response.status()}: ${await response.text()}`);
    }
    return this.parseAuthSession(response);
  }

  authHeaders(accessToken: string): Record<string, string> {
    return { Authorization: `Bearer ${accessToken}` };
  }

  private async parseAuthSession(response: APIResponse): Promise<AuthSession> {
    const auth = authResponseSchema.parse(await response.json());
    const setCookies = getSetCookieHeaders(response.headersArray());
    const refreshCookie = extractCookieValue(setCookies, REFRESH_COOKIE_NAME);
    if (!refreshCookie) {
      throw new Error(`Missing "${REFRESH_COOKIE_NAME}" cookie in auth response.`);
    }
    return { auth, accessToken: auth.accessToken, refreshCookie };
  }
}
