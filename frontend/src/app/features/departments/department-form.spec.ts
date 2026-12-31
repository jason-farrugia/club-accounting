import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { DEPARTMENTS_URL } from './department-api';
import { DepartmentForm } from './department-form';

const YOUTH = { id: 3, code: 'YOUTH', description: 'Youth teams', version: '7' };

describe('DepartmentForm', () => {
  let harness: RouterTestingHarness;
  let element: HTMLElement;
  let http: HttpTestingController;

  async function open(url: string): Promise<void> {
    TestBed.configureTestingModule({
      providers: [
        provideRouter([
          { path: 'departments', children: [] },
          { path: 'departments/new', component: DepartmentForm },
          { path: 'departments/:id', component: DepartmentForm },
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

  async function edit(department = YOUTH): Promise<void> {
    await open(`/departments/${department.id}`);
    http.expectOne(`${DEPARTMENTS_URL}/${department.id}`).flush(department);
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

  it('creates a department and returns to the list', async () => {
    await open('/departments/new');
    expect(element.querySelector('h1')!.textContent).toBe('New department');

    await fill(' Treas ', ' Money ');
    await save();

    const request = http.expectOne(DEPARTMENTS_URL);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ code: 'Treas', description: 'Money' });
    request.flush(YOUTH);
    await harness.fixture.whenStable();
    expect(url()).toBe('/departments');
  });

  it('updates a department with the version that was read and returns to the list', async () => {
    await edit();
    expect(element.querySelector('h1')!.textContent).toBe('Edit department');
    expect(inputs().map((input) => input.value)).toEqual(['YOUTH', 'Youth teams']);
    expect(inputs()[0].readOnly).toBe(false);

    await fill('YOUTH', 'Youth teams and more');
    await save();

    const request = http.expectOne(`${DEPARTMENTS_URL}/3`);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({
      code: 'YOUTH',
      description: 'Youth teams and more',
      version: '7',
    });
    request.flush(YOUTH);
    await harness.fixture.whenStable();
    expect(url()).toBe('/departments');
  });

  it('refuses empty and too long values at their fields', async () => {
    await open('/departments/new');

    await fill('12345678901', '');
    await save();

    expect(errors()).toEqual(['Code must be at most 10 characters.', 'Description is required.']);
    http.expectNone(() => true);
  });

  it('shows a duplicate code at the code field', async () => {
    await open('/departments/new');
    await fill('TREASURER', 'Money');
    await save();

    await refuse(409, { title: 'A department with this code already exists.', field: 'code' });

    expect(errors()).toEqual(['A department with this code already exists.']);
    expect(url()).toBe('/departments/new');
  });

  it('says when the department was changed by someone else', async () => {
    await edit();
    await save();

    const title = 'This department was changed by someone else. Reload it and try again.';
    await refuse(409, { title });

    expect(element.querySelector('[role=alert]')!.textContent).toBe(title);
    expect(url()).toBe('/departments/3');
  });

  it('says when the department does not exist and offers the way back', async () => {
    await open('/departments/99');

    await refuse(404, {});

    expect(element.textContent).toContain('The department was not found.');
    element.querySelector('a')!.click();
    await harness.fixture.whenStable();
    expect(url()).toBe('/departments');
  });

  it('cannot save a department that could not be loaded', async () => {
    await open('/departments/3');

    await refuse(500, {});

    expect(element.textContent).toContain('The department could not be loaded.');
    expect(saveButton().disabled).toBe(true);
  });

  it('returns to the list on Cancel without saving', async () => {
    await edit();
    await fill('OTHER', 'Other');

    [...element.querySelectorAll('button')]
      .find((button) => button.textContent!.trim() === 'Cancel')!
      .click();
    await harness.fixture.whenStable();

    expect(url()).toBe('/departments');
    http.expectNone(() => true);
  });
});
