import { FormControl } from '@angular/forms';
import { emailAddress, passwordRule } from './user-validators';

describe('user validators', () => {
  const valid = (validator: typeof emailAddress, value: string) =>
    validator(new FormControl(value, { nonNullable: true })) === null;

  it('accepts an email with a dot in the domain', () => {
    const results = ['', ' a@b.org ', 'taylor@example', 'a b@c.org', 'a@b@c.org', 'a@.org'].map(
      (value) => valid(emailAddress, value),
    );

    expect(results).toEqual([true, true, false, false, false, false]);
  });

  it('wants 8 characters of four kinds in a password that is given', () => {
    const results = [
      '',
      '        ',
      'Abcdef1!',
      'Abcde1!',
      'abcdef1!',
      'ABCDEF1!',
      'Abcdefg!',
      'Abcdefg1',
    ].map((value) => valid(passwordRule, value));

    expect(results).toEqual([true, true, true, false, false, false, false, false]);
  });
});
