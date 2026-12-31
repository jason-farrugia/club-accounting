import { HttpErrorResponse } from '@angular/common/http';
import { FormGroup } from '@angular/forms';

const SAVE_FAILED = 'Saving failed. Please try again.';

interface Problem {
  title?: string;
  /** The field a conflict is about. */
  field?: string;
  /** Validation messages by field. */
  errors?: Record<string, string[]>;
}

/**
 * Puts a refused save on the fields it concerns. Such an error clears when the field is edited.
 *
 * @returns The message for the form as a whole, or an empty string.
 */
export function applyServerErrors(error: unknown, form: FormGroup): string {
  if (!(error instanceof HttpErrorResponse) || (error.status !== 400 && error.status !== 409)) {
    return SAVE_FAILED;
  }

  const problem = (error.error ?? {}) as Problem;
  const messages: [string, string][] =
    error.status === 409
      ? [[problem.field ?? '', problem.title ?? SAVE_FAILED]]
      : Object.entries(problem.errors ?? {}).map(([field, texts]) => [field, texts.join(' ')]);
  if (!messages.length) {
    return SAVE_FAILED;
  }

  const unplaced: string[] = [];
  for (const [field, message] of messages) {
    const control = form.get(field || []);
    if (control) {
      control.setErrors({ server: message });
      control.markAsTouched();
    } else {
      unplaced.push(message);
    }
  }
  return unplaced.join(' ');
}
