import { Component, inject, linkedSignal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { RouterOutlet } from '@angular/router';
import { injectIsPhone } from '../../shared/ui/phone';
import { Authentication } from '../auth/authentication';
import { CurrentUser } from '../auth/current-user';
import { UserPhoto } from '../users/user-photo';
import { SideMenu } from './side-menu';

/** The top bar and side menu around every signed-in page. */
@Component({
  imports: [
    MatButtonModule,
    MatIconModule,
    MatSidenavModule,
    MatToolbarModule,
    RouterOutlet,
    SideMenu,
    UserPhoto,
  ],
  selector: 'app-signed-in-layout',
  styleUrl: './signed-in-layout.css',
  templateUrl: './signed-in-layout.html',
})
export class SignedInLayout {
  private readonly authentication = inject(Authentication);
  private readonly currentUser = inject(CurrentUser);

  protected readonly isPhone = injectIsPhone();
  /** Closed again whenever the screen changes between phone and wider. */
  protected readonly menuOpen = linkedSignal({ source: this.isPhone, computation: () => false });

  protected readonly userId = this.currentUser.id;

  constructor() {
    this.currentUser.load().pipe(takeUntilDestroyed()).subscribe();
  }

  protected signOut(): void {
    this.authentication.signOut();
  }
}
