import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { DepartmentApi } from './department-api';

describe('DepartmentApi', () => {
  let api: DepartmentApi;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    api = TestBed.inject(DepartmentApi);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  function expectRequest(method: string, url: string, body: unknown = null): void {
    const request = http.expectOne(url);
    expect(request.request.method).toBe(method);
    expect(request.request.body).toEqual(body);
    request.flush({});
  }

  it('lists with the search only when there is one', () => {
    const query = { page: 2, pageSize: 25, sort: 'code', direction: 'desc' as const };

    api.list({ ...query, search: '' }).subscribe();
    api.list({ ...query, search: 'a b' }).subscribe();

    const url = '/api/departments?page=2&pageSize=25&sort=code&direction=desc';
    expectRequest('GET', url);
    expectRequest('GET', `${url}&search=a%20b`);
  });

  it('gets, creates, updates and deletes', () => {
    const input = { code: 'A', description: 'B' };

    api.get('3').subscribe();
    expectRequest('GET', '/api/departments/3');
    api.create(input).subscribe();
    expectRequest('POST', '/api/departments', input);
    api.update(3, { ...input, version: '2' }).subscribe();
    expectRequest('PUT', '/api/departments/3', { ...input, version: '2' });
    api.delete(3).subscribe();
    expectRequest('DELETE', '/api/departments/3');
  });
});
