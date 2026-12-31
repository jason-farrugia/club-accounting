import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { Authentication } from './authentication';

/** Sends a signed-in user past the login screen. */
export const guestGuard: CanActivateFn = () =>
  inject(Authentication).session() ? inject(Router).createUrlTree(['/dashboard']) : true;
