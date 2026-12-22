import { useState } from 'react';
import type { FormEvent } from 'react';
import { useCustomer, useSaveCustomer } from './queries';
import { ErrorNotice, Loading } from '../../shared/feedback';
import { formatDate } from '../../shared/format';
import type { Customer } from '../../shared/contracts';
function ProfileForm({ customer }: { customer: Customer | null }) {
  const [name, setName] = useState(customer?.displayName ?? '');
  const mutation = useSaveCustomer();
  const submit = (e: FormEvent) => {
    e.preventDefault();
    if (name.trim()) mutation.mutate(name.trim());
  };
  return (
    <section className="panel narrow">
      <h2>{customer ? 'Edit profile' : 'Create your shopper profile'}</h2>
      {!customer && <p className="muted">Create a profile before adding products to your cart.</p>}
      <form className="stack" onSubmit={submit}>
        <label>
          Display name
          <input
            required
            maxLength={100}
            value={name}
            onChange={(e) => setName(e.target.value)}
            autoComplete="nickname"
          />
        </label>
        {mutation.isError && <ErrorNotice error={mutation.error} />}
        {mutation.isSuccess && (
          <p role="status" className="notice success">
            Profile saved.
          </p>
        )}
        <button className="button primary" disabled={mutation.isPending || !name.trim()}>
          {mutation.isPending ? 'Saving…' : 'Save profile'}
        </button>
      </form>
      {customer && <p className="muted small-text">Created {formatDate(customer.createdAt)}</p>}
    </section>
  );
}
export default function ProfilePage() {
  const customer = useCustomer();
  return (
    <>
      <header className="page-heading">
        <h1>Your profile</h1>
        <p className="muted">Manage the display name associated with your shopper identity.</p>
      </header>
      {customer.isPending ? (
        <Loading />
      ) : customer.isError ? (
        <ErrorNotice error={customer.error} onRetry={() => void customer.refetch()} />
      ) : (
        <ProfileForm customer={customer.data} />
      )}
    </>
  );
}
