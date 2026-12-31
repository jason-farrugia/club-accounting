import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideAppIcons } from '../../shared/ui/icons/app-icons';
import { ROLES_URL } from './role-api';
import { RoleList } from './role-list';

const ROLES = [
  { id: 1, code: 'ADMIN', description: 'Administrator', version: '1' },
  { id: 3, code: 'DEPTACC', description: 'Department Accountant', version: '1' },
  { id: 2, code: 'MEMBERSEC', description: 'Membership secretary', version: '1' },
];

describe('RoleList', () => {
  let fixture: ComponentFixture<RoleList>;
  let element: HTMLElement;
  let http: HttpTestingController;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
        provideAppIcons(),
      ],
    });
    fixture = TestBed.createComponent(RoleList);
    element = fixture.nativeElement;
    http = TestBed.inject(HttpTestingController);
    await fixture.whenStable();
  });

  afterEach(() => http.verify());

  async function listed(items = ROLES): Promise<string> {
    const request = http.expectOne((r) => r.url === ROLES_URL && r.method === 'GET');
    request.flush({ items, totalCount: items.length });
    await fixture.whenStable();
    return request.request.urlWithParams;
  }

  const named = (name: string) => element.querySelector<HTMLElement>(`[aria-label="${name}"]`);

  async function press(label: string): Promise<void> {
    [...document.querySelectorAll<HTMLElement>('mat-dialog-container button')]
      .find((button) => button.textContent!.trim() === label)!
      .click();
    await fixture.whenStable();
    // The dialog closes after its leave animation.
    await new Promise((resolve) => setTimeout(resolve, 200));
  }

  async function chooseDelete(): Promise<void> {
    named('Delete MEMBERSEC')!.click();
    await fixture.whenStable();
  }

  it('lists by code, with no delete action for ADMIN and DEPTACC', async () => {
    expect(await listed()).toBe('/api/roles?page=1&pageSize=10&sort=code&direction=asc');

    expect(element.querySelector('h1')!.textContent).toBe('Roles');
    expect(element.textContent).toContain('New role');
    expect(named('Search roles')).not.toBeNull();
    expect(element.textContent).toContain('Membership secretary');
    expect(named('Edit ADMIN')!.getAttribute('href')).toBe('/roles/1');
    expect(named('Delete ADMIN')).toBeNull();
    expect(named('Edit DEPTACC')).not.toBeNull();
    expect(named('Delete DEPTACC')).toBeNull();
    expect(named('Delete MEMBERSEC')).not.toBeNull();
  });

  it('asks before deleting and deletes nothing on Cancel', async () => {
    await listed();
    await chooseDelete();

    const dialog = document.querySelector('mat-dialog-container')!;
    expect(dialog.textContent).toContain('Delete role?');
    expect(dialog.textContent).toContain('The role MEMBERSEC will be permanently deleted.');
    await press('Cancel');

    http.expectNone(() => true);
  });

  it('deletes and reloads once confirmed', async () => {
    await listed();
    await chooseDelete();
    await press('Delete');

    const request = http.expectOne(`${ROLES_URL}/2`);
    expect(request.request.method).toBe('DELETE');
    request.flush(null, { status: 204, statusText: 'No Content' });
    await listed([ROLES[0]]);

    expect(element.textContent).not.toContain('Membership secretary');
  });

  it('shows why a delete was refused until dismissed', async () => {
    await listed();
    await chooseDelete();
    await press('Delete');

    http
      .expectOne(`${ROLES_URL}/2`)
      .flush(
        { title: 'The role cannot be deleted because users have it.' },
        { status: 409, statusText: 'Conflict' },
      );
    await listed();

    const banner = element.querySelector('app-error-banner')!;
    expect(banner.textContent).toContain('The role cannot be deleted because users have it.');
    named('Dismiss message')!.click();
    await fixture.whenStable();
    expect(element.querySelector('app-error-banner')).toBeNull();
  });
});
