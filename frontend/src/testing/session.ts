import { Session, SESSION_STORAGE_KEY } from '../app/core/auth/authentication';

/** Puts a session in sessionStorage, as a sign-in before a reload would have. */
export function storeSession(overrides: Partial<Session> = {}): Session {
  const session: Session = {
    accessToken: 'test-access-token',
    refreshToken: 'test-refresh-token',
    expiresAt: Date.now() + 60_000,
    username: 'admin',
    ...overrides,
  };
  sessionStorage.setItem(SESSION_STORAGE_KEY, JSON.stringify(session));
  return session;
}
