import { useQuery } from '@tanstack/react-query';
import { getCategories, getProduct, getStock, searchProducts } from './api';
import type { SearchFilters } from './api';
import { keys } from '../../shared/keys';
export function useProducts(filters: SearchFilters, enabled: boolean) {
  return useQuery({
    queryKey: [...keys.products, filters],
    queryFn: ({ signal }) => searchProducts(filters, signal),
    enabled,
  });
}
export function useCategories() {
  return useQuery({
    queryKey: keys.categories,
    queryFn: ({ signal }) => getCategories(signal),
    staleTime: 300000,
  });
}
export function useProduct(id: string, enabled = true) {
  return useQuery({
    queryKey: keys.product(id),
    queryFn: ({ signal }) => getProduct(id, signal),
    enabled,
  });
}
export function useStock(id: string, enabled = true) {
  return useQuery({
    queryKey: keys.stockItem(id),
    queryFn: ({ signal }) => getStock(id, signal),
    enabled,
    staleTime: 10000,
  });
}
