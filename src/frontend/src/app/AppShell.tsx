import { NavLink, Link, Outlet, useLocation } from 'react-router-dom';
import { ShoppingBag, UserCircle, ListOrdered, Compass, Sparkles } from 'lucide-react';
import { Suspense, useEffect } from 'react';
import { Loading } from '../shared/feedback';
import { developmentIdentity, developmentIdentityInvalid } from '../shared/config';
import { useCustomer } from '../features/profile/queries';
import { useCart } from '../features/cart/queries';

export function AppShell() {
  const location = useLocation();
  const customer = useCustomer();
  const cart = useCart(Boolean(customer.data));
  const count = cart.data?.items.reduce((sum, item) => sum + item.quantity, 0) ?? 0;
  useEffect(() => {
    window.scrollTo(0, 0);
  }, [location.pathname]);
  return (
    <div className="app-shell">
      <a href="#main-content" className="skip-link">
        Skip to content
      </a>
      <header className="site-header">
        <div className="header-inner">
          <Link className="brand" to="/products">
            <span className="brand-icon">TA</span>
            <span>
              TechAdvisor <strong>AI</strong>
            </span>
          </Link>
          <nav className="main-nav" aria-label="Main navigation">
            <NavLink to="/products">
              <Compass size={18} /> <span>Explore</span>
            </NavLink>
            <NavLink to="/assistant">
              <Sparkles size={18} /> <span>Assistant</span>
            </NavLink>
            <NavLink to="/cart">
              <ShoppingBag size={18} /> <span>Cart</span>{' '}
              {count > 0 && <span className="cart-count">{count}</span>}
            </NavLink>
            <NavLink to="/orders">
              <ListOrdered size={18} /> <span>Orders</span>
            </NavLink>
            <NavLink to="/profile">
              <UserCircle size={18} /> <span>Profile</span>
            </NavLink>
          </nav>
        </div>
      </header>
      {developmentIdentity && (
        <div className="dev-bar">Development identity enabled. Synthetic shopper only.</div>
      )}
      {developmentIdentityInvalid && (
        <div role="alert" className="dev-bar">
          Invalid VITE_DEV_CUSTOMER_ID. Set a non-empty GUID in .env.local.
        </div>
      )}
      <main id="main-content" className="main-content" tabIndex={-1}>
        <Suspense fallback={<Loading label="Loading page…" />}>
          <Outlet />
        </Suspense>
      </main>
      <footer className="site-footer">
        <span>TechAdvisor AI</span>
        <span>Simulated commerce · No real payments</span>
      </footer>
    </div>
  );
}
