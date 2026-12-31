import { AbstractControl, ValidationErrors } from '@angular/forms';
import { errorMessage } from '../../shared/ui/form-page/error-message';

/** The same rules as the API's, so that nothing it would refuse is sent. */
const EMAIL = /^[^@\s]+@[^@\s]+\.[^@\s]+$/;
const PASSWORD_PARTS = [/\p{Lu}/u, /\p{Ll}/u, /\p{Nd}/u, /[^\p{L}\p{Nd}]/u];
const PASSWORD_MIN_LENGTH = 8;

/** An empty value is left to the required validator. */
export function emailAddress(control: AbstractControl<string>): ValidationErrors | null {
  const value = control.value.trim();
  return !value || EMAIL.test(value) ? null : { email: true };
}

/** A blank value is no new password; where one is required, the required validator says so. */
export function passwordRule(control: AbstractControl<string>): ValidationErrors | null {
  const value = control.value;
  const strong =
    value.length >= PASSWORD_MIN_LENGTH && PASSWORD_PARTS.every((part) => part.test(value));
  return !value.trim() || strong ? null : { password: true };
}

export function userErrorMessage(control: AbstractControl, label: string): string {
  if (control.errors?.['required']) {
    return errorMessage(control, label);
  }
  if (control.errors?.['email']) {
    return 'Enter a valid email address.';
  }
  if (control.errors?.['password']) {
    return 'At least 8 characters with upper case, lower case, a digit and a symbol.';
  }
  return errorMessage(control, label);
}
