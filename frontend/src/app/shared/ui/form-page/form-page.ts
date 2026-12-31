import { Component, input, output } from '@angular/core';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';

/** A page that creates or edits one record. The fields are the projected content. */
@Component({
  imports: [MatButtonModule, MatCardModule, ReactiveFormsModule],
  host: { '[class.wide]': 'wide()' },
  selector: 'app-form-page',
  styleUrl: './form-page.css',
  templateUrl: './form-page.html',
})
export class FormPage {
  readonly title = input.required<string>();
  readonly form = input.required<FormGroup>();
  readonly saving = input(false);
  /** There is nothing to save yet, for example because the record could not be loaded. */
  readonly saveDisabled = input(false);
  readonly error = input('');
  /** A wider card, for forms with fields side by side. */
  readonly wide = input(false);

  /** The form was submitted while valid. */
  readonly save = output<void>();
  readonly cancelled = output<void>();

  protected submit(): void {
    if (this.saving() || this.saveDisabled()) {
      return;
    }
    if (this.form().invalid) {
      this.form().markAllAsTouched();
      return;
    }
    this.save.emit();
  }
}
