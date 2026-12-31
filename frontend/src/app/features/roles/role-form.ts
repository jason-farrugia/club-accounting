import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ADMIN_ROLE } from '../../core/auth/current-user';
import { errorMessage } from '../../shared/ui/form-page/error-message';
import { FormPage } from '../../shared/ui/form-page/form-page';
import { applyServerErrors } from '../../shared/ui/form-page/server-errors';
import { maxLengthTrimmed, requiredTrimmed } from '../../shared/ui/form-page/validators';
import { CODE_MAX_LENGTH, DESCRIPTION_MAX_LENGTH, Role } from './role';
import { RoleApi } from './role-api';

/** Creates a role at /roles/new and edits one at /roles/:id. */
@Component({
  imports: [
    FormPage,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    ReactiveFormsModule,
    RouterLink,
  ],
  selector: 'app-role-form',
  styleUrl: './role-form.css',
  templateUrl: './role-form.html',
})
export class RoleForm {
  private readonly api = inject(RoleApi);
  private readonly router = inject(Router);
  private readonly id = inject(ActivatedRoute).snapshot.paramMap.get('id');

  protected readonly title = this.id === null ? 'New role' : 'Edit role';
  protected readonly form = inject(FormBuilder).nonNullable.group({
    code: ['', [requiredTrimmed, maxLengthTrimmed(CODE_MAX_LENGTH)]],
    description: ['', [requiredTrimmed, maxLengthTrimmed(DESCRIPTION_MAX_LENGTH)]],
  });
  /** The role being edited, once loaded. */
  protected readonly role = signal<Role | null>(null);
  protected readonly codeLocked = signal(false);
  protected readonly notFound = signal(false);
  protected readonly saving = signal(false);
  protected readonly error = signal('');
  protected readonly errorMessage = errorMessage;

  constructor() {
    if (this.id === null) {
      return;
    }
    this.api
      .get(this.id)
      .pipe(takeUntilDestroyed())
      .subscribe({
        next: (role) => {
          this.role.set(role);
          this.codeLocked.set(role.code.toUpperCase() === ADMIN_ROLE);
          this.form.setValue({ code: role.code, description: role.description });
        },
        error: (error: unknown) => {
          if (error instanceof HttpErrorResponse && error.status === 404) {
            this.notFound.set(true);
          } else {
            this.error.set('The role could not be loaded.');
          }
        },
      });
  }

  protected get loading(): boolean {
    return this.id !== null && !this.role();
  }

  protected save(): void {
    const value = this.form.getRawValue();
    const input = { code: value.code.trim(), description: value.description.trim() };
    const role = this.role();

    this.error.set('');
    this.saving.set(true);
    const request = role
      ? this.api.update(role.id, { ...input, version: role.version })
      : this.api.create(input);
    request.subscribe({
      next: () => this.close(),
      error: (error: unknown) => {
        this.saving.set(false);
        this.error.set(applyServerErrors(error, this.form));
      },
    });
  }

  protected close(): void {
    void this.router.navigateByUrl('/roles');
  }
}
