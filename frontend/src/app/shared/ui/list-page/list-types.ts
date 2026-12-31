export type SortDirection = 'asc' | 'desc';

export interface SortChange {
  sort: string;
  direction: SortDirection;
}

export interface PageChange {
  /** From 1. */
  page: number;
  pageSize: number;
}

/** What a list asks the server for. */
export interface ListQuery extends SortChange, PageChange {
  search: string;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
}

export interface ListRecord {
  id: number;
}

export interface ListColumn<T> {
  /** The server's sort field. */
  key: string;
  label: string;
  value: (row: T) => string;
}

export const PAGE_SIZES = [10, 25, 50];
