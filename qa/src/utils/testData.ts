import { randomUUID } from 'node:crypto';

export interface ShippingAddressPayload {
  recipientName: string;
  phone: string;
  city: string;
  streetAddress: string;
  postalCode: string;
}

export function uniqueEmail(prefix: string): string {
  return `${prefix}-${randomUUID().slice(0, 8)}@torq.dev`;
}

export function uniqueClientIp(): string {
  const b = Math.floor(Math.random() * 200) + 1;
  const c = Math.floor(Math.random() * 200) + 1;
  const d = Math.floor(Math.random() * 200) + 1;
  return `10.${b}.${c}.${d}`;
}

export function uniqueIdempotencyKey(prefix: string = 'qa-order'): string {
  return `${prefix}-${randomUUID()}`;
}

export function buildShippingAddress(
  overrides?: Partial<ShippingAddressPayload>,
): ShippingAddressPayload {
  return {
    recipientName: 'Olena Petrenko',
    phone: '+380501234567',
    city: 'Kyiv',
    streetAddress: 'Khreshchatyk St, 10',
    postalCode: '01001',
    ...overrides,
  };
}

/** Extracts a named cookie value from one or more `Set-Cookie` headers. */
export function extractCookieValue(
  setCookieHeaders: string[],
  cookieName: string,
): string | null {
  for (const header of setCookieHeaders) {
    const [pair] = header.split(';');
    if (!pair) continue;
    const eqIndex = pair.indexOf('=');
    if (eqIndex <= 0) continue;
    const name = pair.slice(0, eqIndex).trim();
    if (name === cookieName) {
      return pair.slice(eqIndex + 1).trim();
    }
  }
  return null;
}

export function getSetCookieHeaders(headers: Record<string, string> | { name: string; value: string }[]): string[] {
  if (Array.isArray(headers)) {
    return headers
      .filter((h) => h.name.toLowerCase() === 'set-cookie')
      .map((h) => h.value);
  }
  const value = headers['set-cookie'];
  return value ? [value] : [];
}
