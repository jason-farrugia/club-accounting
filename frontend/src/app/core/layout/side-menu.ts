import { Component, computed, inject, output } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { CurrentUser } from '../auth/current-user';

interface MenuEntry {
  label: string;
  path: string;
  icon: string;
  /** Who sees the entry; everyone when left out. */
  visibleTo?: (user: CurrentUser) => boolean;
}

const ENTRIES: MenuEntry[] = [
  { label: 'Dashboard', path: '/dashboard', icon: 'dashboard' },
  { label: 'Roles', path: '/roles', icon: 'roles', visibleTo: (user) => user.isAdmin() },
  { label: 'Users', path: '/users', icon: 'users', visibleTo: (user) => user.isAdmin() },
  {
    label: 'Departments',
    path: '/departments',
    icon: 'departments',
    visibleTo: (user) => user.isAdmin() || user.isDepartmentAccountant(),
  },
];

@Component({
  imports: [MatIconModule, RouterLink, RouterLinkActive],
  selector: 'app-side-menu',
  styleUrl: './side-menu.css',
  templateUrl: './side-menu.html',
})
export class SideMenu {
  private readonly currentUser = inject(CurrentUser);

  readonly chosen = output<void>();

  protected readonly entries = computed(() =>
    ENTRIES.filter((entry) => entry.visibleTo?.(this.currentUser) ?? true),
  );
}
