import { guid } from './contracts';

const fallback = '6c28f4f7-b9b3-4b97-bf1b-1621bb772211';
const raw = import.meta.env.VITE_DEV_CUSTOMER_ID || fallback;
const parsed = guid.safeParse(raw);
export const developmentIdentity = import.meta.env.DEV && parsed.success ? parsed.data : null;
export const identityScope = developmentIdentity || 'authenticated-session';
export const developmentIdentityInvalid = import.meta.env.DEV && !parsed.success;
