import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import ProfilePage from './ProfilePage';
import { customer } from '../../test/fixtures';
describe('profile page', () => {
  it('treats a missing profile as create flow and saves the trimmed name', async () => {
    const mockedFetch = vi
      .fn()
      .mockResolvedValueOnce(
        new Response(JSON.stringify({ detail: 'Customer profile not found.' }), { status: 404 }),
      )
      .mockResolvedValueOnce(new Response(JSON.stringify(customer), { status: 200 }));
    vi.stubGlobal('fetch', mockedFetch);
    const client = new QueryClient({ defaultOptions: { queries: { retry: false } } });
    const user = userEvent.setup();
    render(
      <QueryClientProvider client={client}>
        <ProfilePage />
      </QueryClientProvider>,
    );
    await screen.findByRole('heading', { name: 'Create your shopper profile' });
    await user.type(screen.getByRole('textbox', { name: 'Display name' }), ' Demo shopper ');
    await user.click(screen.getByRole('button', { name: 'Save profile' }));
    expect(await screen.findByText('Profile saved.')).toBeInTheDocument();
    expect(JSON.parse(mockedFetch.mock.calls[1][1].body)).toEqual({ displayName: 'Demo shopper' });
    client.clear();
  });
});
