import { Routes } from '@angular/router';

const roleForm = () => import('./role-form').then((m) => m.RoleForm);

export const rolesRoutes: Routes = [
  { path: '', loadComponent: () => import('./role-list').then((m) => m.RoleList) },
  { path: 'new', loadComponent: roleForm },
  { path: ':id', loadComponent: roleForm },
];
