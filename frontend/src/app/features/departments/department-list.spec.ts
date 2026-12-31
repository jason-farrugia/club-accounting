import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { FakeBreakpointObserver } from '../../../testing/fake-breakpoint-observer';
import { CurrentUser } from '../../core/auth/current-user';
import { provideAppIcons } from '../../shared/ui/icons/app-icons';
import { DEPARTMENTS_URL } from './department-api';
import { DepartmentList } from './department-list';

const DEPARTMENTS = [
  { id: 1, code: 'JUNIORS', description: 'Junior teams', version: '1' },
  { id: 2, code: 'SENIORS', description: 'Senior teams', version: '1' },
];

describe('DepartmentList', () => {
  let fixture: ComponentFixture<DepartmentList>;
  let element: HTMLElement;
  let http: HttpTestingController;

  async function render(isAdmin = true, phone = false): Promise<void> {
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
        provideAppIcons(),
        new FakeBreakpointObserver(phone).provide(),
        { provide: CurrentUser, useValue: { isAdmin: signal(isAdmin) } },
      ],
    });
    fixture = TestBed.createComponent(DepartmentList);
    element = fixture.nativeElement;
    http = TestBed.inject(HttpTestingController);
    await fixture.whenStable();
  }

  afterEach(() => http.verify());

  async function listed(items = DEPARTMENTS): Promise<string> {
    const request = http.expectOne((r) => r.url === DEPARTMENTS_URL && r.method === 'GET');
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
    named('Delete SENIORS')!.click();
    await fixture.whenStable();
  }

  it('lists by code, with New, edit and delete for an administrator', async () => {
    await render();

    expect(await listed()).toBe('/api/departments?page=1&pageSize=10&sort=code&direction=asc');
    expect(element.querySelector('h1')!.textContent).toBe('Departments');
    expect(element.textContent).toContain('New department');
    expect(named('Search departments')).not.toBeNull();
    expect([...element.querySelectorAll('th')].map((th) => th.textContent!.trim())).toEqual([
      'Code',
      'Description',
      'Actions',
    ]);
    expect(element.textContent).toContain('Junior teams');
    expect(named('Edit JUNIORS')!.getAttribute('href')).toBe('/departments/1');
    expect(named('Delete JUNIORS')).not.toBeNull();
  });

  for (const phone of [false, true]) {
    it(`offers an accountant no New or row actions ${phone ? 'on a phone' : 'in the table'}`, async () => {
      await render(false, phone);
      await listed();

      expect(element.textContent).toContain('Junior teams');
      expect(element.textContent).not.toContain('New department');
      expect(named('Edit JUNIORS')).toBeNull();
      expect(named('Delete JUNIORS')).toBeNull();
    });
  }

  it('asks before deleting and deletes nothing on Cancel', async () => {
    await render();
    await listed();
    await chooseDelete();

    const dialog = document.querySelector('mat-dialog-container')!;
    expect(dialog.textContent).toContain('Delete department?');
    expect(dialog.textContent).toContain('The department SENIORS will be permanently deleted.');
    await press('Cancel');

    http.expectNone(() => true);
  });

  it('deletes and reloads once confirmed', async () => {
    await render();
    await listed();
    await chooseDelete();
    await press('Delete');

    const request = http.expectOne(`${DEPARTMENTS_URL}/2`);
    expect(request.request.method).toBe('DELETE');
    request.flush(null, { status: 204, statusText: 'No Content' });
    await listed([DEPARTMENTS[0]]);

    expect(element.textContent).not.toContain('Senior teams');
  });

  it('shows why a delete was refused until dismissed', async () => {
    await render();
    await listed();
    await chooseDelete();
    await press('Delete');

    const title = 'The department cannot be deleted because users are assigned to it.';
    http
      .expectOne(`${DEPARTMENTS_URL}/2`)
      .flush({ title }, { status: 409, statusText: 'Conflict' });
    await listed();

    expect(element.querySelector('app-error-banner')!.textContent).toContain(title);
    named('Dismiss message')!.click();
    await fixture.whenStable();
    expect(element.querySelector('app-error-banner')).toBeNull();
  });
});
