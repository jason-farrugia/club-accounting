import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, Router, RouterStateSnapshot, UrlTree } from '@angular/router';
import { firstValueFrom, Observable, of } from 'rxjs';
import { adminGuard } from './admin-guard';
import { CurrentUser } from './current-user';

describe('adminGuard', () => {
  function run(isAdmin: boolean): Promise<boolean | UrlTree> {
    TestBed.configureTestingModule({
      providers: [{ provide: CurrentUser, useValue: { load: () => of({ isAdmin }) } }],
    });
    return firstValueFrom(
      TestBed.runInInjectionContext(() =>
        adminGuard({} as ActivatedRouteSnapshot, {} as RouterStateSnapshot),
      ) as Observable<boolean | UrlTree>,
    );
  }

  it('lets an administrator through', async () => {
    expect(await run(true)).toBe(true);
  });

  it('sends anyone else to the dashboard', async () => {
    const result = await run(false);

    expect(TestBed.inject(Router).serializeUrl(result as UrlTree)).toBe('/dashboard');
  });
});
