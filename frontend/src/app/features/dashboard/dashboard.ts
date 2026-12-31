import { Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatToolbarModule } from '@angular/material/toolbar';
import { Authentication } from '../../core/auth/authentication';

@Component({
  imports: [MatButtonModule, MatToolbarModule],
  selector: 'app-dashboard',
  styleUrl: './dashboard.css',
  templateUrl: './dashboard.html',
})
export class Dashboard {
  private readonly authentication = inject(Authentication);

  protected readonly username = this.authentication.session()?.username ?? '';

  protected signOut(): void {
    this.authentication.signOut();
  }
}
