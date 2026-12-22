import { useState } from 'react';
import type { FormEvent } from 'react';
import { Link } from 'react-router-dom';
import { Trash2, ArrowRight } from 'lucide-react';
import { useCart, useCartChange } from './queries';
import { useProduct } from '../catalogue/queries';
import { RequireCustomer } from '../profile/RequireCustomer';
import { readPendingAttempt } from '../orders/checkoutAttempt';
import { Loading, ErrorNotice, Empty } from '../../shared/feedback';
import { formatMoney } from '../../shared/format';
import type { Cart } from '../../shared/contracts';
function CartRow({
  item,
  disabled,
  onSet,
  onRemove,
}: {
  item: Cart['items'][number];
  disabled: boolean;
  onSet: (quantity: number) => void;
  onRemove: () => void;
}) {
  const product = useProduct(item.productId);
  const [quantity, setQuantity] = useState(String(item.quantity));
  const n = Number(quantity);
  const valid = Number.isInteger(n) && n >= 1 && n <= 999;
  function submit(e: FormEvent) {
    e.preventDefault();
    if (valid && !disabled) onSet(n);
  }
  return (
    <article className="cart-row">
      <div className="cart-label">
        {product.isPending ? (
          <p className="muted">Loading product…</p>
        ) : product.isError ? (
          <>
            <strong>Product unavailable</strong>
            <span className="muted small-text">{item.productId}</span>
            <button className="button text-button small" onClick={() => void product.refetch()}>
              Retry details
            </button>
          </>
        ) : (
          <>
            <span className="eyebrow">{product.data.brand}</span>
            <Link to={'/products/' + item.productId}>
              <strong>{product.data.name}</strong>
            </Link>
            <span className="muted">
              {formatMoney(product.data.amount, product.data.currency)} each (current catalogue
              price)
            </span>
          </>
        )}
      </div>
      <form className="quantity-form" onSubmit={submit}>
        <label>
          Quantity
          <input
            aria-label={`Quantity for ${product.data?.name ?? item.productId}`}
            type="number"
            min={1}
            max={999}
            step={1}
            value={quantity}
            onChange={(e) => setQuantity(e.target.value)}
            disabled={disabled}
          />
        </label>
        <button
          className="button secondary small"
          disabled={disabled || !valid || n === item.quantity}
        >
          Update
        </button>
      </form>
      <button
        className="button icon-button"
        aria-label={`Remove ${product.data?.name ?? item.productId}`}
        title="Remove item"
        disabled={disabled}
        onClick={onRemove}
      >
        <Trash2 size={19} />
      </button>
    </article>
  );
}
function CartContent() {
  const cart = useCart();
  const change = useCartChange();
  const hasPending = Boolean(readPendingAttempt());
  if (cart.isPending) return <Loading label="Loading cart…" />;
  if (cart.isError) return <ErrorNotice error={cart.error} onRetry={() => void cart.refetch()} />;
  const data = cart.data;
  return (
    <>
      {hasPending && (
        <div className="notice warning">
          A checkout attempt is unresolved. <Link to="/checkout">Recover checkout</Link> before
          editing the cart.
        </div>
      )}
      {change.isError && <ErrorNotice error={change.error} />}
      {!data || data.items.length === 0 ? (
        <Empty title="Your cart is empty">
          <p>Find something you like in the catalogue.</p>
          <Link to="/products" className="button primary">
            Explore products
          </Link>
        </Empty>
      ) : (
        <div className="cart-layout">
          <section className="panel cart-list" aria-label="Cart items">
            {data.items.map((item) => (
              <CartRow
                key={item.productId + data.revision}
                item={item}
                disabled={hasPending || cart.isFetching || change.isPending}
                onSet={(quantity) =>
                  change.mutate({
                    kind: 'set',
                    productId: item.productId,
                    quantity,
                    revision: data.revision,
                  })
                }
                onRemove={() =>
                  change.mutate({
                    kind: 'remove',
                    productId: item.productId,
                    revision: data.revision,
                  })
                }
              />
            ))}
          </section>
          <aside className="panel purchase-panel">
            <h2>Order summary</h2>
            <div className="summary-line">
              <span>Items</span>
              <strong>{data.items.reduce((total, item) => total + item.quantity, 0)}</strong>
            </div>
            <p className="muted">
              The checkout quote provides the authoritative total. No payment will be taken.
            </p>
            <Link className="button primary" to="/checkout">
              Review checkout <ArrowRight size={18} />
            </Link>
          </aside>
        </div>
      )}
    </>
  );
}
export default function CartPage() {
  return (
    <>
      <header className="page-heading">
        <h1>Your cart</h1>
        <p className="muted">Review quantities before requesting a checkout quote.</p>
      </header>
      <RequireCustomer>
        <CartContent />
      </RequireCustomer>
    </>
  );
}
