import { Link, useSearchParams } from 'react-router-dom';
import { ChevronLeft, ChevronRight, ArrowRight } from 'lucide-react';
import { RequireCustomer } from '../profile/RequireCustomer';
import { useOrders } from './queries';
import { ErrorNotice, Loading, Empty } from '../../shared/feedback';
import { formatDate, formatMoney } from '../../shared/format';
const SIZE = 20;
function OrderList() {
  const [params, setParams] = useSearchParams();
  const n = Number(params.get('page') || 1);
  const page = Number.isInteger(n) && n >= 1 && n <= 100000 ? n : 1;
  const query = useOrders(page, SIZE);
  if (query.isPending) return <Loading label="Loading orders…" />;
  if (query.isError)
    return <ErrorNotice error={query.error} onRetry={() => void query.refetch()} />;
  return (
    <>
      {query.data.length === 0 ? (
        <Empty title={page === 1 ? 'No orders yet' : 'No more orders'}>
          <p>
            {page === 1
              ? 'Your simulated purchases will appear here.'
              : 'Return to a previous page.'}
          </p>
          <Link to="/products" className="button primary">
            Explore products
          </Link>
        </Empty>
      ) : (
        <div className="order-list">
          {query.data.map((order) => (
            <article key={order.id} className="panel order-row">
              <div>
                <span
                  className={'order-status ' + (order.status === 'Placed' ? 'placed' : 'cancelled')}
                >
                  {order.status}
                </span>
                <h2>Order {order.id.slice(0, 8).toUpperCase()}</h2>
                <p className="muted small-text">
                  {formatDate(order.createdAt)} · {order.items.length} product lines
                </p>
              </div>
              <strong>{formatMoney(order.total, order.currency)}</strong>
              <Link to={'/orders/' + order.id} className="detail-link">
                View order <ArrowRight size={16} />
              </Link>
            </article>
          ))}
        </div>
      )}
      <nav className="pagination" aria-label="Order pages">
        <button
          className="button secondary"
          disabled={page === 1}
          onClick={() => setParams({ page: String(page - 1) })}
        >
          <ChevronLeft size={16} /> Previous
        </button>
        <span>Page {page}</span>
        <button
          className="button secondary"
          disabled={query.data.length < SIZE || page >= 100000}
          onClick={() => setParams({ page: String(page + 1) })}
        >
          Next <ChevronRight size={16} />
        </button>
      </nav>
    </>
  );
}
export default function OrdersPage() {
  return (
    <>
      <header className="page-heading">
        <h1>Your orders</h1>
        <p className="muted">Review your simulated order history.</p>
      </header>
      <RequireCustomer>
        <OrderList />
      </RequireCustomer>
    </>
  );
}
