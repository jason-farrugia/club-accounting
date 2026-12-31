import { Routes } from '@angular/router';
import { adminGuard } from '../../core/auth/admin-guard';

const departmentForm = () => import('./department-form').then((m) => m.DepartmentForm);

export const departmentsRoutes: Routes = [
  { path: '', loadComponent: () => import('./department-list').then((m) => m.DepartmentList) },
  { path: 'new', canActivate: [adminGuard], loadComponent: departmentForm },
  { path: ':id', canActivate: [adminGuard], loadComponent: departmentForm },
];
