import { z } from 'zod';
import { quoteSchema, checkoutRequestSchema } from '../../shared/contracts';
import type { CheckoutQuote } from '../../shared/contracts';
import { identityScope } from '../../shared/config';

const attemptSchema = z.object({ key: z.guid(), quote: quoteSchema });
export type CheckoutAttempt = z.infer<typeof attemptSchema>;
const storageKey = () => `techadvisor.checkout.v1:${identityScope}`;

// Session storage survives refresh in this tab. Fail closed if unavailable or
// corrupted; silently generating a replacement key could duplicate a purchase.
export function readPendingAttempt(): CheckoutAttempt | null {
  const raw = sessionStorage.getItem(storageKey());
  if (raw === null) return null;
  try {
    return attemptSchema.parse(JSON.parse(raw));
  } catch {
    throw new Error(
      'The pending checkout record is unreadable. Inspect order history before manually clearing session storage.',
    );
  }
}
export function createAttempt(quote: CheckoutQuote): CheckoutAttempt {
  if (readPendingAttempt()) throw new Error('Resolve your existing pending checkout first.');
  const attempt = { key: crypto.randomUUID(), quote };
  sessionStorage.setItem(storageKey(), JSON.stringify(attempt));
  return attempt;
}
export function checkoutBody(attempt: CheckoutAttempt) {
  return checkoutRequestSchema.parse({ ...attempt.quote, confirmed: true });
}
export function clearAttempt(key: string) {
  if (readPendingAttempt()?.key === key) sessionStorage.removeItem(storageKey());
}
