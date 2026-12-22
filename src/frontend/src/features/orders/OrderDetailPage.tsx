import { Link, useParams } from 'react-router-dom';
import { ArrowLeft } from 'lucide-react';
import { guid } from '../../shared/contracts';
import { RequireCustomer } from '../profile/RequireCustomer';
import { useOrder, useCancelOrder } from './queries';
import { ErrorNotice, Loading, Empty } from '../../shared/feedback';
import { formatDate } from '../../shared/format';
import { QuoteSummary } from './QuoteSummary';
function OrderDetail({ id }: { id: string }) {
  const order = useOrder(id);
  const cancel = useCancelOrder();
  if (order.isPending) return <Loading label="Loading order…" />;
  if (order.isError)
    return <ErrorNotice error={order.error} onRetry={() => void order.refetch()} />;
  const data = order.data;
  return (
    <>
      <header className="page-heading">
        <h1>Order {data.id.slice(0, 8).toUpperCase()}</h1>
        <p className="muted">{formatDate(data.createdAt)} · Simulated order</p>
      </header>
      <div className="cart-layout">
        <QuoteSummary items={data.items} total={data.total} currency={data.currency} />
        <aside className="panel purchase-panel">
          <h2>Order status</h2>
          <span className={'order-status ' + (data.status === 'Placed' ? 'placed' : 'cancelled')}>
            {data.status}
          </span>
          <p className="muted small-text break-word">Order ID: {data.id}</p>
          {data.cancelledAt && <p>Cancelled {formatDate(data.cancelledAt)}</p>}
          {cancel.isError && <ErrorNotice error={cancel.error} />}
          {data.status === 'Placed' && (
            <button
              className="button danger"
              disabled={cancel.isPending || order.isFetching}
              onClick={() => {
                if (window.confirm('Cancel this simulated order?')) cancel.mutate(data.id);
              }}
            >
              {cancel.isPending ? 'Cancelling…' : 'Cancel order'}
            </button>
          )}
        </aside>
      </div>
    </>
  );
}
export default function OrderDetailPage() {
  const id = useParams().id ?? '';
  return (
    <>
      <Link className="back-link" to="/orders">
        <ArrowLeft size={16} /> Back to orders
      </Link>
      {guid.safeParse(id).success ? (
        <RequireCustomer>
          <OrderDetail id={id} />
        </RequireCustomer>
      ) : (
        <Empty title="Invalid order ID" />
      )}
    </>
  );
}
