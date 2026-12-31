import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { EMPTY, expand, map, Observable, reduce } from 'rxjs';
import { ListQuery, PagedResult } from '../../shared/ui/list-page/list-types';
import { Option, User, UserInput } from './user';

export const USERS_URL = '/api/users';
export const ROLE_OPTIONS_URL = '/api/roles';
export const DEPARTMENT_OPTIONS_URL = '/api/departments';

/** The most the server gives at once. */
const OPTION_PAGE_SIZE = 100;

@Service()
export class UserApi {
  private readonly http = inject(HttpClient);

  list({ page, pageSize, search, sort, direction }: ListQuery): Observable<PagedResult<User>> {
    let params = new HttpParams({ fromObject: { page, pageSize, sort, direction } });
    if (search) {
      params = params.set('search', search);
    }
    return this.http.get<PagedResult<User>>(USERS_URL, { params });
  }

  get(id: string): Observable<User> {
    return this.http.get<User>(url(id));
  }

  create(input: UserInput): Observable<User> {
    return this.http.post<User>(USERS_URL, input);
  }

  update(id: number, input: UserInput & { version: string }): Observable<User> {
    return this.http.put<User>(url(id), input);
  }

  deactivate(id: number): Observable<void> {
    return this.http.post<void>(`${url(id)}/deactivate`, null);
  }

  reactivate(id: number): Observable<void> {
    return this.http.post<void>(`${url(id)}/reactivate`, null);
  }

  /** Every role, by code, however many pages that takes. */
  roles(): Observable<Option[]> {
    return this.allOptions(ROLE_OPTIONS_URL);
  }

  /** Every department, by code, however many pages that takes. */
  departments(): Observable<Option[]> {
    return this.allOptions(DEPARTMENT_OPTIONS_URL);
  }

  private allOptions(optionsUrl: string): Observable<Option[]> {
    const fetch = (page: number) =>
      this.http
        .get<PagedResult<Option>>(optionsUrl, {
          params: { page, pageSize: OPTION_PAGE_SIZE },
        })
        .pipe(map((result) => ({ ...result, page })));

    return fetch(1).pipe(
      expand(({ page, totalCount }) =>
        page * OPTION_PAGE_SIZE < totalCount ? fetch(page + 1) : EMPTY,
      ),
      reduce((all: Option[], { items }) => all.concat(items), []),
    );
  }
}

function url(id: number | string): string {
  return `${USERS_URL}/${encodeURIComponent(id)}`;
}
