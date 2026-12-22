import { guid } from '../../shared/contracts';
import type { SearchFilters } from './api';

const PRICE = /^\d+(?:\.\d{1,2})?$/;
const sorts = ['name', 'price-asc', 'price-desc', 'newest'] as const;
export function readFilters(params: URLSearchParams): SearchFilters {
  const rawSort = params.get('sort');
  const sort = sorts.find((s) => s === rawSort) ?? 'name';
  const page = Number(params.get('page') || 1);
  return {
    search: params.get('q')?.trim() || '',
    category: params.get('category') || '',
    brand: params.get('brand')?.trim() || '',
    min: params.get('min') || '',
    max: params.get('max') || '',
    currency: params.get('currency')?.trim().toUpperCase() || '',
    sort,
    page: Number.isSafeInteger(page) && page >= 1 && page <= 100000 ? page : 1,
  };
}
export function validateFilters(f: SearchFilters): string | null {
  if (f.category && !guid.safeParse(f.category).success) return 'Choose a valid category.';
  if ((f.min && !PRICE.test(f.min)) || (f.max && !PRICE.test(f.max)))
    return 'Enter non-negative prices with up to two decimal places.';
  if (f.min && f.max && Number(f.min) > Number(f.max))
    return 'Minimum price cannot exceed maximum price.';
  if (f.currency && !/^[A-Z]{3}$/.test(f.currency))
    return 'Enter a three-letter currency, such as INR.';
  if ((f.min || f.max || f.sort.startsWith('price')) && !f.currency)
    return 'Currency is required when filtering or sorting by price.';
  return null;
}
export function writeFilters(f: SearchFilters) {
  const params = new URLSearchParams();
  const values = {
    q: f.search,
    category: f.category,
    brand: f.brand,
    min: f.min,
    max: f.max,
    currency: f.currency,
    sort: f.sort === 'name' ? '' : f.sort,
    page: f.page === 1 ? '' : String(f.page),
  };
  Object.entries(values).forEach(([k, v]) => {
    if (v) params.set(k, v);
  });
  return params;
}
