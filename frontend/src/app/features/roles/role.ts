import { ADMIN_ROLE, DEPARTMENT_ACCOUNTANT_ROLE } from '../../core/auth/current-user';
import { CodeDescription } from '../../shared/ui/form-page/code-description';

export type RoleInput = CodeDescription;

export interface Role extends RoleInput {
  id: number;
  /** Sent back on update, so that a change made meanwhile is not overwritten. */
  version: string;
}

/** A role the application relies on: it cannot be deleted or renamed. */
export function isSystemRole(role: Role): boolean {
  return [ADMIN_ROLE, DEPARTMENT_ACCOUNTANT_ROLE].includes(role.code.toUpperCase());
}
