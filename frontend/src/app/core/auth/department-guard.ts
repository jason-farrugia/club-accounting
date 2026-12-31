import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { map } from 'rxjs';
import { CurrentUser } from './current-user';

/** Allows a page to an administrator or a Department Accountant. */
export const departmentGuard: CanActivateFn = () => {
  const router = inject(Router);
  return inject(CurrentUser)
    .load()
    .pipe(
      map(
        ({ isAdmin, isDepartmentAccountant }) =>
          isAdmin || isDepartmentAccountant || router.createUrlTree(['/dashboard']),
      ),
    );
};
