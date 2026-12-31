import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { Authentication } from './authentication';

/** Allows a page only with an unexpired session. */
export const sessionGuard: CanActivateFn = () => {
  const authentication = inject(Authentication);
  if (authentication.session()) {
    return true;
  }
  authentication.clear();
  return inject(Router).createUrlTree(['/login']);
};
