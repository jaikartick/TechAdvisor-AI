import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { ArrowLeft, ShieldCheck } from 'lucide-react';
import { RequireCustomer } from '../profile/RequireCustomer';
import { useCheckout, useQuote } from './queries';
import { createAttempt, readPendingAttempt, clearAttempt } from './checkoutAttempt';
import type { CheckoutAttempt } from './checkoutAttempt';
import type { CheckoutQuote } from '../../shared/contracts';
import { ErrorNotice, Loading } from '../../shared/feedback';
import { ApiError } from '../../shared/http';
import { QuoteSummary } from './QuoteSummary';

function ConfirmQuote({
  quote,
  disabled,
  onConfirm,
}: {
  quote: CheckoutQuote;
  disabled: boolean;
  onConfirm: () => void;
}) {
  const [confirmed, setConfirmed] = useState(false);
  return (
    <div className="cart-layout">
      <QuoteSummary items={quote.items} total={quote.total} currency={quote.currency} />
      <aside className="panel purchase-panel">
        <ShieldCheck size={28} />
        <h2>Confirm simulated order</h2>
        <p>No payment is collected. Your order uses the server-validated price and stock.</p>
        <label className="check-label">
          <input
            type="checkbox"
            checked={confirmed}
            onChange={(e) => setConfirmed(e.target.checked)}
          />{' '}
          I confirm these items and the displayed total.
        </label>
        <button className="button primary" disabled={!confirmed || disabled} onClick={onConfirm}>
          Place simulated order
        </button>
        <Link to="/cart" className="button secondary">
          Edit cart
        </Link>
      </aside>
    </div>
  );
}
function CheckoutContent() {
  const [attempt, setAttempt] = useState<CheckoutAttempt | null>(() => readPendingAttempt());
  const [localError, setLocalError] = useState<unknown>(null);
  const quote = useQuote(!attempt);
  const mutation = useCheckout();
  const navigate = useNavigate();
  const submit = (a: CheckoutAttempt) =>
    mutation.mutate(a, {
      onSuccess: (order) => navigate('/orders/' + order.id, { replace: true }),
    });
  const confirm = (q: CheckoutQuote) => {
    if (mutation.isPending || quote.isFetching || attempt) return;
    try {
      const a = createAttempt(q);
      setLocalError(null);
      setAttempt(a);
      submit(a);
    } catch (e) {
      setLocalError(e);
    }
  };
  const rejected =
    mutation.error instanceof ApiError &&
    mutation.error.kind === 'http' &&
    [400, 409].includes(mutation.error.status);
  const abandon = () => {
    if (!attempt || !rejected || mutation.isPending) return;
    if (
      !window.confirm(
        'Check order history first. Discard this rejected request and obtain a fresh quote?',
      )
    )
      return;
    try {
      clearAttempt(attempt.key);
      mutation.reset();
      setAttempt(null);
      setLocalError(null);
    } catch (e) {
      setLocalError(e);
    }
  };
  return (
    <>
      {localError != null && <ErrorNotice error={localError} />}
      {attempt ? (
        <div className="cart-layout">
          <QuoteSummary
            items={attempt.quote.items}
            total={attempt.quote.total}
            currency={attempt.quote.currency}
          />
          <aside className="panel purchase-panel">
            <h2>{mutation.isPending ? 'Submitting order…' : 'Checkout recovery'}</h2>
            {mutation.isPending ? (
              <Loading label="Waiting for order confirmation…" />
            ) : (
              <>
                <p>
                  Retrying sends the exact same quote and idempotency key. It does not create a new
                  purchase request.
                </p>
                {mutation.isError && <ErrorNotice error={mutation.error} />}
                <button
                  className="button primary"
                  onClick={() => submit(attempt)}
                  disabled={mutation.isPending}
                >
                  Retry same checkout
                </button>
                <Link to="/orders" className="button secondary">
                  Check order history
                </Link>
                {rejected && (
                  <button className="button text-button" onClick={abandon}>
                    Discard rejected attempt and refresh quote
                  </button>
                )}
              </>
            )}
          </aside>
        </div>
      ) : quote.isPending ? (
        <Loading label="Requesting authoritative quote…" />
      ) : quote.isError ? (
        <>
          <ErrorNotice error={quote.error} onRetry={() => void quote.refetch()} />
          <Link className="button secondary" to="/cart">
            Return to cart
          </Link>
        </>
      ) : (
        <ConfirmQuote
          key={quote.data.revision + quote.data.fingerprint}
          quote={quote.data}
          disabled={quote.isFetching}
          onConfirm={() => confirm(quote.data)}
        />
      )}
    </>
  );
}
export default function CheckoutPage() {
  return (
    <>
      <Link to="/cart" className="back-link">
        <ArrowLeft size={16} /> Back to cart
      </Link>
      <header className="page-heading">
        <h1>Review checkout</h1>
        <p className="muted">Approve the exact quote before placing an order.</p>
      </header>
      <RequireCustomer>
        <CheckoutContent />
      </RequireCustomer>
    </>
  );
}
