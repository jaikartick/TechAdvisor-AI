import { lazy } from 'react';
import { createBrowserRouter, Navigate } from 'react-router-dom';
import { AppShell } from './AppShell';
import { RouteError, NotFound } from './RouteFallbacks';
const Catalogue = lazy(() => import('../features/catalogue/CataloguePage'));
const Product = lazy(() => import('../features/catalogue/ProductPage'));
const Profile = lazy(() => import('../features/profile/ProfilePage'));
const Cart = lazy(() => import('../features/cart/CartPage'));
const Checkout = lazy(() => import('../features/orders/CheckoutPage'));
const Orders = lazy(() => import('../features/orders/OrdersPage'));
const Order = lazy(() => import('../features/orders/OrderDetailPage'));
const Assistant = lazy(() => import('../features/ai/AssistantPage'));
export const router = createBrowserRouter([
  {
    element: <AppShell />,
    errorElement: <RouteError />,
    children: [
      { index: true, element: <Navigate to="/products" replace /> },
      { path: 'products', element: <Catalogue /> },
      { path: 'products/:id', element: <Product /> },
      { path: 'profile', element: <Profile /> },
      { path: 'cart', element: <Cart /> },
      { path: 'checkout', element: <Checkout /> },
      { path: 'orders', element: <Orders /> },
      { path: 'orders/:id', element: <Order /> },
      { path: 'assistant', element: <Assistant /> },
      { path: '*', element: <NotFound /> },
    ],
  },
]);
