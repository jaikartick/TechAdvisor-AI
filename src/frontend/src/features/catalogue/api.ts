import {
  categorySchema,
  productSummarySchema,
  productSchema,
  stockSchema,
  pagedSchema,
} from '../../shared/contracts';
import type { Category } from '../../shared/contracts';
import { request } from '../../shared/http';
export type SearchFilters = {
  search: string;
  category: string;
  brand: string;
  min: string;
  max: string;
  currency: string;
  sort: 'name' | 'price-asc' | 'price-desc' | 'newest';
  page: number;
};
export const PAGE_SIZE = 12;
export function searchProducts(filters: SearchFilters, signal?: AbortSignal) {
  const query = new URLSearchParams({
    PageNumber: String(filters.page),
    PageSize: String(PAGE_SIZE),
    IncludeInactive: 'false',
    SortBy: filters.sort.startsWith('price') ? '1' : filters.sort === 'newest' ? '2' : '0',
    SortDescending: String(filters.sort === 'price-desc' || filters.sort === 'newest'),
  });
  const fields = {
    SearchTerm: filters.search,
    CategoryId: filters.category,
    Brand: filters.brand,
    MinPrice: filters.min,
    MaxPrice: filters.max,
    Currency: filters.currency,
  };
  Object.entries(fields).forEach(([key, value]) => {
    if (value) query.set(key, value);
  });
  return request('/api/products?' + query, pagedSchema(productSummarySchema), { signal });
}
export async function getCategories(signal?: AbortSignal) {
  const result: Category[] = [];
  let page = 1;
  for (;;) {
    const data = await request(
      '/api/categories?' + new URLSearchParams({ pageNumber: String(page), pageSize: '100' }),
      pagedSchema(categorySchema),
      { signal },
    );
    result.push(...data.items);
    if (!data.hasNextPage) return result;
    page++;
  }
}
export function getProduct(id: string, signal?: AbortSignal) {
  return request('/api/products/' + encodeURIComponent(id), productSchema, { signal });
}
export function getStock(id: string, signal?: AbortSignal) {
  return request('/api/inventory/' + encodeURIComponent(id), stockSchema, { signal });
}
