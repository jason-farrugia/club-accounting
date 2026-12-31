export const USERNAME_MAX_LENGTH = 256;
export const NAME_MAX_LENGTH = 100;
export const EMAIL_MAX_LENGTH = 256;
export const PHOTO_MAX_BYTES = 2 * 1024 * 1024;
export const PHOTO_TYPES = ['image/jpeg', 'image/png'];
export const PHOTO_MESSAGE = 'Choose a JPEG or PNG image of at most 2 MB.';
export const ADMIN_USERNAME = 'admin';

/** A role or department a user can be given. */
export interface Option {
  id: number;
  code: string;
  description: string;
}

export interface UserInput {
  username: string;
  firstName: string;
  lastName: string;
  email: string;
  /** Left out to keep the current one. */
  password?: string;
  roleIds: number[];
  departmentIds: number[];
}

export interface User {
  id: number;
  username: string;
  /** The names and email are missing for a user stored before they existed. */
  firstName: string | null;
  lastName: string | null;
  email: string | null;
  isActive: boolean;
  roles: { id: number; code: string }[];
  departmentIds: number[];
  /** Sent back on update, so that a change made meanwhile is not overwritten. */
  version: string;
}

export function isAdminAccount(user: User): boolean {
  return user.username.toLowerCase() === ADMIN_USERNAME;
}
