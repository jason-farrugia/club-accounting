import { TestBed } from '@angular/core/testing';
import { MatDialog } from '@angular/material/dialog';
import { firstValueFrom } from 'rxjs';
import { ConfirmDialog } from './confirm-dialog';

describe('ConfirmDialog', () => {
  for (const [label, result] of [
    ['Delete', true],
    ['Cancel', false],
  ] as const) {
    it(`closes with ${result} on ${label}`, async () => {
      const dialog = TestBed.inject(MatDialog).open(ConfirmDialog, {
        data: { title: 'Delete it?', message: 'It will be gone.', confirmLabel: 'Delete' },
      });
      TestBed.tick();
      const closed = firstValueFrom(dialog.afterClosed());

      expect(document.body.textContent).toContain('Delete it?');
      expect(document.body.textContent).toContain('It will be gone.');
      [...document.querySelectorAll('button')]
        .find((button) => button.textContent!.trim() === label)!
        .click();

      expect(await closed).toBe(result);
    });
  }
});
