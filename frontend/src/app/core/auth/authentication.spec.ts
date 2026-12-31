import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { storeSession } from '../../../testing/session';
import { Authentication, SESSION_STORAGE_KEY } from './authentication';

describe('Authentication', () => {
  let http: HttpTestingController;
  let navigate: ReturnType<typeof vi.fn>;

  beforeEach(() => {
    vi.useFakeTimers();
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
    navigate = vi.fn().mockResolvedValue(true);
    TestBed.inject(Router).navigateByUrl = navigate as Router['navigateByUrl'];
  });

  afterEach(() => {
    http.verify();
    sessionStorage.clear();
    vi.useRealTimers();
  });

  function signIn(expiresIn = 60): Authentication {
    const authentication = TestBed.inject(Authentication);
    authentication.signIn('admin', 'secret-password').subscribe();
    http
      .expectOne('/api/auth/login')
      .flush({ accessToken: 'access', refreshToken: 'refresh', expiresIn });
    return authentication;
  }

  it('stores the tokens, the computed expiry and the username', () => {
    const authentication = signIn(900);

    const expected = {
      accessToken: 'access',
      refreshToken: 'refresh',
      expiresAt: Date.now() + 900_000,
      username: 'admin',
    };
    expect(JSON.parse(sessionStorage.getItem(SESSION_STORAGE_KEY)!)).toEqual(expected);
    expect(authentication.session()).toEqual(expected);
  });

  it('keeps the password nowhere and uses neither localStorage nor cookies', () => {
    signIn();

    expect(JSON.stringify({ ...sessionStorage })).not.toContain('secret-password');
    expect(localStorage.length).toBe(0);
    expect(document.cookie).toBe('');
  });

  it('stores nothing when the sign-in fails', () => {
    const authentication = TestBed.inject(Authentication);
    let failed = false;

    authentication.signIn('admin', 'wrong').subscribe({ error: () => (failed = true) });
    http.expectOne('/api/auth/login').flush(null, { status: 403, statusText: 'Forbidden' });

    expect(failed).toBe(true);
    expect(sessionStorage.length).toBe(0);
    expect(vi.getTimerCount()).toBe(0);
  });

  it('treats an unreadable stored value as signed out', () => {
    for (const value of ['not json', 'null', '{"accessToken":"a"}']) {
      sessionStorage.setItem(SESSION_STORAGE_KEY, value);

      expect(TestBed.inject(Authentication).session()).toBeNull();
    }
  });

  it('signs out by clearing the session and going to /login, without a request', () => {
    const authentication = signIn();

    authentication.signOut();

    expect(sessionStorage.length).toBe(0);
    expect(navigate).toHaveBeenCalledWith('/login');
    expect(vi.getTimerCount()).toBe(0);
    http.expectNone(() => true);
  });

  it('signs out when the token expires while idle, without using the refresh token', () => {
    signIn(60);

    vi.advanceTimersByTime(59_000);
    expect(navigate).not.toHaveBeenCalled();
    vi.advanceTimersByTime(1_000);

    expect(sessionStorage.length).toBe(0);
    expect(navigate).toHaveBeenCalledExactlyOnceWith('/login');
    expect(vi.getTimerCount()).toBe(0);
    http.expectNone(() => true);
  });

  it('notices expiry at the next check when the clock jumped, as after sleep', () => {
    signIn(900);

    vi.setSystemTime(Date.now() + 3_600_000);
    vi.advanceTimersByTime(1_000);

    expect(navigate).toHaveBeenCalledWith('/login');
  });

  it('ends a session restored after a reload at its original expiry', () => {
    storeSession({ expiresAt: Date.now() + 5_000 });

    TestBed.inject(Authentication);
    vi.advanceTimersByTime(4_000);
    expect(navigate).not.toHaveBeenCalled();
    vi.advanceTimersByTime(1_000);

    expect(sessionStorage.length).toBe(0);
    expect(navigate).toHaveBeenCalledWith('/login');
  });

  it('clears a session that had already expired when it is created', () => {
    storeSession({ expiresAt: Date.now() - 1 });

    expect(TestBed.inject(Authentication).session()).toBeNull();
    expect(sessionStorage.length).toBe(0);
    expect(vi.getTimerCount()).toBe(0);
  });
});
