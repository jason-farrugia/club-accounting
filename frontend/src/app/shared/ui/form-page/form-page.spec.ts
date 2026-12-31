import { HttpErrorResponse } from '@angular/common/http';
import { Component, signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { errorMessage } from './error-message';
import { FormPage } from './form-page';
import { applyServerErrors } from './server-errors';
import { maxLengthTrimmed, requiredTrimmed } from './validators';

@Component({
  imports: [FormPage, MatFormFieldModule, MatInputModule, ReactiveFormsModule],
  template: `<app-form-page
    title="New boat"
    [form]="form"
    [saving]="saving()"
    [error]="error()"
    (save)="saves = saves + 1"
    (cancelled)="cancels = cancels + 1"
  >
    <mat-form-field>
      <input matInput [formControl]="form.controls.name" />
      <mat-error>{{ message() }}</mat-error>
    </mat-form-field>
  </app-form-page>`,
})
class Host {
  readonly form = new FormGroup({
    name: new FormControl('', {
      nonNullable: true,
      validators: [requiredTrimmed, maxLengthTrimmed(5)],
    }),
  });
  readonly saving = signal(false);
  readonly error = signal('');
  saves = 0;
  cancels = 0;

  message(): string {
    return errorMessage(this.form.controls.name, 'Name');
  }
}

describe('FormPage', () => {
  let fixture: ComponentFixture<Host>;
  let host: Host;
  let element: HTMLElement;

  beforeEach(async () => {
    fixture = TestBed.createComponent(Host);
    host = fixture.componentInstance;
    element = fixture.nativeElement;
    await fixture.whenStable();
  });

  it('widens the card only when asked', async () => {
    const page = TestBed.createComponent(FormPage);
    page.componentRef.setInput('title', 'Wide');
    page.componentRef.setInput('form', host.form);
    await page.whenStable();
    expect(page.nativeElement.classList.contains('wide')).toBe(false);

    page.componentRef.setInput('wide', true);
    await page.whenStable();

    expect(page.nativeElement.classList.contains('wide')).toBe(true);
  });

  async function type(value: string): Promise<void> {
    const input = element.querySelector('input')!;
    input.value = value;
    input.dispatchEvent(new Event('input'));
    await fixture.whenStable();
  }

  async function press(label: string): Promise<void> {
    [...element.querySelectorAll('button')]
      .find((button) => button.textContent!.trim() === label)!
      .click();
    await fixture.whenStable();
  }

  const fieldError = () => element.querySelector('mat-error')?.textContent;

  async function refuse(status: number, body: unknown): Promise<void> {
    host.error.set(applyServerErrors(new HttpErrorResponse({ status, error: body }), host.form));
    await fixture.whenStable();
  }

  for (const [value, message] of [
    ['', 'Name is required.'],
    ['   ', 'Name is required.'],
    ['abcdef', 'Name must be at most 5 characters.'],
  ]) {
    it(`sends nothing for "${value}" and says why`, async () => {
      await type(value);
      await press('Save');

      expect(host.saves).toBe(0);
      expect(fieldError()).toBe(message);
    });
  }

  it('saves a valid form', async () => {
    await type(' abcde ');
    await press('Save');

    expect(host.saves).toBe(1);
  });

  it('sends no second save while one runs', async () => {
    await type('abc');
    host.saving.set(true);
    await fixture.whenStable();

    await press('Save');
    element.querySelector('form')!.dispatchEvent(new Event('submit'));

    expect(host.saves).toBe(0);
  });

  it('emits cancelled without saving', async () => {
    await type('abc');
    await press('Cancel');

    expect([host.cancels, host.saves]).toEqual([1, 0]);
  });

  for (const [status, body, message] of [
    [400, { errors: { name: ['Name is taken.'] } }, 'Name is taken.'],
    [
      409,
      { title: 'A boat with this name exists.', field: 'name' },
      'A boat with this name exists.',
    ],
  ] as const) {
    it(`shows a ${status} at its field, keeping the value until edited`, async () => {
      await type('abc');

      await refuse(status, body);

      expect(fieldError()).toBe(message);
      expect(element.querySelector('input')!.value).toBe('abc');
      await type('abcd');
      expect(fieldError()).toBeUndefined();
    });
  }

  for (const [status, body, message] of [
    [409, { title: 'It was changed.' }, 'It was changed.'],
    [400, { errors: { version: ['A version is required.'] } }, 'A version is required.'],
    [500, null, 'Saving failed. Please try again.'],
  ] as const) {
    it(`shows a ${status} about no field on the form`, async () => {
      await type('abc');

      await refuse(status, body);

      expect(element.querySelector('[role=alert]')!.textContent).toBe(message);
      expect(element.querySelector('input')!.value).toBe('abc');
    });
  }
});
