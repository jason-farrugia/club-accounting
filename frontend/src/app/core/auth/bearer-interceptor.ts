import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { tap } from 'rxjs';
import { Authentication } from './authentication';
import { LOGIN_URL } from './authentication-api';

/** Authorises requests to the application's own API; the token is never sent anywhere else. */
export const bearerInterceptor: HttpInterceptorFn = (request, next) => {
  if (!request.url.startsWith('/api/') || request.url === LOGIN_URL) {
    return next(request);
  }

  const authentication = inject(Authentication);
  const session = authentication.session();
  const authorised = session
    ? request.clone({ setHeaders: { Authorization: `Bearer ${session.accessToken}` } })
    : request;

  return next(authorised).pipe(
    tap({
      error: (error: unknown) => {
        if (error instanceof HttpErrorResponse && error.status === 401) {
          authentication.signOut();
        }
      },
    }),
  );
};
