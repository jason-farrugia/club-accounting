import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { storeSession } from '../testing/session';
import { routes } from './app.routes';
import { SESSION_STORAGE_KEY } from './core/auth/authentication';

describe('routes', () => {
  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideRouter(routes), provideHttpClient(), provideHttpClientTesting()],
    });
  });

  afterEach(() => sessionStorage.clear());

  async function open(url: string): Promise<{ url: string; text: string }> {
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl(url);
    return {
      url: TestBed.inject(Router).url,
      text: harness.routeNativeElement?.textContent ?? '',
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

  it('clears an expired session and shows the login screen', async () => {
    storeSession({ expiresAt: Date.now() - 1 });

    const page = await open('/dashboard');

    expect(page.url).toBe('/login');
    expect(sessionStorage.getItem(SESSION_STORAGE_KEY)).toBeNull();
  });
});
