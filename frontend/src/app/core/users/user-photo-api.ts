import { HttpClient } from '@angular/common/http';
import { inject, Service, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';

export function userPhotoUrl(userId: number): string {
  return `/api/users/${userId}/photo`;
}

/** Photos travel through HttpClient, because an `<img src>` would send no access token. */
@Service()
export class UserPhotoApi {
  private readonly http = inject(HttpClient);
  private readonly changes = signal(0);

  /** Counts the changes made here, so that photos on screen are loaded again. */
  readonly revision = this.changes.asReadonly();

  get(userId: number): Observable<Blob> {
    return this.http.get(userPhotoUrl(userId), { responseType: 'blob' });
  }

  put(userId: number, photo: Blob): Observable<void> {
    return this.http.put<void>(userPhotoUrl(userId), photo).pipe(tap(() => this.changed()));
  }

  delete(userId: number): Observable<void> {
    return this.http.delete<void>(userPhotoUrl(userId)).pipe(tap(() => this.changed()));
  }

  private changed(): void {
    this.changes.update((count) => count + 1);
  }
}
