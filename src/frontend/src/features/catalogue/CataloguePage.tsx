import { useState } from 'react';
import type { FormEvent } from 'react';
import { Link, useSearchParams } from 'react-router-dom';
import {
  ArrowRight,
  ChevronLeft,
  ChevronRight,
  Search,
  SlidersHorizontal,
  Package,
} from 'lucide-react';
import { useCategories, useProducts } from './queries';
import { readFilters, validateFilters, writeFilters } from './filters';
import type { SearchFilters } from './api';
import type { Category, ProductSummary } from '../../shared/contracts';
import { formatMoney } from '../../shared/format';
import { Loading, ErrorNotice, Empty } from '../../shared/feedback';

function FilterForm({
  filters,
  categories,
  onApply,
}: {
  filters: SearchFilters;
  categories: Category[];
  onApply: (f: SearchFilters) => void;
}) {
  const [error, setError] = useState<string | null>(null);
  function submit(e: FormEvent<HTMLFormElement>) {
    e.preventDefault();
    const data = new FormData(e.currentTarget);
    const str = (name: string) => String(data.get(name) || '').trim();
    const next = readFilters(
      new URLSearchParams({
        q: str('q'),
        category: str('category'),
        brand: str('brand'),
        min: str('min'),
        max: str('max'),
        currency: str('currency'),
        sort: str('sort'),
      }),
    );
    const issue = validateFilters(next);
    setError(issue);
    if (!issue) onApply(next);
  }
  return (
    <form className="filter-panel" onSubmit={submit}>
      <h2>
        <SlidersHorizontal size={18} /> Filters
      </h2>
      <label>
        Search products{' '}
        <div className="search-input">
          <Search size={17} />
          <input name="q" placeholder="Name, brand or SKU" defaultValue={filters.search} />
        </div>
      </label>
      <label>
        Category
        <select name="category" defaultValue={filters.category}>
          <option value="">All categories</option>
          {filters.category && !categories.some((c) => c.id === filters.category) && (
            <option value={filters.category}>Selected category</option>
          )}
          {categories.map((c) => (
            <option key={c.id} value={c.id}>
              {c.name}
            </option>
          ))}
        </select>
      </label>
      <label>
        Brand
        <input name="brand" placeholder="Any brand" defaultValue={filters.brand} />
      </label>
      <label>
        Currency
        <input
          name="currency"
          placeholder="INR, USD…"
          maxLength={3}
          defaultValue={filters.currency}
        />
      </label>
      <div className="two-columns">
        <label>
          Min price
          <input
            name="min"
            type="number"
            min="0"
            step="0.01"
            placeholder="0"
            defaultValue={filters.min}
          />
        </label>
        <label>
          Max price
          <input
            name="max"
            type="number"
            min="0"
            step="0.01"
            placeholder="Any"
            defaultValue={filters.max}
          />
        </label>
      </div>
      <label>
        Sort by
        <select name="sort" defaultValue={filters.sort}>
          <option value="name">Name A–Z</option>
          <option value="price-asc">Price: low to high</option>
          <option value="price-desc">Price: high to low</option>
          <option value="newest">Newest first</option>
        </select>
      </label>
      {error && (
        <p role="alert" className="field-error">
          {error}
        </p>
      )}
      <button className="button primary" type="submit">
        Apply filters
      </button>
      <button
        className="button text-button"
        type="button"
        onClick={() => onApply(readFilters(new URLSearchParams()))}
      >
        Clear filters
      </button>
    </form>
  );
}
function ProductCard({ product, category }: { product: ProductSummary; category?: string }) {
  return (
    <article className="product-card">
      <div className="product-top">
        <Package size={25} strokeWidth={1.4} aria-hidden />
        <span>{category || 'Electronics'}</span>
      </div>
      <div className="product-body">
        <span className="eyebrow">{product.brand}</span>
        <h2>{product.name}</h2>
        <span className="muted small-text">SKU {product.sku}</span>
        <div className="product-bottom">
          <strong className="price">{formatMoney(product.amount, product.currency)}</strong>
          <Link to={'/products/' + product.id} className="detail-link">
            Details <ArrowRight size={16} />
          </Link>
        </div>
      </div>
    </article>
  );
}
export default function CataloguePage() {
  const [params, setParams] = useSearchParams();
  const filters = readFilters(params);
  const issue = validateFilters(filters);
  const categories = useCategories();
  const products = useProducts(filters, !issue);
  const apply = (f: SearchFilters) => setParams(writeFilters(f));
  const data = products.data;
  return (
    <>
      <section className="hero">
        <div>
          <span className="eyebrow light">TechAdvisor AI</span>
          <h1>Discover. Compare. Decide.</h1>
          <p>Explore electronics, review specifications, and choose with confidence.</p>
        </div>
        <div className="hero-mark" aria-hidden>
          <Package size={85} strokeWidth={0.85} />
        </div>
      </section>
      <div className="catalogue-layout">
        <aside>
          <FilterForm
            key={params.toString()}
            filters={filters}
            categories={categories.data ?? []}
            onApply={apply}
          />
          {categories.isError && (
            <ErrorNotice error={categories.error} onRetry={() => void categories.refetch()} />
          )}
        </aside>
        <section aria-label="Product catalogue">
          <div className="section-heading">
            <div>
              <h2>Explore products</h2>
              <p className="muted">
                {data
                  ? `${data.totalCount} product${data.totalCount === 1 ? '' : 's'} found`
                  : 'Browse the active catalogue'}
              </p>
            </div>
            {products.isFetching && data && (
              <span role="status" className="muted">
                Refreshing…
              </span>
            )}
          </div>
          {issue ? (
            <ErrorNotice error={new Error(issue)} />
          ) : products.isPending ? (
            <Loading label="Loading catalogue…" />
          ) : products.isError ? (
            <ErrorNotice error={products.error} onRetry={() => void products.refetch()} />
          ) : (
            data && (
              <>
                {data.items.length === 0 ? (
                  <Empty title="No products found">
                    <p>Try changing your filters or seed the local development catalogue.</p>
                    <button
                      className="button secondary"
                      onClick={() => apply(readFilters(new URLSearchParams()))}
                    >
                      Clear filters
                    </button>
                  </Empty>
                ) : (
                  <div className="product-grid">
                    {data.items.map((p) => (
                      <ProductCard
                        key={p.id}
                        product={p}
                        category={categories.data?.find((c) => c.id === p.categoryId)?.name}
                      />
                    ))}
                  </div>
                )}
                <nav className="pagination" aria-label="Product pages">
                  <button
                    className="button secondary"
                    disabled={!data.hasPreviousPage}
                    onClick={() => apply({ ...filters, page: filters.page - 1 })}
                  >
                    <ChevronLeft size={16} /> Previous
                  </button>
                  <span>
                    Page {data.pageNumber} of {Math.max(data.totalPages, 1)}
                  </span>
                  <button
                    className="button secondary"
                    disabled={!data.hasNextPage}
                    onClick={() => apply({ ...filters, page: filters.page + 1 })}
                  >
                    Next <ChevronRight size={16} />
                  </button>
                </nav>
              </>
            )
          )}
        </section>
      </div>
    </>
  );
}
