import { Link, useRouteError, isRouteErrorResponse } from 'react-router-dom';
import { Empty } from '../shared/feedback';

export function RouteError() {
  const error = useRouteError();
  const status = isRouteErrorResponse(error) ? error.status : null;
  return (
    <main className="main-content">
      <Empty title={status === 404 ? 'Page not found' : 'Something went wrong'}>
        <p>
          Return to the catalogue or refresh to recover. If checkout was pending, recover it with
          the same key.
        </p>
        <a className="button primary" href="/products">
          Return to catalogue
        </a>
      </Empty>
    </main>
  );
}
export function NotFound() {
  return (
    <Empty title="Page not found">
      <Link to="/products" className="button primary">
        Return to catalogue
      </Link>
    </Empty>
  );
}
