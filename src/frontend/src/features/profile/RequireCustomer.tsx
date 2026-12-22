import type { ReactNode } from 'react';
import { Link } from 'react-router-dom';
import { useCustomer } from './queries';
import { ErrorNotice, Loading, Empty } from '../../shared/feedback';
export function RequireCustomer({ children }: { children: ReactNode }) {
  const customer = useCustomer();
  if (customer.isPending) return <Loading label="Checking shopper profile…" />;
  if (customer.isError)
    return <ErrorNotice error={customer.error} onRetry={() => void customer.refetch()} />;
  if (!customer.data)
    return (
      <Empty title="Create a shopper profile">
        <p>You need a profile before managing your cart or orders.</p>
        <Link className="button primary" to="/profile">
          Create profile
        </Link>
      </Empty>
    );
  return <>{children}</>;
}
