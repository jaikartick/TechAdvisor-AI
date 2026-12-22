import { describe, it, expect, vi } from 'vitest';
import { setCartItem, removeCartItem } from './api';
import { developmentIdentity } from '../../shared/config';
import { cart, ids } from '../../test/fixtures';
describe('cart wire contract', () => {
  it('uses absolute quantity and includes nullable expectedRevision', async () => {
    const fetchMock = vi.fn().mockResolvedValue(new Response(JSON.stringify(cart)));
    vi.stubGlobal('fetch', fetchMock);
    await setCartItem(ids.product, 2, null);
    const [url, options] = fetchMock.mock.calls[0];
    expect(url).toBe('/api/cart/items/' + ids.product);
    expect(options.method).toBe('PUT');
    expect(JSON.parse(options.body)).toEqual({ quantity: 2, expectedRevision: null });
    expect(options.headers.get('X-TechAdvisor-Customer')).toBe(developmentIdentity);
  });
  it('puts delete expectedRevision in the query string, not body', async () => {
    const fetchMock = vi.fn().mockResolvedValue(new Response(JSON.stringify(cart)));
    vi.stubGlobal('fetch', fetchMock);
    await removeCartItem(ids.product, ids.revision);
    const [url, options] = fetchMock.mock.calls[0];
    expect(url).toBe('/api/cart/items/' + ids.product + '?expectedRevision=' + ids.revision);
    expect(options.method).toBe('DELETE');
    expect(options.body).toBeUndefined();
  });
});
