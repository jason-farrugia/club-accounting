import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { FakeBreakpointObserver } from '../../../testing/fake-breakpoint-observer';
import { storeSession } from '../../../testing/session';
import { provideAppIcons } from '../../shared/ui/icons/app-icons';
import { Authentication } from '../auth/authentication';
import { ME_URL } from '../auth/authentication-api';
import { SignedInLayout } from './signed-in-layout';

@Component({ template: 'A page' })
class Page {}

describe('SignedInLayout', () => {
  let harness: RouterTestingHarness;
  let element: HTMLElement;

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
    TestBed.inject(HttpTestingController).expectOne(ME_URL).flush({ username: 'admin', roles });
    element = harness.fixture.nativeElement;
    await harness.fixture.whenStable();
  }

  afterEach(() => sessionStorage.clear());

  const entries = () =>
    [...element.querySelectorAll('app-side-menu a')].map((link) => link.textContent!.trim());
  const current = () => element.querySelector('app-side-menu a.active')?.textContent?.trim();
  const button = (name: string) =>
    [...element.querySelectorAll('button')].find(
      (item) => (item.getAttribute('aria-label') ?? item.textContent!.trim()) === name,
    );
  const drawerOpen = () =>
    element.querySelector('mat-sidenav')!.classList.contains('mat-drawer-opened');

  it('offers an administrator Dashboard and Roles, and no Users', async () => {
    await render(['ADMIN']);

    expect(entries()).toEqual(['Dashboard', 'Roles']);
    expect(current()).toBe('Dashboard');
    expect(element.textContent).toContain('Club Accounting');
    expect(element.textContent).toContain('A page');
    expect(button('Open menu')).toBeUndefined();
  });

  it('offers others only Dashboard', async () => {
    await render([]);

    expect(entries()).toEqual(['Dashboard']);
  });

  it('keeps the section highlighted on a sub-page', async () => {
    await render(['ADMIN'], '/roles/new');

    expect(current()).toBe('Roles');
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
