import { Component, computed, inject, input, output, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { catchError, Observable, of, switchMap } from 'rxjs';
import { Avatar } from '../../shared/ui/avatar/avatar';
import { UserPhotoApi } from './user-photo-api';

/** The stored photo of a user, or the placeholder when there is none or it cannot be loaded. */
@Component({
  imports: [Avatar],
  selector: 'app-user-photo',
  templateUrl: './user-photo.html',
})
export class UserPhoto {
  private readonly api = inject(UserPhotoApi);

  readonly userId = input.required<number | null>();
  readonly size = input(40);
  /** Whether a photo is shown, told after each load. */
  readonly presence = output<boolean>();

  protected readonly url = signal<string | null>(null);

  private readonly wanted = computed(() => ({ id: this.userId(), revision: this.api.revision() }));

  constructor() {
    toObservable(this.wanted)
      .pipe(
        switchMap(({ id }) => (id === null ? of(null) : this.objectUrl(id))),
        takeUntilDestroyed(),
      )
      .subscribe((url) => {
        this.url.set(url);
        this.presence.emit(url !== null);
      });
  }

  protected discard(): void {
    this.url.set(null);
    this.presence.emit(false);
  }

  /** An object URL of the photo, released when it is replaced or the component goes. */
  private objectUrl(userId: number): Observable<string | null> {
    return this.api.get(userId).pipe(
      switchMap(
        (photo) =>
          new Observable<string>((subscriber) => {
            const url = URL.createObjectURL(photo);
            subscriber.next(url);
            // Not completed, so that switchMap keeps the URL until the next one is wanted.
            return () => URL.revokeObjectURL(url);
          }),
      ),
      catchError(() => of(null)),
    );
  }
}
