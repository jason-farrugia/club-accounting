import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { storeSession } from '../../../testing/session';
import { bearerInterceptor } from './bearer-interceptor';

describe('bearerInterceptor', () => {
  let client: HttpClient;
  let http: HttpTestingController;
  let navigate: ReturnType<typeof vi.fn>;

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([bearerInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    client = TestBed.inject(HttpClient);
    http = TestBed.inject(HttpTestingController);
    navigate = vi.fn().mockResolvedValue(true);
    TestBed.inject(Router).navigateByUrl = navigate as Router['navigateByUrl'];
  });

  afterEach(() => {
    http.verify();
    sessionStorage.clear();
  });

  function authorizationSentTo(url: string): string | null {
    client.get(url).subscribe();
    const request = http.expectOne(url);
    request.flush(null);
    return request.request.headers.get('Authorization');
  }

  it('adds the Bearer token to API requests', () => {
    storeSession();

    expect(authorizationSentTo('/api/members')).toBe('Bearer test-access-token');
  });

  it('adds no token to the login request', () => {
    storeSession();

    expect(authorizationSentTo('/api/auth/login')).toBeNull();
  });

  it('adds no token without a session', () => {
    expect(authorizationSentTo('/api/members')).toBeNull();
  });

  it('adds no token to requests outside the own API', () => {
    storeSession();

    for (const url of [
      'https://example.com/api/members',
      '//example.com/api/x',
      '/apix',
      '/assets/a',
    ]) {
      expect(authorizationSentTo(url)).toBeNull();
    }
  });

  function fail(status: number): number | undefined {
    let received: number | undefined;
    client.get('/api/members').subscribe({ error: (error) => (received = error.status) });
    http.expectOne('/api/members').flush(null, { status, statusText: 'Error' });
    return received;
  }

  it('clears the session and goes to /login on 401, and passes the error on', () => {
    storeSession();

    expect(fail(401)).toBe(401);
    expect(sessionStorage.length).toBe(0);
    expect(navigate).toHaveBeenCalledWith('/login');
  });

  it('keeps the session on other errors', () => {
    storeSession();

    expect(fail(403)).toBe(403);
    expect(sessionStorage.length).toBe(1);
    expect(navigate).not.toHaveBeenCalled();
  });
});
