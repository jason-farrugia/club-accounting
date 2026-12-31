import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal, viewChild } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { filter, switchMap } from 'rxjs';
import { CurrentUser } from '../../core/auth/current-user';
import { ConfirmDialog, ConfirmDialogData } from '../../shared/ui/confirm-dialog/confirm-dialog';
import { ErrorBanner } from '../../shared/ui/error-banner/error-banner';
import { ListPage } from '../../shared/ui/list-page/list-page';
import { ListColumn, ListQuery } from '../../shared/ui/list-page/list-types';
import { Department } from './department';
import { DepartmentApi } from './department-api';

/** The departments the user may see; only an administrator can change them. */
@Component({
  imports: [ErrorBanner, ListPage],
  selector: 'app-department-list',
  templateUrl: './department-list.html',
})
export class DepartmentList {
  private readonly api = inject(DepartmentApi);
  private readonly dialog = inject(MatDialog);
  private readonly currentUser = inject(CurrentUser);
  private readonly list = viewChild.required<ListPage<Department>>(ListPage);

  protected readonly readOnly = computed(() => !this.currentUser.isAdmin());
  protected readonly deleteError = signal('');
  protected readonly columns: ListColumn<Department>[] = [
    { key: 'code', label: 'Code', value: (department) => department.code },
    { key: 'description', label: 'Description', value: (department) => department.description },
  ];
  protected readonly load = (query: ListQuery) => this.api.list(query);
  protected readonly editLink = (department: Department) => ['/departments', department.id];
  protected readonly rowName = (department: Department) => department.code;

  protected confirmDelete(department: Department): void {
    this.deleteError.set('');
    const data: ConfirmDialogData = {
      title: 'Delete department?',
      message: `The department ${department.code} will be permanently deleted.`,
      confirmLabel: 'Delete',
    };
    this.dialog
      .open(ConfirmDialog, { data, width: '420px' })
      .afterClosed()
      .pipe(
        filter((confirmed) => confirmed === true),
        switchMap(() => this.api.delete(department.id)),
      )
      .subscribe({
        next: () => this.list().reload(),
        error: (error: unknown) => {
          this.deleteError.set(
            (error instanceof HttpErrorResponse && error.error?.title) ||
              'The department could not be deleted.',
          );
          // The list may be out of date, for example when the department is already gone.
          this.list().reload();
        },
      });
  }
}
