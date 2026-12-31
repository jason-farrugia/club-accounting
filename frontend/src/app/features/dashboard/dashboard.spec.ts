import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { storeSession } from '../../../testing/session';
import { Dashboard } from './dashboard';

describe('Dashboard', () => {
  beforeEach(() => {
    sessionStorage.clear();
    storeSession({ username: 'admin' });
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
  });

  afterEach(() => sessionStorage.clear());

  it('shows the greeting and nothing else', async () => {
    const fixture = TestBed.createComponent(Dashboard);
    await fixture.whenStable();
    const element = fixture.nativeElement as HTMLElement;

    expect(element.querySelector('h1')!.textContent).toBe('Hello, admin');
    expect(element.textContent!.trim()).toBe('Hello, admin');
  });
});
