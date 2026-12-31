import { Component, computed, effect, input, model, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { UserPhoto } from '../../core/users/user-photo';
import { Avatar } from '../../shared/ui/avatar/avatar';
import { PhotoChange, UNCHANGED } from './photo-change';
import { PHOTO_MAX_BYTES, PHOTO_MESSAGE, PHOTO_TYPES } from './user';

/** Shows a user's photo and lets another be chosen or the photo removed. Nothing is sent here. */
@Component({
  imports: [Avatar, MatButtonModule, UserPhoto],
  selector: 'app-photo-picker',
  styleUrl: './photo-picker.css',
  templateUrl: './photo-picker.html',
})
export class PhotoPicker {
  /** Null for a user not yet created. */
  readonly userId = input.required<number | null>();
  readonly change = model<PhotoChange>(UNCHANGED);
  /** Why the photo could not be saved. */
  readonly error = input('');

  private readonly stored = signal(false);
  protected readonly invalid = signal('');
  protected readonly preview = signal<string | null>(null);
  protected readonly message = computed(() => this.invalid() || this.error());
  protected readonly removable = computed(
    () => this.change().kind === 'new' || (this.change().kind === 'unchanged' && this.stored()),
  );
  protected readonly accept = PHOTO_TYPES.join(',');

  constructor() {
    effect((onCleanup) => {
      const change = this.change();
      const url = change.kind === 'new' ? URL.createObjectURL(change.file) : null;
      this.preview.set(url);
      onCleanup(() => {
        if (url) {
          URL.revokeObjectURL(url);
        }
      });
    });
  }

  protected storedPresence(present: boolean): void {
    this.stored.set(present);
  }

  protected choose(input: HTMLInputElement): void {
    const file = input.files?.[0];
    // So that the same file can be chosen again.
    input.value = '';
    if (!file) {
      return;
    }
    if (!PHOTO_TYPES.includes(file.type) || file.size > PHOTO_MAX_BYTES) {
      this.invalid.set(PHOTO_MESSAGE);
      return;
    }
    this.invalid.set('');
    this.change.set({ kind: 'new', file });
  }

  protected remove(): void {
    this.invalid.set('');
    this.change.set(this.stored() ? { kind: 'removed' } : UNCHANGED);
  }
}
