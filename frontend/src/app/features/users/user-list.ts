import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal, viewChild } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { filter, Observable, switchMap } from 'rxjs';
import { CurrentUser } from '../../core/auth/current-user';
import { UserPhoto } from '../../core/users/user-photo';
import { ConfirmDialog, ConfirmDialogData } from '../../shared/ui/confirm-dialog/confirm-dialog';
import { ErrorBanner } from '../../shared/ui/error-banner/error-banner';
import { ListCard } from '../../shared/ui/list-page/list-card';
import { ListCell } from '../../shared/ui/list-page/list-cell';
import { ListPage } from '../../shared/ui/list-page/list-page';
import { ListColumn, ListQuery, RowAction } from '../../shared/ui/list-page/list-types';
import { isAdminAccount, User } from './user';
import { UserApi } from './user-api';

/** Shown for a value a user does not have. */
const NONE = '–';
const REACTIVATE: RowAction = { label: 'Reactivate', icon: 'restore' };

@Component({
  imports: [ErrorBanner, ListCard, ListCell, ListPage, UserPhoto],
  selector: 'app-user-list',
  styleUrl: './user-list.css',
  templateUrl: './user-list.html',
})
export class UserList {
  private readonly api = inject(UserApi);
  private readonly currentUser = inject(CurrentUser);
  private readonly dialog = inject(MatDialog);
  private readonly list = viewChild.required<ListPage<User>>(ListPage);

  protected readonly actionError = signal('');
  protected readonly columns: ListColumn<User>[] = [
    { key: 'photo', label: 'Photo', value: () => '', sortable: false, compact: true },
    { key: 'username', label: 'Username', value: (user) => user.username },
    { key: 'firstName', label: 'First name', value: (user) => user.firstName ?? NONE },
    { key: 'lastName', label: 'Last name', value: (user) => user.lastName ?? NONE },
    { key: 'email', label: 'Email', value: (user) => user.email ?? NONE },
    { key: 'status', label: 'Status', value: (user) => (user.isActive ? 'Active' : 'Inactive') },
  ];
  protected readonly none = NONE;
  protected readonly load = (query: ListQuery) => this.api.list(query);
  protected readonly editLink = (user: User) => ['/users', user.id];
  protected readonly rowName = (user: User) => user.username;
  protected readonly canDelete = (user: User) =>
    user.isActive && !isAdminAccount(user) && user.id !== this.currentUser.id();
  protected readonly rowAction = (user: User) => (user.isActive ? null : REACTIVATE);

  protected fullName(user: User): string {
    return [user.firstName, user.lastName].filter(Boolean).join(' ') || NONE;
  }

  protected confirmDelete(user: User): void {
    const data: ConfirmDialogData = {
      title: 'Delete user?',
      message: `${user.username} will be deactivated and can no longer sign in. The record is kept and the user can be reactivated later.`,
      confirmLabel: 'Delete',
    };
    this.run(
      this.dialog
        .open(ConfirmDialog, { data, width: '420px' })
        .afterClosed()
        .pipe(
          filter((confirmed) => confirmed === true),
          switchMap(() => this.api.deactivate(user.id)),
        ),
      'The user could not be deleted.',
    );
  }

  protected reactivate(user: User): void {
    this.run(this.api.reactivate(user.id), 'The user could not be reactivated.');
  }

  private run(action: Observable<void>, failure: string): void {
    this.actionError.set('');
    action.subscribe({
      next: () => this.list().reload(),
      error: (error: unknown) => {
        this.actionError.set((error instanceof HttpErrorResponse && error.error?.title) || failure);
        // The list may be out of date.
        this.list().reload();
      },
    });
  }
}
