import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { appConfig } from './app.config';

@Component({
  imports: [MatCardModule, MatFormFieldModule, MatInputModule],
  template: '<mat-card><mat-form-field><input matInput /></mat-form-field></mat-card>',
})
class Host {}

describe('appConfig', () => {
  it('renders cards and form fields outlined unless a screen says otherwise', async () => {
    TestBed.configureTestingModule({ providers: appConfig.providers });
    const fixture = TestBed.createComponent(Host);
    await fixture.whenStable();
    const element = fixture.nativeElement as HTMLElement;

    expect(element.querySelector('mat-card')?.classList).toContain('mat-mdc-card-outlined');
    expect(element.querySelector('mat-form-field .mdc-text-field')?.classList).toContain(
      'mdc-text-field--outlined',
    );
  });
});
