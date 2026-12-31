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
  private loaded?: Loaded;

  readonly isAdmin = this.admin.asReadonly();

  /** Whether the user is an administrator. When that cannot be loaded, the answer is no. */
  load(): Observable<boolean> {
    const token = this.authentication.session()?.accessToken;
    if (!token) {
      this.forget();
      return of(false);
    }
    if (this.loaded?.token === token) {
      return this.loaded.isAdmin;
    }

    this.admin.set(false);
    const isAdmin: Observable<boolean> = this.api.me().pipe(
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
