import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal, viewChild } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { filter, switchMap } from 'rxjs';
import { ADMIN_ROLE } from '../../core/auth/current-user';
import { ConfirmDialog, ConfirmDialogData } from '../../shared/ui/confirm-dialog/confirm-dialog';
import { ErrorBanner } from '../../shared/ui/error-banner/error-banner';
import { ListPage } from '../../shared/ui/list-page/list-page';
import { ListColumn, ListQuery } from '../../shared/ui/list-page/list-types';
import { Role } from './role';
import { RoleApi } from './role-api';

@Component({
  imports: [ErrorBanner, ListPage],
  selector: 'app-role-list',
  templateUrl: './role-list.html',
})
export class RoleList {
  private readonly api = inject(RoleApi);
  private readonly dialog = inject(MatDialog);
  private readonly list = viewChild.required<ListPage<Role>>(ListPage);

  protected readonly deleteError = signal('');
  protected readonly columns: ListColumn<Role>[] = [
    { key: 'code', label: 'Code', value: (role) => role.code },
    { key: 'description', label: 'Description', value: (role) => role.description },
  ];
  protected readonly load = (query: ListQuery) => this.api.list(query);
  protected readonly editLink = (role: Role) => ['/roles', role.id];
  protected readonly rowName = (role: Role) => role.code;
  protected readonly canDelete = (role: Role) => role.code.toUpperCase() !== ADMIN_ROLE;

  protected confirmDelete(role: Role): void {
    this.deleteError.set('');
    const data: ConfirmDialogData = {
      title: 'Delete role?',
      message: `The role ${role.code} will be permanently deleted.`,
      confirmLabel: 'Delete',
    };
    this.dialog
      .open(ConfirmDialog, { data, width: '420px' })
      .afterClosed()
      .pipe(
        filter((confirmed) => confirmed === true),
        switchMap(() => this.api.delete(role.id)),
      )
      .subscribe({
        next: () => this.list().reload(),
        error: (error: unknown) => {
          this.deleteError.set(
            (error instanceof HttpErrorResponse && error.error?.title) ||
              'The role could not be deleted.',
          );
          // The list may be out of date, for example when the role is already gone.
          this.list().reload();
        },
      });
  }
}
