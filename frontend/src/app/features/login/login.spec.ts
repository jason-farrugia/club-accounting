import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { Login } from './login';

describe('Login', () => {
  let fixture: ComponentFixture<Login>;
  let element: HTMLElement;
  let http: HttpTestingController;
  let navigate: ReturnType<typeof vi.fn>;

  beforeEach(async () => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
    navigate = vi.fn().mockResolvedValue(true);
    TestBed.inject(Router).navigateByUrl = navigate as Router['navigateByUrl'];
    fixture = TestBed.createComponent(Login);
    element = fixture.nativeElement;
    await fixture.whenStable();
  });

  afterEach(() => {
    http.verify();
    sessionStorage.clear();
  });

  const inputs = () => Array.from(element.querySelectorAll('input'));
  const button = () => element.querySelector('button')!;
  const errors = () =>
    Array.from(element.querySelectorAll('mat-error'), (e) => e.textContent!.trim());
  const alert = () => element.querySelector('[role="alert"]')?.textContent?.trim();

  async function fill(username: string, password: string): Promise<void> {
    [username, password].forEach((value, index) => {
      inputs()[index].value = value;
      inputs()[index].dispatchEvent(new Event('input'));
    });
    await fixture.whenStable();
  }

  // What the browser does when Enter is pressed in a field.
  async function submitForm(): Promise<void> {
    element.querySelector('form')!.dispatchEvent(new Event('submit'));
    await fixture.whenStable();
  }

  async function answer(status: number): Promise<void> {
    const request = http.expectOne('/api/auth/login');
    if (status === 0) {
      request.error(new ProgressEvent('error'));
    } else {
      request.flush(null, { status, statusText: 'Error' });
    }
    await fixture.whenStable();
  }

  it('starts with the texts of the design, empty fields, a masked password and no message', () => {
    expect(element.querySelector('h1')!.textContent).toBe('Club Accounting');
    expect(element.textContent).toContain('Sign in to continue');
    expect(Array.from(element.querySelectorAll('mat-label'), (l) => l.textContent)).toEqual([
      'Username',
      'Password',
    ]);
    expect(inputs().map((input) => input.value)).toEqual(['', '']);
    expect(inputs()[1].type).toBe('password');
    expect(button().textContent!.trim()).toBe('Sign in');
    expect(button().type).toBe('submit');
    expect(errors()).toEqual([]);
    expect(alert()).toBeUndefined();
  });

  it('shows both required messages and sends nothing when the fields are empty', async () => {
    await submitForm();

    expect(errors()).toEqual(['Username is required.', 'Password is required.']);
    http.expectNone('/api/auth/login');
  });

  it('treats a password of only spaces as empty', async () => {
    await fill('admin', '   ');
    await submitForm();

    expect(errors()).toEqual(['Password is required.']);
    http.expectNone('/api/auth/login');
  });

  it('signs in when the form is submitted and goes to /dashboard', async () => {
    await fill('Admin', 'pass');
    await submitForm();

    const request = http.expectOne('/api/auth/login');
    expect(request.request.body).toEqual({ username: 'Admin', password: 'pass' });
    request.flush({ accessToken: 'a', refreshToken: 'r', expiresIn: 60 });

    expect(navigate).toHaveBeenCalledWith('/dashboard');
  });

  it('sends the request when the button is pressed', async () => {
    await fill('admin', 'pass');
    button().click();

    await answer(500);
  });

  it('disables the button and sends no second request while one is running', async () => {
    await fill('admin', 'pass');
    await submitForm();
    expect(button().disabled).toBe(true);

    await submitForm();

    await answer(500); // expectOne fails if there are two requests
    expect(button().disabled).toBe(false);
  });

  it('shows the credentials message above the button on 403 and stores nothing', async () => {
    await fill('admin', 'wrong');
    await submitForm();
    await answer(403);

    expect(alert()).toBe('Invalid username or password.');
    expect(element.querySelector('[role="alert"]')!.nextElementSibling).toBe(button());
    expect(button().disabled).toBe(false);
    expect(sessionStorage.length).toBe(0);
    expect(navigate).not.toHaveBeenCalled();
  });

  for (const status of [0, 400, 500]) {
    it(`shows the general message on status ${status}`, async () => {
      await fill('admin', 'pass');
      await submitForm();
      await answer(status);

      expect(alert()).toBe('Sign in failed. Please try again.');
      expect(button().disabled).toBe(false);
      expect(sessionStorage.length).toBe(0);
    });
  }

  it('removes the old message when submitting again', async () => {
    await fill('admin', 'wrong');
    await submitForm();
    await answer(403);

    await submitForm();

    expect(alert()).toBeUndefined();
    await answer(500);
  });
});
