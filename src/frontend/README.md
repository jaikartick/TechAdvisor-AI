# TechAdvisor AI – React frontend

Milestone 1 shopper storefront, matched to the supplied `v1.json` and backend repository snapshot at commit `2e6c95939c9180ff10231cdca56febb36ac95e4a`. It uses the real ASP.NET Core API; there is no silent mock fallback.

## Local setup (Windows PowerShell)

1. Copy the contents of this `frontend` folder into your repository's existing `src/frontend` (including dotfiles). Do not overwrite any local work without a diff. Keep the monorepo and the existing backend intact.
2. In the repository root, ensure PostgreSQL is running and the backend has its existing `ConnectionStrings:TechAdvisorDb` development configuration and migrations. Never commit a connection string.
3. Start the backend in a separate terminal using the HTTP-only development launch profile:

```powershell
$env:Authentication__EnableDevelopmentIdentityHeaders = 'true'
dotnet run --project src/backend/TechAdvisorAI.Api/TechAdvisorAI.Api.csproj --launch-profile http
```

The uploaded launch settings use `http://localhost:5033` for this profile. Do not deploy with the development header switch enabled. If using a different local port, set `API_PROXY_TARGET` in the next step. Use a trusted HTTPS certificate for an HTTPS target; do not disable certificate verification.

4. From the repository root, open another terminal:

```powershell
cd src/frontend
node --version
Copy-Item .env.example .env.local
npm ci
npm run dev
```

Use Node 24 LTS (the tested version is 24.24.0). Open http://localhost:5173. The Vite proxy forwards relative `/api` calls to the backend; the browser does not need CORS changes.

5. If your local catalogue is empty, optionally run the synthetic seed against a **disposable development database** in another frontend terminal:

```powershell
npm run seed -- --confirm-local
```

The script creates six fictional products, categories, specs, activation and stock. Existing SKU records are skipped. It never resets or deletes data. If a run fails partway through, inspect the partially created SKU before proceeding. The stock-receive call needs the development admin switch; the browser never sends the admin header.

6. Visit Profile to create the shopper record, then Explore → Details → Add to cart → Cart → Review checkout → confirm → order details. There is no real payment. To simulate another customer, change the GUID in `.env.local` and restart Vite (do not reuse other people's IDs).

## Commands

```powershell
npm run lint
npm run format:check
npm test
npm run build
npx playwright install chromium
npm run test:e2e
npm run preview
```

Playwright intercepts HTTP with contract-shaped fixtures; it does not connect to the database. Stop your running Vite development server before the Playwright command (the test starts its own on port 5173). The unit and browser flows test the development identity. For test execution, use the default synthetic customer configuration. Preview serves built static files at port 4173; development customer headers are excluded from the build, so private endpoints will require actual authentication. Public catalogue calls can still proxy locally. Preview is not a production host.

## Backend contracts that matter

| User action     | HTTP contract                                                                                                                       |
| --------------- | ----------------------------------------------------------------------------------------------------------------------------------- |
| Categories      | GET /api/categories?pageNumber=1&pageSize=100                                                                                       |
| Search          | GET /api/products?SearchTerm=...&PageNumber=1&PageSize=12&SortBy=0                                                                  |
| Details / stock | GET /api/products/{id}; GET /api/inventory/{productId}                                                                              |
| Profile         | GET /api/customers/me (404 = not created); PUT with {displayName}                                                                   |
| Cart            | GET /api/cart (204 = no cart); PUT /api/cart/items/{productId} with {quantity,expectedRevision}; DELETE with ?expectedRevision=GUID |
| Quote           | GET /api/orders/quote (server total, cartId, revision, fingerprint, lines)                                                          |
| Checkout        | POST /api/orders/checkout with Idempotency-Key and {cartId,revision,fingerprint,confirmed:true}                                     |
| Orders          | GET /api/orders?page=1&pageSize=20; GET /api/orders/{orderId}; POST /api/orders/{orderId}/cancel                                    |

The uploaded product search does not have an availability filter or an image field. Price filters or price sorting require a currency; stock is requested on the detail page; ordering uses the quote, not a client-computed total. The cart API returns item IDs and quantities only, so product metadata is queried separately. Orders list is a bare array: a full page enables Next; there is no total count.

## Checkout recovery

Before posting, the frontend persists the exact quote and a random idempotency key in tab-scoped session storage. If the response is lost, retry the same checkout from /checkout, even after refreshing; check order history before clearing a rejected attempt. Editing the cart is blocked in the same tab while recovery is pending. Do not manually delete session storage to work around a network failure. The server is the security/transaction authority.

## Deployment boundary

For a real deployment, serve `dist/` under HTTPS with an SPA fallback to `index.html`, forward `/api/*` to ASP.NET Core before that fallback, and implement authenticated identity and authorization. Never enable development headers or send `X-TechAdvisor-Admin` from the browser. The current backend's catalogue write endpoints also lack an observed role check; protect those at the server before production. Production identity, admin management UI, real payments, availability search, AI streaming, RAG, MCP and AG-UI remain later milestones. No backend source has been changed.
