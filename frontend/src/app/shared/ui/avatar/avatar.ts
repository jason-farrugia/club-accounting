import { Component, input, output } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';

/** A round picture, or a person icon where there is none. */
@Component({
  host: { '[style.--app-avatar-size.px]': 'size()' },
  imports: [MatIconModule],
  selector: 'app-avatar',
  styleUrl: './avatar.css',
  templateUrl: './avatar.html',
})
export class Avatar {
  readonly src = input<string | null>(null);
  /** The diameter in pixels. */
  readonly size = input(40);
  /** The picture could not be displayed. */
  readonly failed = output<void>();
}
