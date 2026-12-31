import { inject, Service, signal } from '@angular/core';
import { catchError, map, Observable, of, shareReplay, tap } from 'rxjs';
import { Authentication } from './authentication';
import { AuthenticationApi } from './authentication-api';

export const ADMIN_ROLE = 'ADMIN';

interface Loaded {
  token: string;
  isAdmin: Observable<boolean>;
}

/**
 * What the signed-in user may see, asked once per access token. It only decides what is shown:
 * the API checks every request itself.
 */
@Service()
export class CurrentUser {
  private readonly api = inject(AuthenticationApi);
  private readonly authentication = inject(Authentication);
  private readonly admin = signal(false);
  private readonly userId = signal<number | null>(null);
  private loaded?: Loaded;
  /** The token `userId` belongs to. */
  private idToken?: string;

  readonly isAdmin = this.admin.asReadonly();
  /** Kept until the token changes: losing a role does not change who is signed in. */
  readonly id = this.userId.asReadonly();

  /** Whether the user is an administrator. When that cannot be loaded, the answer is no. */
  load(): Observable<boolean> {
    const token = this.authentication.session()?.accessToken;
    if (!token || token !== this.idToken) {
      this.userId.set(null);
      this.idToken = token;
    }
    if (!token) {
      this.forget();
      return of(false);
    }
    if (this.loaded?.token === token) {
      return this.loaded.isAdmin;
    }

    this.admin.set(false);
    const isAdmin: Observable<boolean> = this.api.me().pipe(
      tap((user) => {
        if (this.idToken === token) {
          this.userId.set(user.id);
        }
      }),
      map((user) => user.roles.includes(ADMIN_ROLE)),
      tap((admin) => {
        if (this.loaded?.isAdmin === isAdmin) {
          this.admin.set(admin);
        }
      }),
      catchError(() => {
        // Not kept, so that the next page asks again.
        if (this.loaded?.isAdmin === isAdmin) {
          this.loaded = undefined;
        }
        return of(false);
      }),
      shareReplay(1),
    );
    this.loaded = { token, isAdmin };
    return isAdmin;
  }

  forget(): void {
    this.loaded = undefined;
    this.admin.set(false);
  }
}
