import { ComponentFixture, TestBed } from '@angular/core/testing';
import { codeDescriptionControls, trimmedCodeDescription } from './code-description';
import { CodeDescriptionFields } from './code-description-fields';

describe('CodeDescriptionFields', () => {
  let fixture: ComponentFixture<CodeDescriptionFields>;
  let element: HTMLElement;
  const controls = codeDescriptionControls();

  beforeEach(async () => {
    controls.code.reset();
    fixture = TestBed.createComponent(CodeDescriptionFields);
    fixture.componentRef.setInput('code', controls.code);
    fixture.componentRef.setInput('description', controls.description);
    element = fixture.nativeElement;
    await fixture.whenStable();
  });

  const code = () => element.querySelector('input')!;

  it('shows both fields', () => {
    expect([...element.querySelectorAll('mat-label')].map((label) => label.textContent)).toEqual([
      'Code',
      'Description',
    ]);
    expect(code().readOnly).toBe(false);
    expect(element.querySelector('mat-hint')).toBeNull();
  });

  it('keeps a locked code read-only and says why', async () => {
    fixture.componentRef.setInput('codeLocked', true);
    fixture.componentRef.setInput('lockedHint', 'Fixed.');
    await fixture.whenStable();

    expect(code().readOnly).toBe(true);
    expect(element.querySelector('mat-hint')!.textContent).toBe('Fixed.');
  });

  it('limits the lengths of the trimmed values', () => {
    controls.code.setValue(` ${'c'.repeat(10)} `);
    controls.description.setValue('d'.repeat(101));

    expect(controls.code.valid).toBe(true);
    expect(controls.description.hasError('maxLength')).toBe(true);
    expect(trimmedCodeDescription({ code: ' A ', description: ' B ' })).toEqual({
      code: 'A',
      description: 'B',
    });
  });
});
