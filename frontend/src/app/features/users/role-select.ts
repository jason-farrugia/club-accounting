import { Component, computed, input } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { RoleOption } from './user';

/** Chooses several roles; the chosen ones are chips that can be removed. */
@Component({
  imports: [MatFormFieldModule, MatIconModule, MatSelectModule, ReactiveFormsModule],
  selector: 'app-role-select',
  styleUrl: './role-select.css',
  templateUrl: './role-select.html',
})
export class RoleSelect {
  readonly control = input.required<FormControl<number[]>>();
  readonly roles = input.required<RoleOption[]>();
  /** The code of a role that, once held, cannot be removed here. */
  readonly lockedCode = input<string | null>(null);
  readonly hint = input('');

  private readonly lockedId = computed(
    () => this.roles().find((role) => role.code.toUpperCase() === this.lockedCode())?.id,
  );

  // Methods, because the control's value is not a signal.
  protected selected(): RoleOption[] {
    const ids = this.control().value;
    return this.roles().filter((role) => ids.includes(role.id));
  }

  protected isLocked(role: RoleOption): boolean {
    return role.id === this.lockedId() && this.control().value.includes(role.id);
  }

  protected remove(role: RoleOption, event: Event): void {
    // The chip is inside the select, which would otherwise open.
    event.stopPropagation();
    this.control().setValue(this.control().value.filter((id) => id !== role.id));
    this.control().markAsDirty();
  }
}
