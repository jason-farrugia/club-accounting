import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { Observable } from 'rxjs';
import { ListQuery, PagedResult } from '../../shared/ui/list-page/list-types';
import { Department, DepartmentInput } from './department';

export const DEPARTMENTS_URL = '/api/departments';

@Service()
export class DepartmentApi {
  private readonly http = inject(HttpClient);

  list({
    page,
    pageSize,
    search,
    sort,
    direction,
  }: ListQuery): Observable<PagedResult<Department>> {
    let params = new HttpParams({ fromObject: { page, pageSize, sort, direction } });
    if (search) {
      params = params.set('search', search);
    }
    return this.http.get<PagedResult<Department>>(DEPARTMENTS_URL, { params });
  }

  get(id: string): Observable<Department> {
    return this.http.get<Department>(url(id));
  }

  create(input: DepartmentInput): Observable<Department> {
    return this.http.post<Department>(DEPARTMENTS_URL, input);
  }

  update(id: number, input: DepartmentInput & { version: string }): Observable<Department> {
    return this.http.put<Department>(url(id), input);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(url(id));
  }
}

function url(id: number | string): string {
  return `${DEPARTMENTS_URL}/${encodeURIComponent(id)}`;
}
