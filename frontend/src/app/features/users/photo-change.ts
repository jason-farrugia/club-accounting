/** What saving a user is to do with the photo. */
export type PhotoChange = { kind: 'unchanged' } | { kind: 'new'; file: File } | { kind: 'removed' };

export const UNCHANGED: PhotoChange = { kind: 'unchanged' };
