import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { storeSession } from '../../../testing/session';
import { Authentication } from '../../core/auth/authentication';
import { Dashboard } from './dashboard';

describe('Dashboard', () => {
  let fixture: ComponentFixture<Dashboard>;
  let element: HTMLElement;

  beforeEach(async () => {
    sessionStorage.clear();
    storeSession({ username: 'admin' });
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    fixture = TestBed.createComponent(Dashboard);
    element = fixture.nativeElement;
    await fixture.whenStable();
  });

  afterEach(() => sessionStorage.clear());

  it('shows the title, the Sign out button and the greeting, and nothing else', () => {
    expect(element.querySelector('h1')!.textContent).toBe('Hello, admin');
    expect(element.querySelector('button')!.textContent!.trim()).toBe('Sign out');
    expect(element.textContent!.replace(/\s+/g, ' ').trim()).toBe(
      'Club AccountingSign outHello, admin',
    );
  });

  it('signs out on Sign out without sending a request', () => {
    const signOut = vi.spyOn(TestBed.inject(Authentication), 'signOut').mockReturnValue(undefined);

    element.querySelector('button')!.click();

    expect(signOut).toHaveBeenCalledOnce();
    TestBed.inject(HttpTestingController).expectNone(() => true);
  });
});
