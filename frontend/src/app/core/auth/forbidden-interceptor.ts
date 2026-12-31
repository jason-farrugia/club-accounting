import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { LOGIN_URL, ME_URL } from './authentication-api';
import { CurrentUser } from './current-user';

/** A 403 from the API means the user has lost a role: load the roles again and leave the page. */
export const forbiddenInterceptor: HttpInterceptorFn = (request, next) => {
  // The login answers a wrong password with 403.
  if (!request.url.startsWith('/api/') || request.url === LOGIN_URL) {
    return next(request);
  }

  const currentUser = inject(CurrentUser);
  const router = inject(Router);

  return next(request).pipe(
    tap({
      error: (error: unknown) => {
        if (error instanceof HttpErrorResponse && error.status === 403) {
          currentUser.forget();
          // So that the menu keeps what the user may still see. Not for its own request, which would repeat.
          if (request.url !== ME_URL) {
            currentUser.load().subscribe();
          }
          void router.navigateByUrl('/dashboard');
        }
      },
    }),
  );
};
