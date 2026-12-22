import { test, expect } from '@playwright/test';
import {
  ids,
  category,
  summary,
  product,
  stock,
  customer,
  cart,
  quote,
  order,
  paged,
} from '../src/test/fixtures';

// Contract-shaped network double. No claim that .NET or PostgreSQL ran here.
test('shopper creates profile, filters, manages cart, recovers lost checkout and cancels', async ({
  page,
}) => {
  let profile = false,
    cartRevision = ids.revision,
    qty = 0,
    exists = false,
    placed = false,
    cancelled = false;
  let checkoutKey: string | undefined;
  let checkoutPayload: unknown;
  let checkoutRequests = 0;
  let conflictOnce = true;
  await page.route('**/api/**', async (route) => {
    const req = route.request();
    const url = new URL(req.url());
    const path = url.pathname;
    const method = req.method();
    const json = (body: unknown, status = 200) => route.fulfill({ status, json: body });
    const problem = (detail: string, status: number) =>
      json({ detail, title: 'Request failed', status, traceId: 'test-trace' }, status);
    if (path === '/api/categories') return json(paged([category], 100));
    if (path === '/api/products')
      return json(paged(url.searchParams.get('SearchTerm') === 'not found' ? [] : [summary]));
    if (path === '/api/products/' + ids.product) return json(product);
    if (path === '/api/inventory/' + ids.product)
      return json({ ...stock, availableQuantity: placed && !cancelled ? 4 : 5 });
    if (
      path.startsWith('/api/cart') ||
      path.startsWith('/api/orders') ||
      path === '/api/customers/me'
    ) {
      expect(req.headers()['x-techadvisor-customer']).toBe(ids.customer);
    }
    if (path === '/api/customers/me') {
      if (method === 'GET')
        return profile ? json(customer) : problem('Customer profile not found.', 404);
      expect(method).toBe('PUT');
      expect(req.postDataJSON()).toEqual({ displayName: 'Demo shopper' });
      profile = true;
      return json(customer);
    }
    const currentCart = () => ({
      ...cart,
      revision: cartRevision,
      items: qty ? [{ productId: ids.product, quantity: qty }] : [],
    });
    if (path === '/api/cart') return exists ? json(currentCart()) : route.fulfill({ status: 204 });
    if (path === '/api/cart/items/' + ids.product && method === 'PUT') {
      const body = req.postDataJSON();
      expect(body.expectedRevision).toBe(exists ? cartRevision : null);
      if (exists && conflictOnce) {
        conflictOnce = false;
        cartRevision = ids.newRevision;
        return problem('Cart changed. Reload it.', 409);
      }
      qty = body.quantity;
      exists = true;
      cartRevision = crypto.randomUUID();
      return json(currentCart());
    }
    if (path === '/api/orders/quote')
      return qty
        ? json({
            ...quote,
            revision: cartRevision,
            total: 42999 * qty,
            items: [{ ...quote.items[0], quantity: qty }],
          })
        : problem('Cart is empty.', 409);
    if (path === '/api/orders/checkout') {
      checkoutRequests++;
      const key = req.headers()['idempotency-key'];
      expect(key).toBeTruthy();
      if (!placed) {
        expect(req.postDataJSON()).toEqual({
          cartId: ids.cart,
          revision: cartRevision,
          fingerprint: quote.fingerprint,
          confirmed: true,
        });
        checkoutKey = key;
        checkoutPayload = req.postDataJSON();
        placed = true;
        qty = 0;
        cartRevision = ids.newRevision;
        // Server committed, but the response was lost on the network.
        return route.abort('failed');
      }
      expect(key).toBe(checkoutKey);
      expect(req.postDataJSON()).toEqual(checkoutPayload);
      return json(order);
    }
    if (path === '/api/orders')
      return json(placed ? [{ ...order, status: cancelled ? 'Cancelled' : 'Placed' }] : []);
    if (path === '/api/orders/' + ids.order)
      return json({ ...order, status: cancelled ? 'Cancelled' : 'Placed' });
    if (path === '/api/orders/' + ids.order + '/cancel') {
      cancelled = true;
      return json({ ...order, status: 'Cancelled', cancelledAt: '2026-12-21T10:05:00+00:00' });
    }
    return problem('Unexpected request ' + method + ' ' + path, 500);
  });
  await page.goto('/');
  await expect(page.getByRole('heading', { name: 'Orion Study 14' })).toBeVisible();
  await page.getByLabel('Search products').fill('not found');
  await page.getByRole('button', { name: 'Apply filters' }).click();
  await expect(page.getByRole('heading', { name: 'No products found' })).toBeVisible();
  await expect(page).toHaveURL(/q=not\+found/);
  await page.getByRole('button', { name: 'Clear filters' }).first().click();
  await page.getByRole('link', { name: 'Details' }).click();
  await page.getByRole('link', { name: 'Create profile to add to cart' }).click();
  await page.getByLabel('Display name').fill('Demo shopper');
  await page.getByRole('button', { name: 'Save profile' }).click();
  await expect(page.getByText('Profile saved.')).toBeVisible();
  await page.getByRole('link', { name: 'Explore', exact: true }).click();
  await page.getByRole('link', { name: 'Details' }).click();
  await page.getByRole('button', { name: 'Add to cart' }).click();
  await page.getByRole('link', { name: 'View cart' }).click();
  await page.getByRole('spinbutton', { name: 'Quantity for Orion Study 14' }).fill('2');
  await page.getByRole('button', { name: 'Update', exact: true }).click();
  await expect(page.getByRole('alert').filter({ hasText: 'Cart changed' })).toBeVisible();
  await page.getByRole('spinbutton', { name: 'Quantity for Orion Study 14' }).fill('2');
  await page.getByRole('button', { name: 'Update', exact: true }).click();
  await expect.poll(() => qty).toBe(2);
  // Return to one item for the fixed order response.
  await page.getByRole('spinbutton', { name: 'Quantity for Orion Study 14' }).fill('1');
  await page.getByRole('button', { name: 'Update', exact: true }).click();
  await expect.poll(() => qty).toBe(1);
  await page.getByRole('link', { name: 'Review checkout' }).click();
  await expect(page.getByText('Server total')).toBeVisible();
  await expect(page.getByRole('button', { name: 'Place simulated order' })).toBeDisabled();
  await page
    .getByRole('checkbox', { name: 'I confirm these items and the displayed total.' })
    .check();
  await page.getByRole('button', { name: 'Place simulated order' }).click();
  await expect(page.getByRole('heading', { name: 'Checkout recovery' })).toBeVisible();
  await page.reload();
  await page.getByRole('button', { name: 'Retry same checkout' }).click();
  await expect(page.getByRole('heading', { name: 'Order ' + ids.order.slice(0, 8) })).toBeVisible();
  expect(checkoutRequests).toBe(2);
  page.once('dialog', (dialog) => dialog.accept());
  await page.getByRole('button', { name: 'Cancel order' }).click();
  await expect(page.getByText('Cancelled', { exact: true })).toBeVisible();
  await page.getByRole('link', { name: 'Back to orders' }).click();
  await expect(page.getByRole('heading', { name: 'Your orders' })).toBeVisible();
  await expect(page.getByText('Cancelled', { exact: true })).toBeVisible();
  await page.screenshot({ path: 'test-results/orders-desktop.png', fullPage: true });
  await page.setViewportSize({ width: 390, height: 844 });
  await page.getByRole('link', { name: 'Explore', exact: true }).click();
  await expect(page.getByRole('heading', { name: 'Orion Study 14' })).toBeVisible();
  expect(await page.evaluate(() => document.documentElement.scrollWidth <= window.innerWidth)).toBe(
    true,
  );
  await page.screenshot({ path: 'test-results/catalogue-mobile.png', fullPage: true });
});
