import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { storeSession } from '../../../testing/session';
import { ME_URL } from './authentication-api';
import { CurrentUser } from './current-user';

describe('CurrentUser', () => {
  let currentUser: CurrentUser;
  let http: HttpTestingController;
  let answers: boolean[];

  beforeEach(() => {
    sessionStorage.clear();
    storeSession();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    currentUser = TestBed.inject(CurrentUser);
    http = TestBed.inject(HttpTestingController);
    answers = [];
  });

  afterEach(() => {
    http.verify();
    sessionStorage.clear();
  });

  const load = () => currentUser.load().subscribe(({ isAdmin }) => answers.push(isAdmin));
  const answer = (roles: string[]) =>
    http.expectOne(ME_URL).flush({ id: 7, username: 'admin', roles });

  it('asks once per token and shares a request in flight', () => {
    load();
    load();
    answer(['ADMIN']);
    load();

    expect(answers).toEqual([true, true, true]);
    expect(currentUser.isAdmin()).toBe(true);
  });

  it('asks again for a new token', () => {
    load();
    answer(['ADMIN']);
    storeSession({ accessToken: 'another-token' });

    load();

    expect(currentUser.isAdmin()).toBe(false);
    answer([]);
    expect(answers).toEqual([true, false]);
  });

  it('treats a failed load as not an administrator and does not keep it', () => {
    load();
    http.expectOne(ME_URL).flush(null, { status: 500, statusText: 'Server Error' });
    load();
    answer(['ADMIN']);

    expect(answers).toEqual([false, true]);
  });

  it('asks nothing without a session', () => {
    sessionStorage.clear();

    load();

    expect(answers).toEqual([false]);
  });

  it('keeps the id when the roles are forgotten', () => {
    load();
    answer(['ADMIN']);

    currentUser.forget();

    expect(currentUser.id()).toBe(7);
  });

  it('clears the id for a new token', () => {
    load();
    answer(['ADMIN']);
    storeSession({ accessToken: 'another-token' });

    load();

    expect(currentUser.id()).toBeNull();
    answer([]);
    expect(currentUser.id()).toBe(7);
  });

  for (const [roles, isAdmin, isDepartmentAccountant] of [
    [['ADMIN'], true, false],
    [['deptacc'], false, true],
    [['ADMIN', 'DEPTACC'], true, true],
    [['CHAIR'], false, false],
  ] as const) {
    it(`answers for the roles ${roles.join(' and ')}`, () => {
      load();
      answer([...roles]);

      expect(currentUser.isAdmin()).toBe(isAdmin);
      expect(currentUser.isDepartmentAccountant()).toBe(isDepartmentAccountant);
    });
  }

  it('gives no access when the roles cannot be loaded', () => {
    load();
    http.expectOne(ME_URL).flush(null, { status: 500, statusText: 'Server Error' });

    expect(currentUser.isAdmin()).toBe(false);
    expect(currentUser.isDepartmentAccountant()).toBe(false);
  });

  it('forgets the roles', () => {
    load();
    answer(['ADMIN']);

    currentUser.forget();

    expect(currentUser.isAdmin()).toBe(false);
    load();
    answer([]);
  });
});
