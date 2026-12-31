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
  /** False for a column the server cannot sort by. */
  sortable?: boolean;
  /** A narrow column whose label only assistive technology gets, for example for a picture. */
  compact?: boolean;
}

/** An action a row offers besides edit and delete. */
export interface RowAction {
  /** Followed by the record's name in the accessible name. */
  label: string;
  icon: string;
}

export const PAGE_SIZES = [10, 25, 50];
