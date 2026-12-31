import { Routes } from '@angular/router';

const userForm = () => import('./user-form').then((m) => m.UserForm);

export const usersRoutes: Routes = [
  { path: '', loadComponent: () => import('./user-list').then((m) => m.UserList) },
  { path: 'new', loadComponent: userForm },
  { path: ':id', loadComponent: userForm },
];
