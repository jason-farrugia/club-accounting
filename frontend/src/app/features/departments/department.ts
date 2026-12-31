import { CodeDescription } from '../../shared/ui/form-page/code-description';

export type DepartmentInput = CodeDescription;

export interface Department extends DepartmentInput {
  id: number;
  /** Sent back on update, so that a change made meanwhile is not overwritten. */
  version: string;
}
