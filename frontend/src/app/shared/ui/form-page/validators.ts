import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

/** Like Validators.required, but also rejects spaces only, which the API refuses. */
export function requiredTrimmed(control: AbstractControl<string>): ValidationErrors | null {
  return control.value.trim() ? null : { required: true };
}

/** The limit applies to the value without surrounding spaces, which is what the API stores. */
export function maxLengthTrimmed(maxLength: number): ValidatorFn {
  return (control: AbstractControl<string>) =>
    control.value.trim().length > maxLength ? { maxLength: { maxLength } } : null;
}
