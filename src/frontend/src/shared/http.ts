import type { z } from 'zod';
import { developmentIdentity } from './config';
import { problemSchema } from './contracts';

export class ApiError extends Error {
  constructor(
    message: string,
    public readonly status: number,
    public readonly kind: 'http' | 'network' | 'contract' = 'http',
    public readonly traceId?: string,
    public readonly fieldErrors?: Record<string, string[]>,
  ) {
    super(message);
    this.name = 'ApiError';
  }
}
type Options = {
  method?: 'GET' | 'POST' | 'PUT' | 'DELETE';
  body?: unknown;
  signal?: AbortSignal;
  idempotencyKey?: string;
  customer?: boolean;
  timeoutMs?: number;
};

export async function request<T>(
  path: string,
  schema: z.ZodType<T>,
  options: Options = {},
): Promise<T> {
  const headers = new Headers({ Accept: 'application/json' });
  if (options.body !== undefined) headers.set('Content-Type', 'application/json');
  if (options.customer && developmentIdentity)
    headers.set('X-TechAdvisor-Customer', developmentIdentity);
  if (options.idempotencyKey) headers.set('Idempotency-Key', options.idempotencyKey);
  const timeout = AbortSignal.timeout(options.timeoutMs ?? 20000);
  const signal = options.signal ? AbortSignal.any([options.signal, timeout]) : timeout;
  let response: Response;
  let raw: string;
  try {
    response = await fetch(path, {
      method: options.method ?? 'GET',
      headers,
      body: options.body === undefined ? undefined : JSON.stringify(options.body),
      signal,
      credentials: 'same-origin',
      cache: 'no-store',
    });
    raw = response.status === 204 ? '' : await response.text();
  } catch (error) {
    if (options.signal?.aborted) throw error;
    if(timeout.aborted) 
      throw new ApiError('The request timed out. Please try again', 0, 'network');
    throw new ApiError(
      'Unable to complete the request. Check the API connection and try again.',
      0,
      'network',
    );
  }
  let value: unknown = null;
  if (raw) {
    try {
      value = JSON.parse(raw);
    } catch {
      value = undefined;
    }
  }
  if (!response.ok) {
    const problem = problemSchema.safeParse(value);
    const data = problem.success ? problem.data : undefined;
    const generic =
      response.status === 401
        ? 'Customer identity is missing. Check the local identity configuration.'
        : response.status === 403
          ? 'You do not have permission for this operation.'
          : response.status === 404
            ? 'Resource not found.'
            : response.status === 409
              ? 'The resource changed. Refresh and try again.'
              : response.status === 400
                ? 'The request was invalid.'
                : `Request failed (HTTP ${response.status}).`;
    throw new ApiError(
      response.status >= 500
        ? 'The server could not complete the request.'
        : data?.detail || data?.title || generic,
      response.status,
      'http',
      data?.traceId,
      data?.errors,
    );
  }
  const decoded = schema.safeParse(value);
  if (!decoded.success)
    throw new ApiError(
      'The API response did not match its expected contract.',
      response.status,
      'contract',
    );
  return decoded.data;
}
export function isNotFound(error: unknown) {
  return error instanceof ApiError && error.status === 404;
}
export function retryRead(failureCount: number, error: unknown) {
  return (
    failureCount < 1 &&
    error instanceof ApiError &&
    (error.kind === 'network' || (error.kind === 'http' && error.status >= 500))
  );
}
