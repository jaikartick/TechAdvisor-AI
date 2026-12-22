import { z } from 'zod';
import { quoteSchema, orderSchema } from '../../shared/contracts';
import { request } from '../../shared/http';
import { checkoutBody } from './checkoutAttempt';
import type { CheckoutAttempt } from './checkoutAttempt';

export function getQuote(signal?: AbortSignal) {
  return request('/api/orders/quote', quoteSchema, { customer: true, signal });
}
export function checkout(attempt: CheckoutAttempt) {
  return request('/api/orders/checkout', orderSchema, {
    method: 'POST',
    customer: true,
    body: checkoutBody(attempt),
    idempotencyKey: attempt.key,
  });
}
export function listOrders(page: number, pageSize: number, signal?: AbortSignal) {
  return request(
    '/api/orders?' + new URLSearchParams({ page: String(page), pageSize: String(pageSize) }),
    z.array(orderSchema),
    { customer: true, signal },
  );
}
export function getOrder(id: string, signal?: AbortSignal) {
  return request('/api/orders/' + encodeURIComponent(id), orderSchema, { customer: true, signal });
}
export function cancelOrder(id: string) {
  return request('/api/orders/' + encodeURIComponent(id) + '/cancel', orderSchema, {
    method: 'POST',
    customer: true,
  });
}
