import { Location } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { AbstractControl, FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ADMIN_ROLE, CurrentUser, DEPARTMENT_ACCOUNTANT_ROLE } from '../../core/auth/current-user';
import { UserPhotoApi } from '../../core/users/user-photo-api';
import { FormPage } from '../../shared/ui/form-page/form-page';
import { applyServerErrors } from '../../shared/ui/form-page/server-errors';
import { maxLengthTrimmed, requiredTrimmed } from '../../shared/ui/form-page/validators';
import { ChipSelect } from './chip-select';
import { PhotoChange, UNCHANGED } from './photo-change';
import { PhotoPicker } from './photo-picker';
import {
  EMAIL_MAX_LENGTH,
  isAdminAccount,
  NAME_MAX_LENGTH,
  Option,
  User,
  USERNAME_MAX_LENGTH,
  UserInput,
} from './user';
import { UserApi } from './user-api';
import { emailAddress, passwordRule, userErrorMessage } from './user-validators';

/** Creates a user at /users/new and edits one at /users/:id. */
@Component({
  imports: [
    ChipSelect,
    FormPage,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    PhotoPicker,
    ReactiveFormsModule,
    RouterLink,
  ],
  selector: 'app-user-form',
  styleUrl: './user-form.css',
  templateUrl: './user-form.html',
})
export class UserForm {
  private readonly api = inject(UserApi);
  private readonly photos = inject(UserPhotoApi);
  private readonly currentUser = inject(CurrentUser);
  private readonly router = inject(Router);
  private readonly location = inject(Location);
  private readonly id = inject(ActivatedRoute).snapshot.paramMap.get('id');

  protected readonly form = inject(FormBuilder).nonNullable.group({
    username: ['', [requiredTrimmed, maxLengthTrimmed(USERNAME_MAX_LENGTH)]],
    firstName: ['', [requiredTrimmed, maxLengthTrimmed(NAME_MAX_LENGTH)]],
    lastName: ['', [requiredTrimmed, maxLengthTrimmed(NAME_MAX_LENGTH)]],
    email: ['', [requiredTrimmed, maxLengthTrimmed(EMAIL_MAX_LENGTH), emailAddress]],
    password: ['', this.id === null ? [requiredTrimmed, passwordRule] : [passwordRule]],
    roleIds: [[] as number[]],
    departmentIds: [[] as number[]],
  });
  /** The stored user: the one being edited, or the one just created whose photo failed. */
  protected readonly user = signal<User | null>(null);
  protected readonly roles = signal<Option[]>([]);
  protected readonly departments = signal<Option[]>([]);
  private readonly roleIds = toSignal(this.form.controls.roleIds.valueChanges, {
    initialValue: [] as number[],
  });
  protected readonly photo = signal<PhotoChange>(UNCHANGED);
  protected readonly photoError = signal('');
  protected readonly notFound = signal(false);
  protected readonly saving = signal(false);
  protected readonly error = signal('');
  protected readonly errorMessage = userErrorMessage;

  protected readonly isNew = computed(() => this.id === null && !this.user());
  protected readonly title = computed(() => (this.isNew() ? 'New user' : 'Edit user'));
  protected readonly adminAccount = computed(() => {
    const user = this.user();
    return !!user && isAdminAccount(user);
  });
  /** Whether DEPTACC is chosen, which is when departments are assigned. */
  protected readonly isAccountant = computed(() => {
    const ids = this.roleIds();
    return this.roles().some(
      (role) => role.code.toUpperCase() === DEPARTMENT_ACCOUNTANT_ROLE && ids.includes(role.id),
    );
  });
  /** The admin account and one's own account keep the ADMIN role. */
  protected readonly lockedRole = computed(() => {
    const own = !!this.user() && this.user()!.id === this.currentUser.id();
    return this.adminAccount() || own ? ADMIN_ROLE : null;
  });

  constructor() {
    // Added here, because it reads signals that are declared after the form.
    this.form.controls.departmentIds.addValidators((control: AbstractControl<number[]>) =>
      this.isAccountant() && !control.value.length ? { required: true } : null,
    );
    this.form.controls.roleIds.valueChanges
      .pipe(takeUntilDestroyed())
      .subscribe(() => this.checkDepartments());
    this.api
      .roles()
      .pipe(takeUntilDestroyed())
      .subscribe({
        next: (roles) => {
          this.roles.set(roles);
          this.checkDepartments();
        },
        error: () => this.error.set('The roles could not be loaded.'),
      });
    this.api
      .departments()
      .pipe(takeUntilDestroyed())
      .subscribe({
        next: (departments) => this.departments.set(departments),
        error: () => this.error.set('The departments could not be loaded.'),
      });
    if (this.id !== null) {
      this.api
        .get(this.id)
        .pipe(takeUntilDestroyed())
        .subscribe({
          next: (user) => this.show(user),
          error: (error: unknown) => {
            if (error instanceof HttpErrorResponse && error.status === 404) {
              this.notFound.set(true);
            } else {
              this.error.set('The user could not be loaded.');
            }
          },
        });
    }
  }

  protected get loading(): boolean {
    return this.id !== null && !this.user();
  }

  protected save(): void {
    const user = this.user();

    this.error.set('');
    this.photoError.set('');
    this.saving.set(true);
    const request = user
      ? this.api.update(user.id, { ...this.input(), version: user.version })
      : this.api.create(this.input());
    request.subscribe({
      next: (saved) => this.savePhoto(saved),
      error: (error: unknown) => {
        this.saving.set(false);
        this.error.set(applyServerErrors(error, this.form));
      },
    });
  }

  protected close(): void {
    void this.router.navigateByUrl('/users');
  }

  private show(user: User): void {
    this.user.set(user);
    this.form.setValue({
      username: user.username,
      firstName: user.firstName ?? '',
      lastName: user.lastName ?? '',
      email: user.email ?? '',
      password: '',
      roleIds: user.roles.map((role) => role.id),
      departmentIds: user.departmentIds,
    });
  }

  private input(): UserInput {
    const value = this.form.getRawValue();
    return {
      username: value.username.trim(),
      firstName: value.firstName.trim(),
      lastName: value.lastName.trim(),
      email: value.email.trim(),
      // Not trimmed: spaces are part of a password.
      password: value.password.trim() ? value.password : undefined,
      roleIds: value.roleIds,
      // While the roles are unknown, the stored departments are sent back, so that none are lost.
      departmentIds: this.roles().length && !this.isAccountant() ? [] : value.departmentIds,
    };
  }

  private checkDepartments(): void {
    this.form.controls.departmentIds.updateValueAndValidity();
  }

  private savePhoto(saved: User): void {
    const change = this.photo();
    if (change.kind === 'unchanged') {
      this.close();
      return;
    }
    const request =
      change.kind === 'new' ? this.photos.put(saved.id, change.file) : this.photos.delete(saved.id);
    request.subscribe({
      next: () => this.close(),
      error: (error: unknown) => this.keepOpen(saved, error),
    });
  }

  /** The user is stored but the photo is not: stay, so that saving again updates that user. */
  private keepOpen(saved: User, error: unknown): void {
    this.saving.set(false);
    this.show(saved);
    this.form.controls.password.removeValidators(requiredTrimmed);
    this.form.controls.password.updateValueAndValidity();
    this.form.markAsUntouched();
    // Navigating would create the page anew and lose the chosen photo.
    this.location.replaceState(`/users/${saved.id}`);
    this.photoError.set(
      (error instanceof HttpErrorResponse && error.error?.errors?.photo?.[0]) ||
        'The photo could not be saved.',
    );
  }
}
