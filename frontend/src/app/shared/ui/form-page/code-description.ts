import { FormControl } from '@angular/forms';
import { maxLengthTrimmed, requiredTrimmed } from './validators';

export const CODE_MAX_LENGTH = 10;
export const DESCRIPTION_MAX_LENGTH = 100;

export interface CodeDescription {
  code: string;
  description: string;
}

/** The controls of a form that edits a record's code and description. */
export function codeDescriptionControls() {
  return {
    code: new FormControl('', {
      nonNullable: true,
      validators: [requiredTrimmed, maxLengthTrimmed(CODE_MAX_LENGTH)],
    }),
    description: new FormControl('', {
      nonNullable: true,
      validators: [requiredTrimmed, maxLengthTrimmed(DESCRIPTION_MAX_LENGTH)],
    }),
  };
}

/** The values as the API stores them, without surrounding spaces. */
export function trimmedCodeDescription({ code, description }: CodeDescription): CodeDescription {
  return { code: code.trim(), description: description.trim() };
}
