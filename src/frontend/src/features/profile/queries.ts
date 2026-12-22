import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { getCustomer, saveCustomer } from './api';
import { keys } from '../../shared/keys';
export function useCustomer() {
  return useQuery({ queryKey: keys.customer, queryFn: ({ signal }) => getCustomer(signal) });
}
export function useSaveCustomer() {
  const client = useQueryClient();
  return useMutation({
    mutationFn: saveCustomer,
    onSuccess: async (customer) => {
      client.setQueryData(keys.customer, customer);
      await Promise.all([
        client.invalidateQueries({ queryKey: keys.cart }),
        client.invalidateQueries({ queryKey: keys.orders }),
      ]);
    },
  });
}
