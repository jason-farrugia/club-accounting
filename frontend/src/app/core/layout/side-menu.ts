import { Component, computed, inject, output } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { CurrentUser } from '../auth/current-user';

interface MenuEntry {
  label: string;
  path: string;
  icon: string;
  adminOnly?: boolean;
}

const ENTRIES: MenuEntry[] = [
  { label: 'Dashboard', path: '/dashboard', icon: 'dashboard' },
  { label: 'Roles', path: '/roles', icon: 'roles', adminOnly: true },
  { label: 'Users', path: '/users', icon: 'users', adminOnly: true },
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
    ENTRIES.filter((entry) => !entry.adminOnly || this.currentUser.isAdmin()),
  );
}
