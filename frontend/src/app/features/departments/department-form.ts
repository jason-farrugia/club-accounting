import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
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
import { Department } from './department';
import { DepartmentApi } from './department-api';

/** Creates a department at /departments/new and edits one at /departments/:id. */
@Component({
  imports: [CodeDescriptionFields, FormPage, MatButtonModule, RouterLink],
  selector: 'app-department-form',
  styleUrl: './department-form.css',
  templateUrl: './department-form.html',
})
export class DepartmentForm {
  private readonly api = inject(DepartmentApi);
  private readonly router = inject(Router);
  private readonly id = inject(ActivatedRoute).snapshot.paramMap.get('id');

  protected readonly title = this.id === null ? 'New department' : 'Edit department';
  protected readonly form = inject(FormBuilder).group(codeDescriptionControls());
  /** The department being edited, once loaded. */
  protected readonly department = signal<Department | null>(null);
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
        next: (department) => {
          this.department.set(department);
          this.form.setValue({ code: department.code, description: department.description });
        },
        error: (error: unknown) => {
          if (error instanceof HttpErrorResponse && error.status === 404) {
            this.notFound.set(true);
          } else {
            this.error.set('The department could not be loaded.');
          }
        },
      });
  }

  protected get loading(): boolean {
    return this.id !== null && !this.department();
  }

  protected save(): void {
    const input = trimmedCodeDescription(this.form.getRawValue());
    const department = this.department();

    this.error.set('');
    this.saving.set(true);
    const request = department
      ? this.api.update(department.id, { ...input, version: department.version })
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
    void this.router.navigateByUrl('/departments');
  }
}
