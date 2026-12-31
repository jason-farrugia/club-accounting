import { Component, computed, input } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { Option } from './user';

/** Chooses several records, shown by their code; the chosen ones are chips that can be removed. */
@Component({
  imports: [MatFormFieldModule, MatIconModule, MatSelectModule, ReactiveFormsModule],
  selector: 'app-chip-select',
  styleUrl: './chip-select.css',
  templateUrl: './chip-select.html',
})
export class ChipSelect {
  readonly label = input.required<string>();
  readonly control = input.required<FormControl<number[]>>();
  readonly options = input.required<Option[]>();
  /** The code of an option that, once chosen, cannot be removed here. */
  readonly lockedCode = input<string | null>(null);
  readonly hint = input('');
  /** Shown when the control has the `required` error. */
  readonly requiredMessage = input('');

  private readonly lockedId = computed(
    () => this.options().find((option) => option.code.toUpperCase() === this.lockedCode())?.id,
  );

  // Methods, because the control's value is not a signal.
  protected selected(): Option[] {
    const ids = this.control().value;
    return this.options().filter((option) => ids.includes(option.id));
  }

  protected isLocked(option: Option): boolean {
    return option.id === this.lockedId() && this.control().value.includes(option.id);
  }

  protected error(): string {
    const errors = this.control().errors;
    return errors?.['required'] ? this.requiredMessage() : (errors?.['server'] ?? '');
  }

  protected remove(option: Option, event: Event): void {
    // The chip is inside the select, which would otherwise open.
    event.stopPropagation();
    this.control().setValue(this.control().value.filter((id) => id !== option.id));
    this.control().markAsDirty();
  }
}
