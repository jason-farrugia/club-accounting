import { Component, input, output } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

/** A message about a failed action, shown until dismissed. */
@Component({
  imports: [MatButtonModule, MatIconModule],
  selector: 'app-error-banner',
  styleUrl: './error-banner.css',
  templateUrl: './error-banner.html',
})
export class ErrorBanner {
  readonly message = input.required<string>();
  readonly dismissed = output<void>();
}
