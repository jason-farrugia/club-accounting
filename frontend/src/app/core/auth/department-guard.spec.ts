import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, Router, RouterStateSnapshot, UrlTree } from '@angular/router';
import { firstValueFrom, Observable, of } from 'rxjs';
import { CurrentUser, UserAccess } from './current-user';
import { departmentGuard } from './department-guard';

describe('departmentGuard', () => {
  function run(access: UserAccess): Promise<boolean | UrlTree> {
    TestBed.configureTestingModule({
      providers: [{ provide: CurrentUser, useValue: { load: () => of(access) } }],
    });
    return firstValueFrom(
      TestBed.runInInjectionContext(() =>
        departmentGuard({} as ActivatedRouteSnapshot, {} as RouterStateSnapshot),
      ) as Observable<boolean | UrlTree>,
    );
  }

  it('lets an administrator through', async () => {
    expect(await run({ isAdmin: true, isDepartmentAccountant: false })).toBe(true);
  });

  it('lets a Department Accountant through', async () => {
    expect(await run({ isAdmin: false, isDepartmentAccountant: true })).toBe(true);
  });

  it('sends anyone else to the dashboard', async () => {
    const result = await run({ isAdmin: false, isDepartmentAccountant: false });

    expect(TestBed.inject(Router).serializeUrl(result as UrlTree)).toBe('/dashboard');
  });
});
