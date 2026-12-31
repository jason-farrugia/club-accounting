import { provideHttpClient } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, GuardResult, RouterStateSnapshot } from '@angular/router';
import { storeSession } from '../../../testing/session';
import { guestGuard } from './guest-guard';

describe('guestGuard', () => {
  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({ providers: [provideHttpClient()] });
  });

  afterEach(() => sessionStorage.clear());

  const run = () =>
    TestBed.runInInjectionContext(() =>
      guestGuard({} as ActivatedRouteSnapshot, {} as RouterStateSnapshot),
    ) as GuardResult;

  it('redirects a signed-in user to /dashboard', () => {
    storeSession();

    expect(String(run())).toBe('/dashboard');
  });

  it('allows the page without a session', () => {
    expect(run()).toBe(true);
  });

  it('allows the page with an expired session', () => {
    storeSession({ expiresAt: Date.now() - 1 });

    expect(run()).toBe(true);
  });
});
