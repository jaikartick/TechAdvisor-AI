import type { ReactNode } from 'react';
import { AlertCircle, LoaderCircle } from 'lucide-react';
import { ApiError } from './http';

export function Loading({ label = 'Loading…' }: { label?: string }) {
  return (
    <div className="feedback" role="status">
      <LoaderCircle className="spin" size={20} />
      {label}
    </div>
  );
}
export function ErrorNotice({ error, onRetry }: { error: unknown; onRetry?: () => void }) {
  const message = error instanceof Error ? error.message : 'An unexpected error occurred.';
  const api = error instanceof ApiError ? error : null;
  return (
    <div className="notice error" role="alert">
      <AlertCircle size={20} aria-hidden />
      <div>
        <strong>{message}</strong>
        {api?.fieldErrors && (
          <ul>
            {Object.entries(api.fieldErrors).flatMap(([field, errors]) =>
              errors.map((e, i) => (
                <li key={field + i}>
                  {field}: {e}
                </li>
              )),
            )}
          </ul>
        )}
        {api?.traceId && <small>Trace ID: {api.traceId}</small>}
        {onRetry && (
          <button className="button secondary small" onClick={onRetry}>
            Try again
          </button>
        )}
      </div>
    </div>
  );
}
export function Empty({ title, children }: { title: string; children?: ReactNode }) {
  return (
    <section className="empty">
      <h2>{title}</h2>
      {children}
    </section>
  );
}
