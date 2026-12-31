import { Component, inject } from '@angular/core';
import { Authentication } from '../../core/auth/authentication';

@Component({
  selector: 'app-dashboard',
  styleUrl: './dashboard.css',
  templateUrl: './dashboard.html',
})
export class Dashboard {
  protected readonly username = inject(Authentication).session()?.username ?? '';
}
