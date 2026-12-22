import type { QuoteLine } from '../../shared/contracts';
import { formatMoney } from '../../shared/format';

export function QuoteSummary({
  items,
  total,
  currency,
}: {
  items: QuoteLine[];
  total: number;
  currency: string;
}) {
  return (
    <section className="panel quote-summary">
      <h2>Order items</h2>
      {items.map((item) => (
        <div className="quote-line" key={item.productId}>
          <div>
            <strong>{item.name}</strong>
            <p className="muted small-text">
              {item.sku} · Quantity {item.quantity}
            </p>
          </div>
          <span>{formatMoney(item.unitPrice, item.currency)} each</span>
        </div>
      ))}
      <div className="summary-line total">
        <strong>Server total</strong>
        <strong>{formatMoney(total, currency)}</strong>
      </div>
    </section>
  );
}
