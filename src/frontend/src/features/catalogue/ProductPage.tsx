import { useState } from 'react';
import type { FormEvent } from 'react';
import { Link, useParams } from 'react-router-dom';
import { ArrowLeft, Package, ShoppingBag } from 'lucide-react';
import { guid } from '../../shared/contracts';
import { useProduct, useStock, useCategories } from './queries';
import { useCustomer } from '../profile/queries';
import { useCart, useCartChange } from '../cart/queries';
import { Loading, ErrorNotice, Empty } from '../../shared/feedback';
import { formatMoney } from '../../shared/format';

function QuantityForm({
  id,
  revision,
  existing,
  available,
  change,
}: {
  id: string;
  revision: string | null;
  existing: number;
  available: number;
  change: ReturnType<typeof useCartChange>;
}) {
  const [qty, setQty] = useState(String(existing || 1));
  const numeric = Number(qty);
  const valid = Number.isInteger(numeric) && numeric >= 1 && numeric <= Math.min(999, available);
  function submit(e: FormEvent) {
    e.preventDefault();
    if (valid && !change.isPending)
      change.mutate({ kind: 'set', productId: id, quantity: numeric, revision });
  }
  return (
    <form className="stack" onSubmit={submit}>
      <label>
        Quantity in cart
        <input
          type="number"
          min={1}
          max={Math.min(999, available)}
          step={1}
          required
          value={qty}
          onChange={(e) => setQty(e.target.value)}
          disabled={change.isPending}
        />
      </label>
      {change.isError && <ErrorNotice error={change.error} />}
      <button className="button primary" disabled={!valid || change.isPending}>
        <ShoppingBag size={18} />
        {change.isPending ? 'Saving…' : existing ? 'Update cart quantity' : 'Add to cart'}
      </button>
      {existing > 0 && (
        <Link className="button secondary" to="/cart">
          View cart ({existing} for this product)
        </Link>
      )}
    </form>
  );
}
function BuyPanel({ id, available }: { id: string; available: number }) {
  const customer = useCustomer();
  const cart = useCart(Boolean(customer.data));
  const change = useCartChange();
  if (customer.isPending) return <Loading label="Checking profile…" />;
  if (customer.isError)
    return <ErrorNotice error={customer.error} onRetry={() => void customer.refetch()} />;
  if (!customer.data)
    return (
      <Link to="/profile" className="button primary">
        Create profile to add to cart
      </Link>
    );
  if (cart.isPending || cart.isFetching) return <Loading label="Loading cart…" />;
  if (cart.isError) return <ErrorNotice error={cart.error} onRetry={() => void cart.refetch()} />;
  const existing = cart.data?.items.find((i) => i.productId === id)?.quantity ?? 0;
  return (
    <QuantityForm
      key={cart.data?.revision ?? 'new'}
      id={id}
      revision={cart.data?.revision ?? null}
      existing={existing}
      available={available}
      change={change}
    />
  );
}
export default function ProductPage() {
  const id = useParams().id ?? '';
  const valid = guid.safeParse(id).success;
  const product = useProduct(id, valid);
  const stock = useStock(id, valid && Boolean(product.data));
  const categories = useCategories();
  if (!valid)
    return (
      <Empty title="Invalid product ID">
        <Link to="/products">Back to catalogue</Link>
      </Empty>
    );
  if (product.isPending) return <Loading label="Loading product…" />;
  if (product.isError)
    return <ErrorNotice error={product.error} onRetry={() => void product.refetch()} />;
  const p = product.data;
  return (
    <>
      <Link to="/products" className="back-link">
        <ArrowLeft size={16} /> Back to catalogue
      </Link>
      <div className="detail-grid">
        <section className="panel product-info">
          <div className="detail-art">
            <Package size={100} strokeWidth={0.85} />
          </div>
          <span className="eyebrow">
            {categories.data?.find((c) => c.id === p.categoryId)?.name ?? 'Electronics'} / {p.brand}
          </span>
          <h1>{p.name}</h1>
          <p className="muted">SKU {p.sku}</p>
          <p>{p.description ?? 'No product description has been provided.'}</p>
          <h2>Technical specifications</h2>
          {p.specifications.length > 0 ? (
            <dl className="specs">
              {p.specifications.map((s) => (
                <div key={s.name}>
                  <dt>{s.name}</dt>
                  <dd>{s.value}</dd>
                </div>
              ))}
            </dl>
          ) : (
            <p className="muted">Specifications are not available for this product.</p>
          )}
        </section>
        <aside className="panel purchase-panel">
          <h2>Purchase details</h2>
          <strong className="large-price">{formatMoney(p.amount, p.currency)}</strong>
          {stock.isPending ? (
            <Loading label="Checking stock…" />
          ) : stock.isError ? (
            <ErrorNotice error={stock.error} onRetry={() => void stock.refetch()} />
          ) : (
            <>
              <p className={stock.data.availableQuantity > 0 ? 'stock good' : 'stock bad'}>
                {stock.data.availableQuantity > 0
                  ? `${stock.data.availableQuantity} available`
                  : 'Out of stock'}
              </p>
              {stock.data.availableQuantity > 0 && p.isActive && (
                <BuyPanel id={id} available={stock.data.availableQuantity} />
              )}
            </>
          )}
          <p className="muted small-text">
            Stock is indicative. The server validates current availability and pricing at checkout.
          </p>
        </aside>
      </div>
    </>
  );
}
