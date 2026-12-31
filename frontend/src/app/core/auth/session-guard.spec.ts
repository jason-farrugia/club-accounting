import { provideHttpClient } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, GuardResult, RouterStateSnapshot } from '@angular/router';
import { storeSession } from '../../../testing/session';
import { sessionGuard } from './session-guard';

describe('sessionGuard', () => {
  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({ providers: [provideHttpClient()] });
  });

  afterEach(() => sessionStorage.clear());

  const run = () =>
    TestBed.runInInjectionContext(() =>
      sessionGuard({} as ActivatedRouteSnapshot, {} as RouterStateSnapshot),
    ) as GuardResult;

  it('allows the page with an unexpired session', () => {
    storeSession();

    expect(run()).toBe(true);
  });

  it('redirects to /login without a session', () => {
    expect(String(run())).toBe('/login');
  });

  it('clears an expired session and redirects to /login', () => {
    storeSession({ expiresAt: Date.now() - 1 });

    expect(String(run())).toBe('/login');
    expect(sessionStorage.length).toBe(0);
  });
});
