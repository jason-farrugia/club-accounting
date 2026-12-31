import { AbstractControl } from '@angular/forms';

/** The message for a field's first error, worded as the API words it. */
export function errorMessage(control: AbstractControl, label: string): string {
  const errors = control.errors;
  if (!errors) {
    return '';
  }
  if (errors['required']) {
    return `${label} is required.`;
  }
  if (errors['maxLength']) {
    return `${label} must be at most ${errors['maxLength'].maxLength} characters.`;
  }
  return errors['server'] ?? `${label} is not valid.`;
}
