import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { storeSession } from '../testing/session';
import { routes } from './app.routes';
import { SESSION_STORAGE_KEY } from './core/auth/authentication';
import { ME_URL } from './core/auth/authentication-api';
import { forbiddenInterceptor } from './core/auth/forbidden-interceptor';
import { provideAppIcons } from './shared/ui/icons/app-icons';

describe('routes', () => {
  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideRouter(routes),
        provideHttpClient(),
        provideHttpClientTesting(),
        provideAppIcons(),
      ],
    });
  });

  afterEach(() => sessionStorage.clear());

  async function open(url: string): Promise<{ url: string; text: string }> {
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl(url);
    return {
      url: TestBed.inject(Router).url,
      // The whole application area: the signed-in pages are inside the layout.
      text: harness.fixture.nativeElement.textContent ?? '',
    };
  }

  for (const url of ['/dashboard', '/', '/unknown/path']) {
    it(`ends on /login without a session when opening ${url}`, async () => {
      const page = await open(url);

      expect(page.url).toBe('/login');
      expect(page.text).toContain('Sign in to continue');
      expect(page.text).not.toContain('Hello');
    });

    it(`shows the dashboard with a session when opening ${url}`, async () => {
      storeSession();

      const page = await open(url);

      expect(page.url).toBe('/dashboard');
      expect(page.text).toContain('Hello, admin');
    });
  }

  it('leads a signed-in user from /login to /dashboard', async () => {
    storeSession();

    expect((await open('/login')).url).toBe('/dashboard');
  });

  async function openAs(url: string, roles: string[]): Promise<string> {
    storeSession();
    const harness = await RouterTestingHarness.create();
    const navigation = harness.navigateByUrl(url);
    const http = TestBed.inject(HttpTestingController);
    const requests = await vi.waitFor(() => {
      const found = http.match(ME_URL);
      expect(found.length).toBeGreaterThan(0);
      return found;
    });
    requests.forEach((request) => request.flush({ id: 1, username: 'admin', roles }));
    await navigation;
    await harness.fixture.whenStable();
    return TestBed.inject(Router).url;
  }

  for (const url of [
    '/roles',
    '/roles/new',
    '/roles/3',
    '/users',
    '/users/new',
    '/users/3',
    '/departments/new',
    '/departments/3',
  ]) {
    it(`sends a user without ADMIN from ${url} to /dashboard`, async () => {
      expect(await openAs(url, [])).toBe('/dashboard');
    });

    it(`keeps an administrator on ${url} after a reload`, async () => {
      expect(await openAs(url, ['ADMIN'])).toBe(url);
    });

    it(`sends a signed-out user from ${url} to /login`, async () => {
      expect((await open(url)).url).toBe('/login');
    });
  }

  for (const roles of [['ADMIN'], ['DEPTACC']]) {
    it(`shows the departments list to ${roles[0]}, also after a reload`, async () => {
      expect(await openAs('/departments', roles)).toBe('/departments');
    });
  }

  it('sends a user with neither role from /departments to /dashboard', async () => {
    expect(await openAs('/departments', [])).toBe('/dashboard');
  });

  for (const url of ['/departments/new', '/departments/3']) {
    it(`sends a Department Accountant from ${url} to /dashboard`, async () => {
      expect(await openAs(url, ['DEPTACC'])).toBe('/dashboard');
    });
  }

  it('leaves a user page on a 403', async () => {
    TestBed.resetTestingModule();
    TestBed.configureTestingModule({
      providers: [
        provideRouter(routes),
        provideHttpClient(withInterceptors([forbiddenInterceptor])),
        provideHttpClientTesting(),
        provideAppIcons(),
      ],
    });
    expect(await openAs('/users', ['ADMIN'])).toBe('/users');
    const http = TestBed.inject(HttpTestingController);

    const list = await vi.waitFor(() => http.expectOne((request) => request.url === '/api/users'));
    list.flush(null, { status: 403, statusText: 'Forbidden' });

    await vi.waitFor(() => expect(TestBed.inject(Router).url).toBe('/dashboard'));
  });

  it('leaves a signed-in page when the session has expired on navigation', async () => {
    storeSession();
    await open('/dashboard');
    storeSession({ expiresAt: Date.now() - 1 });

    await TestBed.inject(Router).navigateByUrl('/roles');

    expect(TestBed.inject(Router).url).toBe('/login');
  });

  it('clears an expired session and shows the login screen', async () => {
    storeSession({ expiresAt: Date.now() - 1 });

    const page = await open('/dashboard');

    expect(page.url).toBe('/login');
    expect(sessionStorage.getItem(SESSION_STORAGE_KEY)).toBeNull();
  });
});
