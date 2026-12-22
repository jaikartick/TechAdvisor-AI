import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { keys } from '../../shared/keys';
import { ApiError } from '../../shared/http';
import { getCart, setCartItem, removeCartItem } from './api';
import { readPendingAttempt } from '../orders/checkoutAttempt';
type Change =
  | { kind: 'set'; productId: string; quantity: number; revision: string | null }
  | { kind: 'remove'; productId: string; revision: string };
export function useCart(enabled = true) {
  return useQuery({
    queryKey: keys.cart,
    queryFn: ({ signal }) => getCart(signal),
    enabled,
    staleTime: 10000,
  });
}
export function useCartChange() {
  const client = useQueryClient();
  return useMutation({
    mutationKey: keys.cart,
    mutationFn: (change: Change) => {
      if (readPendingAttempt())
        throw new Error('Resolve the pending checkout before changing your cart.');
      return change.kind === 'set'
        ? setCartItem(change.productId, change.quantity, change.revision)
        : removeCartItem(change.productId, change.revision);
    },
    onSuccess: async (cart) => {
      await client.cancelQueries({ queryKey: keys.cart });
      client.setQueryData(keys.cart, cart);
      await client.invalidateQueries({ queryKey: keys.quote });
    },
    onError: async (error) => {
      if (
        error instanceof ApiError &&
        (error.status === 409 || error.kind !== 'http' || error.status >= 500)
      ) {
        await Promise.all([
          client.invalidateQueries({ queryKey: keys.cart }),
          client.invalidateQueries({ queryKey: keys.quote }),
        ]);
      }
    },
  });
}
