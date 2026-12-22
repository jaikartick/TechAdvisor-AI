export const ids = {
  customer: '6c28f4f7-b9b3-4b97-bf1b-1621bb772211',
  category: '11111111-1111-4111-8111-111111111111',
  product: '22222222-2222-4222-8222-222222222222',
  cart: '33333333-3333-4333-8333-333333333333',
  revision: '44444444-4444-4444-8444-444444444444',
  newRevision: '55555555-5555-4555-8555-555555555555',
  order: '66666666-6666-4666-8666-666666666666',
};
const date = '2026-12-21T10:00:00+00:00';
export const category = {
  id: ids.category,
  name: 'Laptops',
  slug: 'laptops',
  description: 'Fictional electronics',
};
export const summary = {
  id: ids.product,
  name: 'Orion Study 14',
  slug: 'orion-study-14',
  brand: 'Orion',
  sku: 'DEMO-ORION-14',
  categoryId: ids.category,
  amount: 42999,
  currency: 'INR',
  isActive: true,
};
export const product = {
  ...summary,
  description: 'Fictional development product',
  specifications: [
    { name: 'Memory', value: '16 GB' },
    { name: 'Display', value: '14 inch' },
  ],
  createdAt: date,
  updatedAt: date,
};
export const stock = { productId: ids.product, availableQuantity: 5, reservedQuantity: 0 };
export const customer = {
  id: ids.customer,
  displayName: 'Demo shopper',
  createdAt: date,
  updatedAt: date,
};
export const cart = {
  id: ids.cart,
  customerId: ids.customer,
  revision: ids.revision,
  items: [{ productId: ids.product, quantity: 1 }],
};
export const quote = {
  cartId: ids.cart,
  revision: ids.revision,
  fingerprint: 'a'.repeat(64),
  total: 42999,
  currency: 'INR',
  items: [
    {
      productId: ids.product,
      sku: summary.sku,
      name: summary.name,
      quantity: 1,
      unitPrice: 42999,
      currency: 'INR',
    },
  ],
};
export const order = {
  id: ids.order,
  cartId: ids.cart,
  status: 'Placed',
  total: quote.total,
  currency: quote.currency,
  createdAt: date,
  cancelledAt: null,
  items: quote.items,
};
export const paged = <T>(items: T[], pageSize = 12) => ({
  items,
  totalCount: items.length,
  pageNumber: 1,
  pageSize,
  totalPages: items.length ? 1 : 0,
  hasNextPage: false,
  hasPreviousPage: false,
});
