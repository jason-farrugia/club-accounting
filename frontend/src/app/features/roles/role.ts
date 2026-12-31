export const CODE_MAX_LENGTH = 10;
export const DESCRIPTION_MAX_LENGTH = 100;

export interface RoleInput {
  code: string;
  description: string;
}

export interface Role extends RoleInput {
  id: number;
  /** Sent back on update, so that a change made meanwhile is not overwritten. */
  version: string;
}
