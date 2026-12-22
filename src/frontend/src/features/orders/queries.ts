import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { keys } from '../../shared/keys';
import { checkout, getQuote, listOrders, getOrder, cancelOrder } from './api';
import { clearAttempt } from './checkoutAttempt';
export function useQuote(enabled: boolean) {
  return useQuery({
    queryKey: keys.quote,
    queryFn: ({ signal }) => getQuote(signal),
    enabled,
    staleTime: 0,
    refetchOnMount: 'always',
    retry: false,
  });
}
export function useOrders(page: number, size: number) {
  return useQuery({
    queryKey: [...keys.orders, page, size],
    queryFn: ({ signal }) => listOrders(page, size, signal),
  });
}
export function useOrder(id: string, enabled = true) {
  return useQuery({
    queryKey: keys.order(id),
    queryFn: ({ signal }) => getOrder(id, signal),
    enabled,
  });
}
export function useCheckout() {
  const client = useQueryClient();
  return useMutation({
    mutationFn: checkout,
    onSuccess: async (order, attempt) => {
      // Cache the confirmed server response; do not fabricate the empty cart.
      client.setQueryData(keys.order(order.id), order);
      try {
        clearAttempt(attempt.key);
      } catch {
        // A confirmed response remains authoritative. If storage cannot be
        // cleared, its existing key is still safe to replay.
      }
      await Promise.all(
        [keys.cart, keys.quote, keys.orders, keys.stock].map((queryKey) =>
          client.invalidateQueries({ queryKey }),
        ),
      );
    },
  });
}
export function useCancelOrder() {
  const client = useQueryClient();
  return useMutation({
    mutationFn: cancelOrder,
    onSuccess: async (order) => {
      await client.cancelQueries({ queryKey: keys.order(order.id) });
      client.setQueryData(keys.order(order.id), order);
      await Promise.all(
        [keys.orders, keys.stock, keys.quote].map((queryKey) =>
          client.invalidateQueries({ queryKey }),
        ),
      );
    },
  });
}
