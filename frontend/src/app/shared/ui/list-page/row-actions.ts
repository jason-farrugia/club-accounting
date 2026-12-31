import { Component, input, output } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { RouterLink } from '@angular/router';

/** The edit and delete icons of one row or card. */
@Component({
  imports: [MatButtonModule, MatIconModule, RouterLink],
  selector: 'app-row-actions',
  styleUrl: './row-actions.css',
  templateUrl: './row-actions.html',
})
export class RowActions {
  readonly editLink = input.required<string | unknown[]>();
  /** Names the record in the accessible names of the actions. */
  readonly name = input.required<string>();
  readonly deletable = input.required<boolean>();
  readonly deleteChosen = output<void>();
}
