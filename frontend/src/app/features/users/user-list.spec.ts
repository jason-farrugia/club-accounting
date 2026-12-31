import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { FakeBreakpointObserver } from '../../../testing/fake-breakpoint-observer';
import { storeSession } from '../../../testing/session';
import { CurrentUser } from '../../core/auth/current-user';
import { provideAppIcons } from '../../shared/ui/icons/app-icons';
import { User } from './user';
import { USERS_URL } from './user-api';
import { UserList } from './user-list';

const user = (id: number, username: string, extra: Partial<User> = {}): User => ({
  id,
  username,
  firstName: 'Jamie',
  lastName: 'Carter',
  email: `${username}@example.com`,
  isActive: true,
  departmentIds: [],
  roles: [],
  version: '1',
  ...extra,
});

const ADMIN = user(1, 'admin', { firstName: null, lastName: null, email: null });
const SELF = user(2, 'self');
const OTHER = user(3, 'jcarter');
const INACTIVE = user(4, 'rsinger', { isActive: false });

describe('UserList', () => {
  let fixture: ComponentFixture<UserList>;
  let element: HTMLElement;
  let http: HttpTestingController;

  async function render(phone = false): Promise<void> {
    sessionStorage.clear();
    storeSession();
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
        provideAppIcons(),
        new FakeBreakpointObserver(phone).provide(),
      ],
    });
    http = TestBed.inject(HttpTestingController);
    TestBed.inject(CurrentUser).load().subscribe();
    http.expectOne('/api/auth/me').flush({ id: SELF.id, username: 'self', roles: ['ADMIN'] });
    fixture = TestBed.createComponent(UserList);
    element = fixture.nativeElement;
    await fixture.whenStable();
  }

  afterEach(() => sessionStorage.clear());

  /** Answers the list request, and the photo requests of the rows with "no photo". */
  async function listed(items: User[]): Promise<string> {
    const request = http.expectOne((r) => r.url === USERS_URL && r.method === 'GET');
    request.flush({ items, totalCount: items.length });
    await fixture.whenStable();
    http
      .match((r) => r.url.endsWith('/photo'))
      .forEach((photo) => photo.flush(new Blob(), { status: 404, statusText: 'Not Found' }));
    await fixture.whenStable();
    return request.request.urlWithParams;
  }

  const named = (name: string) => element.querySelector<HTMLElement>(`[aria-label="${name}"]`);
  const rows = () =>
    [...element.querySelectorAll('tbody tr')].map((row) =>
      [...row.querySelectorAll('td')].slice(1, 6).map((cell) => cell.textContent!.trim()),
    );

  async function click(target: Element | null | undefined): Promise<void> {
    (target as HTMLElement).click();
    await fixture.whenStable();
  }

  async function press(label: string): Promise<void> {
    await click(
      [...document.querySelectorAll('mat-dialog-container button')].find(
        (button) => button.textContent!.trim() === label,
      ),
    );
    // The dialog closes after its leave animation.
    await new Promise((resolve) => setTimeout(resolve, 200));
  }

  it('shows the seeded admin with dashes, a placeholder and as active', async () => {
    await render();

    expect(await listed([ADMIN])).toBe('/api/users?page=1&pageSize=10&sort=username&direction=asc');

    expect(element.querySelector('h1')!.textContent).toBe('Users');
    expect(element.textContent).toContain('New user');
    expect(named('Search users')).not.toBeNull();
    expect(rows()).toEqual([['admin', '–', '–', '–', 'Active']]);
    expect(element.querySelector('tbody app-user-photo mat-icon')).not.toBeNull();
  });

  it('asks the server to sort by a column', async () => {
    await render();
    await listed([ADMIN]);

    const status = [...element.querySelectorAll('th')].find(
      (cell) => cell.textContent!.trim() === 'Status',
    )!;
    await click(status.querySelector('.mat-sort-header-container'));

    expect(await listed([ADMIN])).toBe('/api/users?page=1&pageSize=10&sort=status&direction=asc');
  });

  it('offers delete or reactivate by state, and no delete on admin and the own row', async () => {
    await render();
    await listed([ADMIN, SELF, OTHER, INACTIVE]);

    expect(named('Edit jcarter')!.getAttribute('href')).toBe('/users/3');
    expect(named('Delete jcarter')).not.toBeNull();
    expect(named('Delete admin')).toBeNull();
    expect(named('Delete self')).toBeNull();
    expect(named('Delete rsinger')).toBeNull();
    expect(named('Reactivate rsinger')).not.toBeNull();
    expect(named('Reactivate jcarter')).toBeNull();
    expect(rows()[3][4]).toBe('Inactive');
  });

  it('deactivates once confirmed', async () => {
    await render();
    await listed([OTHER]);

    await click(named('Delete jcarter'));
    const dialog = document.querySelector('mat-dialog-container')!;
    expect(dialog.textContent).toContain('Delete user?');
    expect(dialog.textContent).toContain(
      'jcarter will be deactivated and can no longer sign in. The record is kept and the user can be reactivated later.',
    );
    await press('Delete');
    const request = http.expectOne(`${USERS_URL}/3/deactivate`);
    expect(request.request.method).toBe('POST');
    request.flush(null);
    await listed([{ ...OTHER, isActive: false }]);

    expect(rows()[0][4]).toBe('Inactive');
    expect(named('Reactivate jcarter')).not.toBeNull();
  });

  it('requests nothing on Cancel', async () => {
    await render();
    await listed([OTHER]);

    await click(named('Delete jcarter'));
    await press('Cancel');

    http.expectNone(() => true);
  });

  it('reactivates without asking and updates the row', async () => {
    await render();
    await listed([INACTIVE]);

    await click(named('Reactivate rsinger'));
    http.expectOne(`${USERS_URL}/4/reactivate`).flush(null);
    await listed([{ ...INACTIVE, isActive: true }]);

    expect(rows()[0][4]).toBe('Active');
  });

  it('shows why an action was refused until dismissed', async () => {
    await render();
    await listed([INACTIVE]);

    await click(named('Reactivate rsinger'));
    http
      .expectOne(`${USERS_URL}/4/reactivate`)
      .flush({ title: 'Refused by the server.' }, { status: 409, statusText: 'Conflict' });
    await listed([INACTIVE]);

    expect(element.querySelector('app-error-banner')!.textContent).toContain(
      'Refused by the server.',
    );
    await click(named('Dismiss message'));
    expect(element.querySelector('app-error-banner')).toBeNull();
  });

  it('shows cards with a Sort by control on a phone', async () => {
    await render(true);
    await listed([OTHER, INACTIVE]);

    const cards = [...element.querySelectorAll('li')];
    expect(cards).toHaveLength(2);
    for (const text of ['jcarter', 'Jamie Carter', 'jcarter@example.com', 'Active']) {
      expect(cards[0].textContent).toContain(text);
    }
    expect(cards[1].textContent).toContain('Inactive');
    expect(named('Sort by: Username')).not.toBeNull();
    expect(named('Delete jcarter')).not.toBeNull();
    expect(named('Reactivate rsinger')).not.toBeNull();
  });
});
