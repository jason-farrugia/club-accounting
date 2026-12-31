import { Routes } from '@angular/router';
import { adminGuard } from './core/auth/admin-guard';
import { departmentGuard } from './core/auth/department-guard';
import { guestGuard } from './core/auth/guest-guard';
import { sessionGuard } from './core/auth/session-guard';

export const routes: Routes = [
  {
    path: 'login',
    canActivate: [guestGuard],
    loadComponent: () => import('./features/login/login').then((m) => m.Login),
  },
  { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
  {
    // The signed-in area. The guard runs again when moving between its pages.
    path: '',
    canActivate: [sessionGuard],
    canActivateChild: [sessionGuard],
    loadComponent: () => import('./core/layout/signed-in-layout').then((m) => m.SignedInLayout),
    children: [
      {
        path: 'dashboard',
        loadComponent: () => import('./features/dashboard/dashboard').then((m) => m.Dashboard),
      },
      {
        path: 'roles',
        canActivate: [adminGuard],
        loadChildren: () => import('./features/roles/roles.routes').then((m) => m.rolesRoutes),
      },
      {
        path: 'users',
        canActivate: [adminGuard],
        loadChildren: () => import('./features/users/users.routes').then((m) => m.usersRoutes),
      },
      {
        path: 'departments',
        canActivate: [departmentGuard],
        loadChildren: () =>
          import('./features/departments/departments.routes').then((m) => m.departmentsRoutes),
      },
    ],
  },
  { path: '**', redirectTo: 'dashboard' },
];
