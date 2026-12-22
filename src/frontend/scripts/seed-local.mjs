// Optional synthetic seed, invoked only by a developer against a local API.
// No admin header is ever shipped in browser code.
const confirm = process.argv.includes('--confirm-local');
const target =
  process.argv.find((arg) => arg.startsWith('--url='))?.slice(6) ?? 'http://localhost:5033';
const base = new URL(target);
if (
  !confirm ||
  base.protocol !== 'http:' ||
  !['localhost', '127.0.0.1', '[::1]'].includes(base.hostname) ||
  base.pathname !== '/' ||
  base.username ||
  base.password ||
  base.search ||
  base.hash
) {
  console.error(
    'Use npm run seed -- --confirm-local [--url=http://localhost:5033] against a disposable local development database.',
  );
  process.exit(1);
}
async function api(path, method = 'GET', body, admin = false) {
  const response = await fetch(new URL(path, base), {
    method,
    headers: {
      Accept: 'application/json',
      ...(body === undefined ? {} : { 'Content-Type': 'application/json' }),
      ...(admin ? { 'X-TechAdvisor-Admin': 'true' } : {}),
    },
    body: body === undefined ? undefined : JSON.stringify(body),
    redirect: 'error',
    signal: AbortSignal.timeout(20000),
  });
  if (!response.ok)
    throw new Error(
      method +
        ' ' +
        path +
        ' returned ' +
        response.status +
        ' ' +
        (await response.text()).slice(0, 400),
    );
  if (response.status === 204) return null;
  return response.json();
}
const catalogue = [
  {
    category: 'Demo Laptops',
    slug: 'ta-demo-laptops',
    name: 'Orion Study 14',
    sku: 'TA-DEMO-LAPTOP-01',
    brand: 'Orion',
    amount: 42999,
    specs: { Memory: '16 GB', Display: '14 inch', Storage: '512 GB SSD' },
  },
  {
    category: 'Demo Laptops',
    slug: 'ta-demo-laptops',
    name: 'Orion Studio 16',
    sku: 'TA-DEMO-LAPTOP-02',
    brand: 'Orion',
    amount: 74999,
    specs: { Memory: '32 GB', Display: '16 inch', Storage: '1 TB SSD' },
  },
  {
    category: 'Demo Phones',
    slug: 'ta-demo-phones',
    name: 'Nova Mobile X',
    sku: 'TA-DEMO-PHONE-01',
    brand: 'Nova',
    amount: 24999,
    specs: { Display: '6.4 inch', Battery: '5000 mAh', Storage: '128 GB' },
  },
  {
    category: 'Demo Phones',
    slug: 'ta-demo-phones',
    name: 'Nova Mobile Pro',
    sku: 'TA-DEMO-PHONE-02',
    brand: 'Nova',
    amount: 39999,
    specs: { Display: '6.7 inch', Battery: '5200 mAh', Storage: '256 GB' },
  },
  {
    category: 'Demo Audio',
    slug: 'ta-demo-audio',
    name: 'Echo Wave Buds',
    sku: 'TA-DEMO-AUDIO-01',
    brand: 'Echo',
    amount: 2499,
    specs: { Connectivity: 'Bluetooth', Type: 'In-ear' },
  },
  {
    category: 'Demo Audio',
    slug: 'ta-demo-audio',
    name: 'Echo Studio Headphones',
    sku: 'TA-DEMO-AUDIO-02',
    brand: 'Echo',
    amount: 5999,
    specs: { Connectivity: 'Bluetooth', Type: 'Over-ear' },
  },
];
async function allCategories() {
  const items = [];
  let page = 1;
  for (;;) {
    const data = await api('/api/categories?pageNumber=' + page + '&pageSize=100');
    items.push(...data.items);
    if (!data.hasNextPage) return items;
    page++;
  }
}
try {
  const categories = await allCategories();
  for (const p of catalogue) {
    let cat = categories.find((c) => c.slug === p.slug);
    if (!cat) {
      const id = await api(
        '/api/categories',
        'POST',
        { name: p.category, slug: p.slug, description: 'Synthetic TechAdvisor learning data' },
        true,
      );
      cat = { id, slug: p.slug };
      categories.push(cat);
    }
    const existing = await api(
      '/api/products?' +
        new URLSearchParams({
          SearchTerm: p.sku,
          IncludeInactive: 'true',
          PageSize: '100',
          PageNumber: '1',
        }),
    );
    if (existing.items.some((item) => item.sku === p.sku)) {
      console.log('Skipped existing ' + p.sku);
      continue;
    }
    const id = await api(
      '/api/products',
      'POST',
      {
        name: p.name,
        slug: p.sku.toLowerCase(),
        brand: p.brand,
        sku: p.sku,
        categoryId: cat.id,
        amount: p.amount,
        currency: 'INR',
        description: 'Fictional development-only example; not a real product.',
      },
      true,
    );
    for (const [name, value] of Object.entries(p.specs))
      await api('/api/products/' + id + '/specifications', 'POST', { name, value }, true);
    await api('/api/products/' + id + '/activate', 'PATCH', undefined, true);
    await api('/api/inventory/' + id + '/receive', 'POST', { quantity: 12 }, true);
    console.log('Created ' + p.name + ' (' + id + ')');
  }
} catch (error) {
  console.error(
    'Seed stopped. Earlier successful requests may have committed; inspect any partially created SKU before rerunning.',
    error.message,
  );
  process.exitCode = 1;
}
