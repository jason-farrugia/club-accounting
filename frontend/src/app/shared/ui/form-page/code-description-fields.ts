import { Component, input } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { errorMessage } from './error-message';

/** The Code and Description fields, for the content of `app-form-page`. */
@Component({
  imports: [MatFormFieldModule, MatInputModule, ReactiveFormsModule],
  selector: 'app-code-description-fields',
  styleUrl: './code-description-fields.css',
  templateUrl: './code-description-fields.html',
})
export class CodeDescriptionFields {
  readonly code = input.required<FormControl<string>>();
  readonly description = input.required<FormControl<string>>();
  /** The code is shown but cannot be changed, for the reason `lockedHint` gives. */
  readonly codeLocked = input(false);
  readonly lockedHint = input('');

  protected readonly errorMessage = errorMessage;
}
