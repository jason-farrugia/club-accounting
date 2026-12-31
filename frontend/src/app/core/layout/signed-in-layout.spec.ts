import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { FakeBreakpointObserver } from '../../../testing/fake-breakpoint-observer';
import { stubObjectUrls } from '../../../testing/object-urls';
import { storeSession } from '../../../testing/session';
import { provideAppIcons } from '../../shared/ui/icons/app-icons';
import { Authentication } from '../auth/authentication';
import { ME_URL } from '../auth/authentication-api';
import { UserPhotoApi } from '../users/user-photo-api';
import { SignedInLayout } from './signed-in-layout';

@Component({ template: 'A page' })
class Page {}

describe('SignedInLayout', () => {
  let harness: RouterTestingHarness;
  let element: HTMLElement;
  let http: HttpTestingController;
  let urls: ReturnType<typeof stubObjectUrls>;

  beforeEach(() => (urls = stubObjectUrls()));

  async function render(roles: string[], url = '/dashboard', phone = false): Promise<void> {
    sessionStorage.clear();
    storeSession();
    TestBed.configureTestingModule({
      providers: [
        provideRouter([
          {
            path: '',
            component: SignedInLayout,
            children: [
              { path: 'dashboard', component: Page },
              { path: 'roles/new', component: Page },
              { path: 'users/:id', component: Page },
              { path: 'departments/:id', component: Page },
            ],
          },
        ]),
        provideHttpClient(),
        provideHttpClientTesting(),
        provideAppIcons(),
        new FakeBreakpointObserver(phone).provide(),
      ],
    });
    harness = await RouterTestingHarness.create(url);
    http = TestBed.inject(HttpTestingController);
    http.expectOne(ME_URL).flush({ id: 7, username: 'admin', roles });
    element = harness.fixture.nativeElement;
    await harness.fixture.whenStable();
  }

  afterEach(() => {
    sessionStorage.clear();
    urls.restore();
  });

  const photo = () => element.querySelector('mat-toolbar app-user-photo')!;

  async function answerPhoto(found: boolean): Promise<void> {
    await harness.fixture.whenStable();
    const request = http.expectOne('/api/users/7/photo');
    if (found) {
      request.flush(new Blob(['photo']));
    } else {
      request.flush(new Blob(), { status: 404, statusText: 'Not Found' });
    }
    await harness.fixture.whenStable();
  }

  const entries = () =>
    [...element.querySelectorAll('app-side-menu a')].map((link) => link.textContent!.trim());
  const current = () => element.querySelector('app-side-menu a.active')?.textContent?.trim();
  const button = (name: string) =>
    [...element.querySelectorAll('button')].find(
      (item) => (item.getAttribute('aria-label') ?? item.textContent!.trim()) === name,
    );
  const drawerOpen = () =>
    element.querySelector('mat-sidenav')!.classList.contains('mat-drawer-opened');

  it('offers an administrator every entry', async () => {
    await render(['ADMIN']);

    expect(entries()).toEqual(['Dashboard', 'Roles', 'Users', 'Departments']);
    expect(current()).toBe('Dashboard');
    expect(element.textContent).toContain('Club Accounting');
    expect(element.textContent).toContain('A page');
    expect(button('Open menu')).toBeUndefined();
  });

  it('offers others only Dashboard', async () => {
    await render([]);

    expect(entries()).toEqual(['Dashboard']);
  });

  it('offers a Department Accountant Dashboard and Departments', async () => {
    await render(['DEPTACC']);

    expect(entries()).toEqual(['Dashboard', 'Departments']);
  });

  it('offers an administrator who is also an accountant every entry once', async () => {
    await render(['ADMIN', 'DEPTACC']);

    expect(entries()).toEqual(['Dashboard', 'Roles', 'Users', 'Departments']);
  });

  it('highlights Departments on a department form', async () => {
    await render(['ADMIN'], '/departments/3');

    expect(current()).toBe('Departments');
  });

  it('keeps the section highlighted on a sub-page', async () => {
    await render(['ADMIN'], '/roles/new');

    expect(current()).toBe('Roles');
  });

  it('highlights Users on a user form', async () => {
    await render(['ADMIN'], '/users/3');

    expect(current()).toBe('Users');
  });

  for (const phone of [false, true]) {
    it(`shows the own photo next to Sign out, ${phone ? 'also on a phone' : 'on a wide screen'}`, async () => {
      await render([], '/dashboard', phone);

      await answerPhoto(true);

      expect(photo().querySelector('img')!.getAttribute('src')).toBe('blob:test/1');
      expect(photo().nextElementSibling!.textContent!.trim()).toBe('Sign out');
    });
  }

  it('shows the placeholder without a photo and follows a saved one', async () => {
    await render(['ADMIN']);
    await answerPhoto(false);
    expect(photo().querySelector('img')).toBeNull();
    expect(photo().querySelector('mat-icon')).not.toBeNull();

    TestBed.inject(UserPhotoApi)
      .put(7, new Blob(['new']))
      .subscribe();
    http.expectOne((request) => request.method === 'PUT').flush(null);
    await answerPhoto(true);

    expect(photo().querySelector('img')).not.toBeNull();
  });

  it('signs out', async () => {
    await render([]);
    const signOut = vi.spyOn(TestBed.inject(Authentication), 'signOut').mockReturnValue(undefined);

    button('Sign out')!.click();

    expect(signOut).toHaveBeenCalledOnce();
  });

  it('opens the menu from the menu button on a phone and closes it on a choice', async () => {
    await render(['ADMIN'], '/roles/new', true);
    expect(drawerOpen()).toBe(false);

    button('Open menu')!.click();
    await harness.fixture.whenStable();
    expect(drawerOpen()).toBe(true);

    element.querySelector<HTMLAnchorElement>('app-side-menu a')!.click();
    await harness.fixture.whenStable();

    expect(TestBed.inject(Router).url).toBe('/dashboard');
    expect(drawerOpen()).toBe(false);
  });

  it('closes the menu on the backdrop', async () => {
    await render([], '/dashboard', true);
    button('Open menu')!.click();
    await harness.fixture.whenStable();

    element.querySelector<HTMLElement>('.mat-drawer-backdrop')!.click();
    await harness.fixture.whenStable();

    expect(drawerOpen()).toBe(false);
  });
});
