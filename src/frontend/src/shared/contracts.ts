import { z } from 'zod';

// ASP.NET's OpenAPI document allows JSON numbers or numeric strings.
// Reject blank strings and non-finite values rather than using unchecked casts.
const numeric = z
  .union([
    z.number(),
    z
      .string()
      .regex(/^-?\d+(?:\.\d+)?$/)
      .transform(Number),
  ])
  .pipe(z.number().finite());
const integer = numeric.pipe(z.number().int().nonnegative());
const money = numeric.pipe(z.number().nonnegative());
export const guid = z.guid().refine((x) => x !== '00000000-0000-0000-0000-000000000000');
const currency = z.string().regex(/^[A-Za-z]{3}$/);
const dateTime = z.iso.datetime({ offset: true });
export const categorySchema = z.object({
  id: guid,
  name: z.string(),
  slug: z.string(),
  description: z.string().nullable(),
});
export const productSummarySchema = z.object({
  id: guid,
  name: z.string(),
  slug: z.string(),
  brand: z.string(),
  sku: z.string(),
  categoryId: guid,
  amount: money,
  currency,
  isActive: z.boolean(),
});
export const productSchema = productSummarySchema.extend({
  description: z.string().nullable(),
  specifications: z.array(z.object({ name: z.string(), value: z.string() })),
  createdAt: dateTime,
  updatedAt: dateTime,
});
export const stockSchema = z.object({
  productId: guid,
  availableQuantity: integer,
  reservedQuantity: integer,
});
export const cartSchema = z.object({
  id: guid,
  customerId: guid,
  revision: guid,
  items: z.array(z.object({ productId: guid, quantity: integer.pipe(z.number().min(1).max(999)) })),
});
export const customerSchema = z.object({
  id: guid,
  displayName: z.string(),
  createdAt: dateTime,
  updatedAt: dateTime,
});
export const quoteLineSchema = z.object({
  productId: guid,
  sku: z.string(),
  name: z.string(),
  quantity: integer,
  unitPrice: money,
  currency,
});
export const quoteSchema = z.object({
  cartId: guid,
  revision: guid,
  fingerprint: z.string().regex(/^[a-fA-F0-9]{64}$/),
  total: money,
  currency,
  items: z.array(quoteLineSchema).min(1),
});
export const orderSchema = z.object({
  id: guid,
  cartId: guid,
  status: z.string(),
  total: money,
  currency,
  createdAt: dateTime,
  cancelledAt: dateTime.nullable(),
  items: z.array(quoteLineSchema),
});
export const checkoutRequestSchema = quoteSchema
  .pick({ cartId: true, revision: true, fingerprint: true })
  .extend({ confirmed: z.literal(true) });
export const problemSchema = z.object({
  title: z.string().nullish(),
  detail: z.string().nullish(),
  traceId: z.string().optional(),
  errors: z.record(z.string(), z.array(z.string())).optional(),
});
export const askAssistantRequestSchema = z.object({
  question: z.string().min(1).max(2000).refine((value) => value.trim().length > 0, 'Question is required.' ),
});
export const askAssistantResponseSchema = z.object({
  answer: z.string().refine((value) => value.trim().length > 0, 'Answer must not be empty.' ),
});
export type AskAssistantRequest = z.infer<typeof askAssistantRequestSchema>;
export type AskAssistantResponse = z.infer<typeof askAssistantResponseSchema>;

export function pagedSchema<T extends z.ZodType>(item: T) {
  return z.object({
    items: z.array(item),
    totalCount: integer,
    pageNumber: integer,
    pageSize: integer,
    totalPages: integer,
    hasNextPage: z.boolean(),
    hasPreviousPage: z.boolean(),
  });
}
export type Category = z.infer<typeof categorySchema>;
export type ProductSummary = z.infer<typeof productSummarySchema>;
export type Product = z.infer<typeof productSchema>;
export type Stock = z.infer<typeof stockSchema>;
export type Cart = z.infer<typeof cartSchema>;
export type Customer = z.infer<typeof customerSchema>;
export type QuoteLine = z.infer<typeof quoteLineSchema>;
export type CheckoutQuote = z.infer<typeof quoteSchema>;
export type Order = z.infer<typeof orderSchema>;
export type CheckoutRequest = z.infer<typeof checkoutRequestSchema>;
