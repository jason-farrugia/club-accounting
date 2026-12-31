import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { Observable } from 'rxjs';
import { ListQuery, PagedResult } from '../../shared/ui/list-page/list-types';
import { Role, RoleInput } from './role';

export const ROLES_URL = '/api/roles';

@Service()
export class RoleApi {
  private readonly http = inject(HttpClient);

  list({ page, pageSize, search, sort, direction }: ListQuery): Observable<PagedResult<Role>> {
    let params = new HttpParams({ fromObject: { page, pageSize, sort, direction } });
    if (search) {
      params = params.set('search', search);
    }
    return this.http.get<PagedResult<Role>>(ROLES_URL, { params });
  }

  get(id: string): Observable<Role> {
    return this.http.get<Role>(url(id));
  }

  create(input: RoleInput): Observable<Role> {
    return this.http.post<Role>(ROLES_URL, input);
  }

  update(id: number, input: RoleInput & { version: string }): Observable<Role> {
    return this.http.put<Role>(url(id), input);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(url(id));
  }
}

function url(id: number | string): string {
  return `${ROLES_URL}/${encodeURIComponent(id)}`;
}
