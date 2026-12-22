import { describe, it, expect } from 'vitest';
import { createAttempt, readPendingAttempt, checkoutBody, clearAttempt } from './checkoutAttempt';
import { quote } from '../../test/fixtures';
describe('checkout recovery', () => {
  it('persists the same key and opaque server quote across reads', () => {
    const attempt = createAttempt(quote);
    expect(readPendingAttempt()).toEqual(attempt);
    expect(checkoutBody(attempt)).toEqual({
      cartId: quote.cartId,
      revision: quote.revision,
      fingerprint: quote.fingerprint,
      confirmed: true,
    });
    expect(() => createAttempt(quote)).toThrow('existing pending checkout');
    clearAttempt('another-key');
    expect(readPendingAttempt()).toEqual(attempt);
    clearAttempt(attempt.key);
    expect(readPendingAttempt()).toBeNull();
  });
});
