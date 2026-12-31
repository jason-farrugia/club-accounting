import { inject, Service } from '@angular/core';
import { Router } from '@angular/router';
import { map, Observable, tap } from 'rxjs';
import { AuthenticationApi, LoginResponse } from './authentication-api';

export const SESSION_STORAGE_KEY = 'club-accounting.session';
const EXPIRY_CHECK_MILLISECONDS = 1000;

export interface Session {
  accessToken: string;
  refreshToken: string;
  /** Access token expiry, in milliseconds since the epoch. */
  expiresAt: number;
  username: string;
}

/** Owns the signed-in session, which is kept in sessionStorage only. */
@Service()
export class Authentication {
  private readonly api = inject(AuthenticationApi);
  private readonly router = inject(Router);
  private expiryCheck?: ReturnType<typeof setInterval>;

  constructor() {
    // A reload restores the session from storage, so its expiry must be watched again.
    if (this.session()) {
      this.watchExpiry();
    } else {
      this.clear();
    }
  }

  signIn(username: string, password: string): Observable<void> {
    return this.api.logIn({ username, password }).pipe(
      tap((response) => this.start(username, response)),
      map(() => undefined),
    );
  }

  /** The stored session, or null when there is none, it cannot be read or it has expired. */
  session(): Session | null {
    const session = readStoredSession();
    return session && Date.now() < session.expiresAt ? session : null;
  }

  clear(): void {
    clearInterval(this.expiryCheck);
    sessionStorage.removeItem(SESSION_STORAGE_KEY);
  }

  signOut(): void {
    this.clear();
    void this.router.navigateByUrl('/login');
  }

  private start(username: string, response: LoginResponse): void {
    const session: Session = {
      accessToken: response.accessToken,
      refreshToken: response.refreshToken,
      expiresAt: Date.now() + response.expiresIn * 1000,
      username,
    };
    sessionStorage.setItem(SESSION_STORAGE_KEY, JSON.stringify(session));
    this.watchExpiry();
  }

  // Compares with the wall clock every second: one long timer would run late after the computer slept.
  private watchExpiry(): void {
    clearInterval(this.expiryCheck);
    this.expiryCheck = setInterval(() => {
      if (!this.session()) {
        this.signOut();
      }
    }, EXPIRY_CHECK_MILLISECONDS);
  }
}

function readStoredSession(): Session | null {
  try {
    const value = JSON.parse(
      sessionStorage.getItem(SESSION_STORAGE_KEY) ?? 'null',
    ) as Session | null;
    return typeof value?.accessToken === 'string' &&
      typeof value.expiresAt === 'number' &&
      typeof value.username === 'string'
      ? value
      : null;
  } catch {
    return null;
  }
}
