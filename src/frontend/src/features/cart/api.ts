import { cartSchema } from '../../shared/contracts';
import { request } from '../../shared/http';
export function getCart(signal?: AbortSignal) {
  return request('/api/cart', cartSchema.nullable(), { customer: true, signal });
}
export function setCartItem(productId: string, quantity: number, expectedRevision: string | null) {
  return request('/api/cart/items/' + encodeURIComponent(productId), cartSchema, {
    method: 'PUT',
    customer: true,
    body: { quantity, expectedRevision },
  });
}
export function removeCartItem(productId: string, expectedRevision: string) {
  const query = new URLSearchParams({ expectedRevision });
  return request('/api/cart/items/' + encodeURIComponent(productId) + '?' + query, cartSchema, {
    method: 'DELETE',
    customer: true,
  });
}
