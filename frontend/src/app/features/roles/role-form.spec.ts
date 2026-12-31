import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { ROLES_URL } from './role-api';
import { RoleForm } from './role-form';

const CHAIR = { id: 3, code: 'CHAIR', description: 'Chair', version: '7' };

describe('RoleForm', () => {
  let harness: RouterTestingHarness;
  let element: HTMLElement;
  let http: HttpTestingController;

  async function open(url: string): Promise<void> {
    TestBed.configureTestingModule({
      providers: [
        provideRouter([
          { path: 'roles', children: [] },
          { path: 'roles/new', component: RoleForm },
          { path: 'roles/:id', component: RoleForm },
        ]),
        provideHttpClient(),
        provideHttpClientTesting(),
      ],
    });
    harness = await RouterTestingHarness.create(url);
    element = harness.fixture.nativeElement;
    http = TestBed.inject(HttpTestingController);
    await harness.fixture.whenStable();
  }

  afterEach(() => http.verify());

  async function edit(role = CHAIR): Promise<void> {
    await open(`/roles/${role.id}`);
    http.expectOne(`${ROLES_URL}/${role.id}`).flush(role);
    await harness.fixture.whenStable();
  }

  const inputs = () => [...element.querySelectorAll('input')];
  const errors = () => [...element.querySelectorAll('mat-error')].map((e) => e.textContent);
  const saveButton = () => element.querySelector<HTMLButtonElement>('button[type=submit]')!;
  const url = () => TestBed.inject(Router).url;

  async function fill(code: string, description: string): Promise<void> {
    [code, description].forEach((value, index) => {
      inputs()[index].value = value;
      inputs()[index].dispatchEvent(new Event('input'));
    });
    await harness.fixture.whenStable();
  }

  async function save(): Promise<void> {
    saveButton().click();
    await harness.fixture.whenStable();
  }

  async function refuse(status: number, body: object): Promise<void> {
    http.expectOne(() => true).flush(body, { status, statusText: 'Refused' });
    await harness.fixture.whenStable();
  }

  it('creates a role and returns to the list', async () => {
    await open('/roles/new');
    expect(element.querySelector('h1')!.textContent).toBe('New role');

    await fill(' Treas ', ' Money ');
    await save();

    const request = http.expectOne(ROLES_URL);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ code: 'Treas', description: 'Money' });
    request.flush(CHAIR);
    await harness.fixture.whenStable();
    expect(url()).toBe('/roles');
  });

  it('updates a role with the version that was read and returns to the list', async () => {
    await edit();
    expect(element.querySelector('h1')!.textContent).toBe('Edit role');
    expect(inputs().map((input) => input.value)).toEqual(['CHAIR', 'Chair']);
    expect(inputs()[0].readOnly).toBe(false);

    await fill('CHAIR', 'Chairs the club');
    await save();

    const request = http.expectOne(`${ROLES_URL}/3`);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({
      code: 'CHAIR',
      description: 'Chairs the club',
      version: '7',
    });
    request.flush(CHAIR);
    await harness.fixture.whenStable();
    expect(url()).toBe('/roles');
  });

  it('refuses empty and too long values at their fields', async () => {
    await open('/roles/new');

    await fill('12345678901', '');
    await save();

    expect(errors()).toEqual(['Code must be at most 10 characters.', 'Description is required.']);
    http.expectNone(() => true);
  });

  it('shows a duplicate code at the code field', async () => {
    await open('/roles/new');
    await fill('TREASURER', 'Money');
    await save();

    await refuse(409, { title: 'A role with this code already exists.', field: 'code' });

    expect(errors()).toEqual(['A role with this code already exists.']);
    expect(url()).toBe('/roles/new');
  });

  it('says when the role was changed by someone else', async () => {
    await edit();
    await save();

    const title = 'This role was changed by someone else. Reload it and try again.';
    await refuse(409, { title });

    expect(element.querySelector('[role=alert]')!.textContent).toBe(title);
    expect(url()).toBe('/roles/3');
  });

  it('keeps the code of ADMIN read-only, with a hint', async () => {
    await edit({ id: 1, code: 'ADMIN', description: 'Administrator', version: '1' });

    expect(inputs()[0].readOnly).toBe(true);
    expect(inputs()[1].readOnly).toBe(false);
    expect(element.querySelector('mat-hint')!.textContent).toBe(
      'The code of the ADMIN role cannot be changed.',
    );
  });

  it('keeps the code of DEPTACC read-only and saves its description', async () => {
    await edit({ id: 2, code: 'DEPTACC', description: 'Department Accountant', version: '1' });

    expect(inputs()[0].readOnly).toBe(true);
    expect(element.querySelector('mat-hint')!.textContent).toBe(
      'The code of the DEPTACC role cannot be changed.',
    );

    await fill('DEPTACC', 'Accountant of a department');
    await save();

    const request = http.expectOne(`${ROLES_URL}/2`);
    expect(request.request.body.description).toBe('Accountant of a department');
    request.flush(CHAIR);
  });

  it('says when the role does not exist and offers the way back', async () => {
    await open('/roles/99');

    await refuse(404, {});

    expect(element.textContent).toContain('The role was not found.');
    element.querySelector('a')!.click();
    await harness.fixture.whenStable();
    expect(url()).toBe('/roles');
  });

  it('cannot save a role that could not be loaded', async () => {
    await open('/roles/3');

    await refuse(500, {});

    expect(element.textContent).toContain('The role could not be loaded.');
    expect(saveButton().disabled).toBe(true);
  });

  it('returns to the list on Cancel without saving', async () => {
    await edit();
    await fill('OTHER', 'Other');

    [...element.querySelectorAll('button')]
      .find((button) => button.textContent!.trim() === 'Cancel')!
      .click();
    await harness.fixture.whenStable();

    expect(url()).toBe('/roles');
    http.expectNone(() => true);
  });
});
