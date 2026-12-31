import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import {
  codeDescriptionControls,
  trimmedCodeDescription,
} from '../../shared/ui/form-page/code-description';
import { CodeDescriptionFields } from '../../shared/ui/form-page/code-description-fields';
import { FormPage } from '../../shared/ui/form-page/form-page';
import { applyServerErrors } from '../../shared/ui/form-page/server-errors';
import { isSystemRole, Role } from './role';
import { RoleApi } from './role-api';

/** Creates a role at /roles/new and edits one at /roles/:id. */
@Component({
  imports: [CodeDescriptionFields, FormPage, MatButtonModule, RouterLink],
  selector: 'app-role-form',
  styleUrl: './role-form.css',
  templateUrl: './role-form.html',
})
export class RoleForm {
  private readonly api = inject(RoleApi);
  private readonly router = inject(Router);
  private readonly id = inject(ActivatedRoute).snapshot.paramMap.get('id');

  protected readonly title = this.id === null ? 'New role' : 'Edit role';
  protected readonly form = inject(FormBuilder).group(codeDescriptionControls());
  /** The role being edited, once loaded. */
  protected readonly role = signal<Role | null>(null);
  protected readonly codeLocked = computed(() => {
    const role = this.role();
    return !!role && isSystemRole(role);
  });
  protected readonly lockedHint = computed(
    () => `The code of the ${this.role()?.code.toUpperCase()} role cannot be changed.`,
  );
  protected readonly notFound = signal(false);
  protected readonly saving = signal(false);
  protected readonly error = signal('');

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
    const input = trimmedCodeDescription(this.form.getRawValue());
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
