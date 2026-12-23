import { guid } from './contracts';

const fallback = '6c28f4f7-b9b3-4b97-bf1b-1621bb772211';

const raw = import.meta.env.VITE_DEV_CUSTOMER_ID || fallback;

const parsed = guid.safeParse(raw);

const developmentIdentityEnabled =
  import.meta.env.DEV ||
  import.meta.env.VITE_ENABLE_DEV_IDENTITY === 'true';

export const developmentIdentity =
  developmentIdentityEnabled && parsed.success
    ? parsed.data
    : null;

export const identityScope =
  developmentIdentity || 'authenticated-session';

export const developmentIdentityInvalid =
  developmentIdentityEnabled && !parsed.success;