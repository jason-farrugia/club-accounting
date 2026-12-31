import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { storeSession } from '../../../testing/session';
import { ME_URL } from './authentication-api';
import { CurrentUser } from './current-user';
import { forbiddenInterceptor } from './forbidden-interceptor';

describe('forbiddenInterceptor', () => {
  const forbidden = { status: 403, statusText: 'Forbidden' };

  function send(url: string) {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([forbiddenInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    const forget = vi.spyOn(TestBed.inject(CurrentUser), 'forget');
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigateByUrl').mockResolvedValue(true);
    const failed = vi.fn();
    TestBed.inject(HttpClient).get(url).subscribe({ error: failed });
    TestBed.inject(HttpTestingController).expectOne(url).flush(null, forbidden);
    expect(failed).toHaveBeenCalledOnce();
    return { forget, navigate };
  }

  beforeEach(() => {
    sessionStorage.clear();
    storeSession();
  });

  afterEach(() => sessionStorage.clear());

  it('drops the roles and goes to the dashboard on a 403', () => {
    const { forget, navigate } = send('/api/roles');

    expect(forget).toHaveBeenCalledOnce();
    expect(navigate).toHaveBeenCalledWith('/dashboard');
  });

  it('loads the roles again, so that the flags match them', () => {
    send('/api/roles');

    TestBed.inject(HttpTestingController)
      .expectOne(ME_URL)
      .flush({ id: 1, username: 'u', roles: ['DEPTACC'] });

    const currentUser = TestBed.inject(CurrentUser);
    expect(currentUser.isAdmin()).toBe(false);
    expect(currentUser.isDepartmentAccountant()).toBe(true);
  });

  for (const url of ['/api/auth/login', 'https://example.com/api/roles']) {
    it(`ignores a 403 from ${url}`, () => {
      const { forget, navigate } = send(url);

      expect(forget).not.toHaveBeenCalled();
      expect(navigate).not.toHaveBeenCalled();
    });
  }
});
