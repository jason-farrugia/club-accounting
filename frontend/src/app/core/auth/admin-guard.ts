import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { map } from 'rxjs';
import { CurrentUser } from './current-user';

/** Allows a page only to an administrator. */
export const adminGuard: CanActivateFn = () => {
  const router = inject(Router);
  return inject(CurrentUser)
    .load()
    .pipe(map(({ isAdmin }) => isAdmin || router.createUrlTree(['/dashboard'])));
};
