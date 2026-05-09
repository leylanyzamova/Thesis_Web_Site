import { describe, it, expect, beforeEach } from 'vitest';
import { useAuthStore } from '../context/authStore';

describe('authStore', () => {
  beforeEach(() => {
    localStorage.clear();
    useAuthStore.setState({ user: null, token: null, isLoading: false });
  });

  it('initializes with null user and token', () => {
    const state = useAuthStore.getState();
    expect(state.user).toBeNull();
    expect(state.token).toBeNull();
  });

  it('logout clears user and token', () => {
    useAuthStore.setState({
      user: { id: 1, username: 'test', email: 'test@test.com' } as any,
      token: 'some-token'
    });
    localStorage.setItem('token', 'some-token');

    useAuthStore.getState().logout();

    const state = useAuthStore.getState();
    expect(state.user).toBeNull();
    expect(state.token).toBeNull();
    expect(localStorage.getItem('token')).toBeNull();
  });

  it('updateUser sets user', () => {
    const mockUser = { id: 1, username: 'john', email: 'john@test.com' } as any;
    useAuthStore.getState().updateUser(mockUser);

    expect(useAuthStore.getState().user).toEqual(mockUser);
  });
});
