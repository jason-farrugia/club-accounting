import { computed, inject, Service, signal } from '@angular/core';
import { catchError, map, Observable, of, shareReplay, tap } from 'rxjs';
import { Authentication } from './authentication';
import { AuthenticationApi } from './authentication-api';

export const ADMIN_ROLE = 'ADMIN';
export const DEPARTMENT_ACCOUNTANT_ROLE = 'DEPTACC';

/** What the user's roles allow. */
export interface UserAccess {
  isAdmin: boolean;
  isDepartmentAccountant: boolean;
}

const NO_ACCESS: UserAccess = { isAdmin: false, isDepartmentAccountant: false };

interface Loaded {
  token: string;
  access: Observable<UserAccess>;
}

/**
 * What the signed-in user may see, asked once per access token. It only decides what is shown:
 * the API checks every request itself.
 */
@Service()
export class CurrentUser {
  private readonly api = inject(AuthenticationApi);
  private readonly authentication = inject(Authentication);
  private readonly access = signal(NO_ACCESS);
  private readonly userId = signal<number | null>(null);
  private loaded?: Loaded;
  /** The token `userId` belongs to. */
  private idToken?: string;

  readonly isAdmin = computed(() => this.access().isAdmin);
  readonly isDepartmentAccountant = computed(() => this.access().isDepartmentAccountant);
  /** Kept until the token changes: losing a role does not change who is signed in. */
  readonly id = this.userId.asReadonly();

  /** The user's access. When that cannot be loaded, the user has none. */
  load(): Observable<UserAccess> {
    const token = this.authentication.session()?.accessToken;
    if (!token || token !== this.idToken) {
      this.userId.set(null);
      this.idToken = token;
    }
    if (!token) {
      this.forget();
      return of(NO_ACCESS);
    }
    if (this.loaded?.token === token) {
      return this.loaded.access;
    }

    this.access.set(NO_ACCESS);
    const access: Observable<UserAccess> = this.api.me().pipe(
      tap((user) => {
        if (this.idToken === token) {
          this.userId.set(user.id);
        }
      }),
      map((user) => toAccess(user.roles)),
      tap((found) => {
        if (this.loaded?.access === access) {
          this.access.set(found);
        }
      }),
      catchError(() => {
        // Not kept, so that the next page asks again.
        if (this.loaded?.access === access) {
          this.loaded = undefined;
        }
        return of(NO_ACCESS);
      }),
      shareReplay(1),
    );
    this.loaded = { token, access };
    return access;
  }

  forget(): void {
    this.loaded = undefined;
    this.access.set(NO_ACCESS);
  }
}

function toAccess(roles: string[]): UserAccess {
  const held = roles.map((role) => role.toUpperCase());
  return {
    isAdmin: held.includes(ADMIN_ROLE),
    isDepartmentAccountant: held.includes(DEPARTMENT_ACCOUNTANT_ROLE),
  };
}
