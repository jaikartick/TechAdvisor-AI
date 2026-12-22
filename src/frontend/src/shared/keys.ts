import { identityScope } from './config';

export const keys = {
  categories: ['categories'] as const,
  products: ['products'] as const,
  product: (id: string) => ['product', id] as const,
  stock: ['stock'] as const,
  stockItem: (id: string) => ['stock', id] as const,
  customer: ['customer', identityScope] as const,
  cart: ['cart', identityScope] as const,
  quote: ['quote', identityScope] as const,
  orders: ['orders', identityScope] as const,
  order: (id: string) => ['order', identityScope, id] as const,
};
