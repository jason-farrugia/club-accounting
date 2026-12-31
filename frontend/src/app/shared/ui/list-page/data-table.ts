import { NgTemplateOutlet } from '@angular/common';
import { Component, computed, input, output, TemplateRef } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatSortModule, Sort } from '@angular/material/sort';
import { MatTableModule } from '@angular/material/table';
import {
  ListColumn,
  ListRecord,
  PageChange,
  PAGE_SIZES,
  RowAction,
  SortChange,
  SortDirection,
} from './list-types';
import { RowActions } from './row-actions';

/** One page of records as a table, for screens wider than a phone. */
@Component({
  imports: [
    MatCardModule,
    MatPaginatorModule,
    MatSortModule,
    MatTableModule,
    RowActions,
    NgTemplateOutlet,
  ],
  selector: 'app-data-table',
  styleUrl: './data-table.css',
  templateUrl: './data-table.html',
})
export class DataTable<T extends ListRecord> {
  readonly columns = input.required<ListColumn<T>[]>();
  readonly rows = input.required<T[]>();
  readonly totalCount = input.required<number>();
  readonly page = input.required<number>();
  readonly pageSize = input.required<number>();
  readonly sort = input.required<string>();
  readonly direction = input.required<SortDirection>();
  /** Templates that replace the text of a column, by column key. */
  readonly cells = input.required<ReadonlyMap<string, TemplateRef<unknown>>>();
  readonly editLink = input.required<(row: T) => string | unknown[]>();
  readonly canDelete = input.required<(row: T) => boolean>();
  readonly rowName = input.required<(row: T) => string>();
  /** Leaves out the row actions. */
  readonly readOnly = input(false);

  readonly sortChange = output<SortChange>();
  readonly pageChange = output<PageChange>();
  readonly rowAction = input.required<(row: T) => RowAction | null>();

  readonly deleteChosen = output<T>();
  readonly actionChosen = output<T>();

  protected readonly pageSizes = PAGE_SIZES;
  protected readonly columnIds = computed(() => {
    const ids = this.columns().map((column) => column.key);
    return this.readOnly() ? ids : [...ids, 'actions'];
  });

  protected changeSort({ active, direction }: Sort): void {
    this.sortChange.emit({ sort: active, direction: direction === 'desc' ? 'desc' : 'asc' });
  }

  protected changePage({ pageIndex, pageSize }: PageEvent): void {
    this.pageChange.emit({ page: pageIndex + 1, pageSize });
  }
}
