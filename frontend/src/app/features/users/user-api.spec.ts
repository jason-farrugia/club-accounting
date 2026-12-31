import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Option } from './user';
import { UserApi } from './user-api';

describe('UserApi', () => {
  let api: UserApi;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    api = TestBed.inject(UserApi);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  const INPUT = {
    username: 'u',
    firstName: 'f',
    lastName: 'l',
    email: 'a@b.org',
    roleIds: [1],
    departmentIds: [2],
  };

  function expectRequest(method: string, url: string, body: unknown = null): void {
    const request = http.expectOne(url);
    expect(request.request.method).toBe(method);
    expect(request.request.body).toEqual(body);
    request.flush({});
  }

  it('lists with the search only when there is one', () => {
    const query = { page: 2, pageSize: 25, sort: 'email', direction: 'desc' as const };

    api.list({ ...query, search: '' }).subscribe();
    api.list({ ...query, search: 'a b' }).subscribe();

    const url = '/api/users?page=2&pageSize=25&sort=email&direction=desc';
    expectRequest('GET', url);
    expectRequest('GET', `${url}&search=a%20b`);
  });

  it('gets, creates, updates, deactivates and reactivates', () => {
    api.get('3').subscribe();
    expectRequest('GET', '/api/users/3');
    api.create(INPUT).subscribe();
    expectRequest('POST', '/api/users', INPUT);
    api.update(3, { ...INPUT, version: '2' }).subscribe();
    expectRequest('PUT', '/api/users/3', { ...INPUT, version: '2' });
    api.deactivate(3).subscribe();
    expectRequest('POST', '/api/users/3/deactivate');
    api.reactivate(3).subscribe();
    expectRequest('POST', '/api/users/3/reactivate');
  });

  it('gets every page of roles', () => {
    const role = (id: number): Option => ({ id, code: `R${id}`, description: 'Role' });
    let roles: Option[] = [];

    api.roles().subscribe((found) => (roles = found));
    http.expectOne('/api/roles?page=1&pageSize=100').flush({ items: [role(1)], totalCount: 101 });
    http.expectOne('/api/roles?page=2&pageSize=100').flush({ items: [role(2)], totalCount: 101 });

    expect(roles).toEqual([role(1), role(2)]);
  });

  it('gets more than 100 departments, page by page', () => {
    const page = (from: number, count: number) =>
      Array.from({ length: count }, (_, i) => ({
        id: from + i,
        code: `D${from + i}`,
        description: 'Department',
      }));
    let found: Option[] = [];

    api.departments().subscribe((departments) => (found = departments));
    http
      .expectOne('/api/departments?page=1&pageSize=100')
      .flush({ items: page(1, 100), totalCount: 101 });
    http
      .expectOne('/api/departments?page=2&pageSize=100')
      .flush({ items: page(101, 1), totalCount: 101 });

    expect(found.map((department) => department.id)).toEqual(
      Array.from({ length: 101 }, (_, i) => i + 1),
    );
  });
});
