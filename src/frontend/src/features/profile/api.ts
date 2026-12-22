import { customerSchema } from '../../shared/contracts';
import { request, isNotFound } from '../../shared/http';
export async function getCustomer(signal?: AbortSignal) {
  try {
    return await request('/api/customers/me', customerSchema, { customer: true, signal });
  } catch (e) {
    if (isNotFound(e)) return null;
    throw e;
  }
}
export function saveCustomer(displayName: string) {
  return request('/api/customers/me', customerSchema, {
    method: 'PUT',
    body: { displayName },
    customer: true,
  });
}
