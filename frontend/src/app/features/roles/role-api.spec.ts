import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { RoleApi } from './role-api';

describe('RoleApi', () => {
  let api: RoleApi;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    api = TestBed.inject(RoleApi);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  function sent() {
    const { request } = http.expectOne(() => true);
    return [request.method, request.urlWithParams, request.body];
  }

  it('lists with the query as parameters', () => {
    api
      .list({ page: 2, pageSize: 25, search: 'a&b', sort: 'description', direction: 'desc' })
      .subscribe();

    expect(sent()).toEqual([
      'GET',
      '/api/roles?page=2&pageSize=25&sort=description&direction=desc&search=a%26b',
      null,
    ]);
  });

  it('leaves out an empty search', () => {
    api.list({ page: 1, pageSize: 10, search: '', sort: 'code', direction: 'asc' }).subscribe();

    expect(sent()[1]).toBe('/api/roles?page=1&pageSize=10&sort=code&direction=asc');
  });

  it('gets, creates, updates and deletes a role', () => {
    const input = { code: 'CHAIR', description: 'Chair' };

    api.get('3').subscribe();
    expect(sent()).toEqual(['GET', '/api/roles/3', null]);
    api.create(input).subscribe();
    expect(sent()).toEqual(['POST', '/api/roles', input]);
    api.update(3, { ...input, version: '7' }).subscribe();
    expect(sent()).toEqual(['PUT', '/api/roles/3', { ...input, version: '7' }]);
    api.delete(3).subscribe();
    expect(sent()).toEqual(['DELETE', '/api/roles/3', null]);
  });
});
