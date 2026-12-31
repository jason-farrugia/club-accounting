import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { stubObjectUrls } from '../../../testing/object-urls';
import { storeSession } from '../../../testing/session';
import { CurrentUser } from '../../core/auth/current-user';
import { provideAppIcons } from '../../shared/ui/icons/app-icons';
import { User } from './user';
import { ROLE_OPTIONS_URL, USERS_URL } from './user-api';
import { UserForm } from './user-form';

const ROLES = [
  { id: 1, code: 'ADMIN', description: 'Administrator' },
  { id: 2, code: 'AUDITOR', description: 'Reviews the accounts' },
  { id: 3, code: 'TREASURER', description: 'Looks after income and expenses' },
];

const JCARTER: User = {
  id: 5,
  username: 'jcarter',
  firstName: 'Jamie',
  lastName: 'Carter',
  email: 'jamie@example.com',
  isActive: true,
  roles: [{ id: 3, code: 'TREASURER' }],
  version: '7',
};

const PHOTO_MESSAGE = 'Choose a JPEG or PNG image of at most 2 MB.';

describe('UserForm', () => {
  let harness: RouterTestingHarness;
  let element: HTMLElement;
  let http: HttpTestingController;
  let urls: ReturnType<typeof stubObjectUrls>;

  async function open(url: string, signedInId = 9): Promise<void> {
    sessionStorage.clear();
    storeSession();
    TestBed.configureTestingModule({
      providers: [
        provideRouter([
          { path: 'users', children: [] },
          { path: 'users/new', component: UserForm },
          { path: 'users/:id', component: UserForm },
        ]),
        provideHttpClient(),
        provideHttpClientTesting(),
        provideAppIcons(),
      ],
    });
    http = TestBed.inject(HttpTestingController);
    TestBed.inject(CurrentUser).load().subscribe();
    http.expectOne('/api/auth/me').flush({ id: signedInId, username: 'me', roles: ['ADMIN'] });
    harness = await RouterTestingHarness.create(url);
    element = harness.fixture.nativeElement;
    http
      .expectOne((request) => request.url === ROLE_OPTIONS_URL)
      .flush({ items: ROLES, totalCount: ROLES.length });
    await harness.fixture.whenStable();
  }

  beforeEach(() => (urls = stubObjectUrls()));

  afterEach(() => {
    http.verify();
    urls.restore();
    sessionStorage.clear();
  });

  async function edit(user = JCARTER, hasPhoto = false, signedInId = 9): Promise<void> {
    await open(`/users/${user.id}`, signedInId);
    http.expectOne(`${USERS_URL}/${user.id}`).flush(user);
    await harness.fixture.whenStable();
    await answerPhoto(user.id, hasPhoto);
  }

  async function answerPhoto(id: number, found: boolean): Promise<void> {
    const request = http.expectOne(`/api/users/${id}/photo`);
    if (found) {
      request.flush(new Blob(['photo']));
    } else {
      request.flush(new Blob(), { status: 404, statusText: 'Not Found' });
    }
    await harness.fixture.whenStable();
  }

  const input = (label: string) =>
    [...element.querySelectorAll('mat-form-field')]
      .find((field) => field.querySelector('mat-label')!.textContent === label)!
      .querySelector('input')!;
  const errors = () => [...element.querySelectorAll('mat-error')].map((e) => e.textContent!.trim());
  const hints = () => [...element.querySelectorAll('mat-hint')].map((e) => e.textContent!.trim());
  const chips = () => [...element.querySelectorAll('.chip')].map((c) => c.textContent!.trim());
  const named = (name: string) => element.querySelector<HTMLElement>(`[aria-label="${name}"]`);
  const button = (name: string) =>
    [...element.querySelectorAll('button')].find((item) => item.textContent!.trim() === name);
  const alerts = () =>
    [...element.querySelectorAll('[role=alert]')].map((a) => a.textContent!.trim());
  const image = () => element.querySelector('app-photo-picker img')?.getAttribute('src') ?? null;
  const url = () => TestBed.inject(Router).url;

  async function click(target: Element | null | undefined): Promise<void> {
    (target as HTMLElement).click();
    await harness.fixture.whenStable();
  }

  async function type(label: string, value: string): Promise<void> {
    input(label).value = value;
    input(label).dispatchEvent(new Event('input'));
    await harness.fixture.whenStable();
  }

  async function fillNew(): Promise<void> {
    await type('Username', ' jcarter ');
    await type('First name', 'Jamie');
    await type('Last name', 'Carter');
    await type('Email address', 'jamie@example.com');
    await type('Password', 'Abcdef1!');
  }

  async function choose(file: File): Promise<void> {
    const picker = element.querySelector<HTMLInputElement>('input[type=file]')!;
    Object.defineProperty(picker, 'files', { value: [file], configurable: true });
    picker.dispatchEvent(new Event('change'));
    await harness.fixture.whenStable();
  }

  const png = () => new File(['photo'], 'me.png', { type: 'image/png' });
  const save = () => click(element.querySelector('button[type=submit]'));

  async function refuse(status: number, body: object): Promise<void> {
    http.expectOne(() => true).flush(body, { status, statusText: 'Refused' });
    await harness.fixture.whenStable();
  }

  async function openRoles(): Promise<HTMLElement[]> {
    await click(element.querySelector('.mat-mdc-select-trigger'));
    return [...document.querySelectorAll<HTMLElement>('mat-option')];
  }

  it('creates a user and returns to the list', async () => {
    await open('/users/new');
    expect(element.querySelector('h1')!.textContent).toBe('New user');
    expect(hints()).toEqual([]);
    expect(input('Password').type).toBe('password');

    await fillNew();
    await save();

    const request = http.expectOne(USERS_URL);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({
      username: 'jcarter',
      firstName: 'Jamie',
      lastName: 'Carter',
      email: 'jamie@example.com',
      password: 'Abcdef1!',
      roleIds: [],
    });
    request.flush(JCARTER);
    await harness.fixture.whenStable();
    expect(url()).toBe('/users');
  });

  it('updates with the version that was read, keeping the password when blank', async () => {
    await edit();
    expect(element.querySelector('h1')!.textContent).toBe('Edit user');
    expect(input('Password').value).toBe('');
    expect(hints()).toEqual(['Leave blank to keep the current password.']);

    await type('Password', '   ');
    await save();

    const request = http.expectOne(`${USERS_URL}/5`);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body.password).toBeUndefined();
    expect(request.request.body.version).toBe('7');
    expect(request.request.body.roleIds).toEqual([3]);
    request.flush(JCARTER);
    await harness.fixture.whenStable();
    expect(url()).toBe('/users');
  });

  it('shows each message and sends nothing while a field is invalid', async () => {
    await open('/users/new');

    await save();
    expect(errors()).toEqual([
      'Username is required.',
      'First name is required.',
      'Last name is required.',
      'Email address is required.',
      'Password is required.',
    ]);

    await type('Username', 'u'.repeat(257));
    await type('Last name', 'Taylor');
    await type('Email address', 'taylor@example');
    await type('Password', 'abcde');
    await save();

    expect(errors()).toEqual([
      'Username must be at most 256 characters.',
      'First name is required.',
      'Enter a valid email address.',
      'At least 8 characters with upper case, lower case, a digit and a symbol.',
    ]);
    http.expectNone(() => true);
  });

  for (const [field, message] of [
    ['username', 'A user with this username already exists.'],
    ['email', 'A user with this email address already exists.'],
  ]) {
    it(`shows a taken ${field} at its field and keeps the values`, async () => {
      await open('/users/new');
      await fillNew();
      await save();

      await refuse(409, { title: message, field });

      expect(errors()).toEqual([message]);
      expect(input('Email address').value).toBe('jamie@example.com');
      expect(url()).toBe('/users/new');
    });
  }

  it('says when the user was changed by someone else', async () => {
    await edit();
    await save();

    const title = 'This user was changed by someone else. Reload it and try again.';
    await refuse(409, { title });

    expect(alerts()).toEqual([title]);
    expect(url()).toBe('/users/5');
  });

  it('says when the user does not exist and offers the way back', async () => {
    await open('/users/99');

    await refuse(404, {});

    expect(element.textContent).toContain('The user was not found.');
    await click(element.querySelector('a'));
    expect(url()).toBe('/users');
  });

  it('offers every role and saves the chips that remain', async () => {
    await edit();
    expect(chips()).toEqual(['TREASURER']);

    const options = await openRoles();
    expect(
      options.map((option) =>
        ['.code', '.description'].map((part) => option.querySelector(part)!.textContent),
      ),
    ).toEqual(ROLES.map((role) => [role.code, role.description]));
    await click(options[1]);
    expect(chips()).toEqual(['AUDITOR', 'TREASURER']);
    await click(named('Remove TREASURER'));
    expect(chips()).toEqual(['AUDITOR']);
    await save();

    const request = http.expectOne(`${USERS_URL}/5`);
    expect(request.request.body.roleIds).toEqual([2]);
    request.flush(JCARTER);
  });

  it('keeps the username and the ADMIN role of admin', async () => {
    await edit({
      ...JCARTER,
      id: 1,
      username: 'admin',
      roles: [
        { id: 1, code: 'ADMIN' },
        { id: 2, code: 'AUDITOR' },
      ],
    });

    expect(input('Username').readOnly).toBe(true);
    expect(hints()).toContain('The username of the admin account cannot be changed.');
    expect(hints()).toContain('The admin account always has the ADMIN role.');
    expect(named('Remove ADMIN')).toBeNull();
    expect(named('Remove AUDITOR')).not.toBeNull();
    const options = await openRoles();
    expect(options[0].getAttribute('aria-disabled')).toBe('true');
    expect(options[1].getAttribute('aria-disabled')).toBe('false');
  });

  it('keeps the own ADMIN role, also after a rename, without a hint', async () => {
    await edit({ ...JCARTER, roles: [{ id: 1, code: 'ADMIN' }] }, false, JCARTER.id);

    await type('Username', 'renamed');

    expect(input('Username').readOnly).toBe(false);
    expect(named('Remove ADMIN')).toBeNull();
    expect(hints()).toEqual(['Leave blank to keep the current password.']);
  });

  it('only previews a chosen photo until Save, and Cancel sends nothing', async () => {
    await edit(JCARTER, true);
    expect(image()).toBe('blob:test/1');

    await choose(png());
    expect(image()).toBe('blob:test/2');
    await click(button('Remove photo'));
    expect(image()).toBeNull();
    expect(button('Remove photo')).toBeUndefined();
    await click(button('Cancel'));

    http.expectNone(() => true);
    expect(url()).toBe('/users');
  });

  for (const [name, file] of [
    ['type', new File(['text'], 'notes.txt', { type: 'text/plain' })],
    ['size', new File([new Uint8Array(2 * 1024 * 1024 + 1)], 'big.png', { type: 'image/png' })],
  ] as const) {
    it(`refuses a file of the wrong ${name} and keeps the preview`, async () => {
      await edit(JCARTER, true);

      await choose(file);

      expect(alerts()).toEqual([PHOTO_MESSAGE]);
      expect(image()).toBe('blob:test/1');
    });
  }

  it('removes the stored photo on Save', async () => {
    await edit(JCARTER, true);
    await click(button('Remove photo'));
    await save();

    http.expectOne(`${USERS_URL}/5`).flush(JCARTER);
    const request = http.expectOne('/api/users/5/photo');
    expect(request.request.method).toBe('DELETE');
    request.flush(null);
    await harness.fixture.whenStable();

    expect(url()).toBe('/users');
  });

  it('stays on the created user when the upload fails, so that Save retries it', async () => {
    await open('/users/new');
    await fillNew();
    const file = png();
    await choose(file);
    await save();

    http.expectOne(USERS_URL).flush(JCARTER);
    await refuse(400, { errors: { photo: [PHOTO_MESSAGE] } });

    expect(element.querySelector('h1')!.textContent).toBe('Edit user');
    expect(alerts()).toEqual([PHOTO_MESSAGE]);
    expect(image()).not.toBeNull();
    expect(input('Password').value).toBe('');
    await save();

    const update = http.expectOne(`${USERS_URL}/5`);
    expect([update.request.method, update.request.body.version]).toEqual(['PUT', '7']);
    update.flush({ ...JCARTER, version: '8' });
    const upload = http.expectOne('/api/users/5/photo');
    expect([upload.request.method, upload.request.body]).toEqual(['PUT', file]);
    upload.flush(null);
    await harness.fixture.whenStable();
    expect(url()).toBe('/users');
  });
});
