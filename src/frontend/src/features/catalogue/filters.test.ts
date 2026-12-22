import { describe, it, expect } from 'vitest';
import { readFilters, validateFilters, writeFilters } from './filters';
describe('catalogue URL filters', () => {
  it('defaults invalid pages and sorts', () => {
    expect(readFilters(new URLSearchParams('page=-1&sort=unknown')).page).toBe(1);
    expect(readFilters(new URLSearchParams('sort=unknown')).sort).toBe('name');
  });
  it('requires currency for price sort and range', () => {
    expect(validateFilters(readFilters(new URLSearchParams('sort=price-asc')))).toContain(
      'Currency',
    );
    expect(
      validateFilters(readFilters(new URLSearchParams('min=100&max=50&currency=INR'))),
    ).toContain('Minimum');
    expect(
      validateFilters(readFilters(new URLSearchParams('min=50&max=100&currency=inr'))),
    ).toBeNull();
  });
  it('round trips applied state in URL', () => {
    const filters = readFilters(
      new URLSearchParams('q=laptop&brand=Orion&currency=INR&sort=price-desc&page=2'),
    );
    expect(readFilters(writeFilters(filters))).toEqual(filters);
  });
});
