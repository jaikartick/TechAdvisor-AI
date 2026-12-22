import { describe, it, expect, vi } from 'vitest';
import { request, ApiError, retryRead } from './http';
import { cartSchema, productSummarySchema } from './contracts';
import { summary } from '../test/fixtures';
describe('HTTP boundary', () => {
  it('decodes 204 as null for an absent cart', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response(null, { status: 204 })));
    expect(await request('/api/cart', cartSchema.nullable())).toBeNull();
  });
  it('preserves Problem Details and trace ID', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue(
        new Response(
          JSON.stringify({
            detail: 'Cart changed. Reload it.',
            traceId: 'trace-10',
            errors: { Quantity: ['Invalid quantity'] },
          }),
          { status: 409 },
        ),
      ),
    );
    await expect(request('/api/cart', cartSchema)).rejects.toMatchObject({
      status: 409,
      message: 'Cart changed. Reload it.',
      traceId: 'trace-10',
      fieldErrors: { Quantity: ['Invalid quantity'] },
    });
  });
  it('rejects a successful response with invalid shape', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue(new Response(JSON.stringify({ id: 'bad' }), { status: 200 })),
    );
    await expect(request('/api/products', productSummarySchema)).rejects.toMatchObject({
      kind: 'contract',
      status: 200,
    });
  });
  it('normalizes decimal strings permitted by OpenAPI', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue(new Response(JSON.stringify({ ...summary, amount: '42999.50' }))),
    );
    expect((await request('/api/products', productSummarySchema)).amount).toBe(42999.5);
  });
  it('does not retry validation conflicts or contract defects', () => {
    expect(retryRead(0, new ApiError('conflict', 409))).toBe(false);
    expect(retryRead(0, new ApiError('contract', 200, 'contract'))).toBe(false);
    expect(retryRead(0, new ApiError('server', 503))).toBe(true);
    expect(retryRead(1, new ApiError('server', 503))).toBe(false);
  });
});
