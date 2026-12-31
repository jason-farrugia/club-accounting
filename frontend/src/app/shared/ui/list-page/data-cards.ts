import { NgTemplateOutlet } from '@angular/common';
import { Component, computed, input, output, TemplateRef } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import {
  ListColumn,
  ListRecord,
  PageChange,
  RowAction,
  SortChange,
  SortDirection,
} from './list-types';
import { RowActions } from './row-actions';

/** One page of records as cards, for phones. The first column is the card's heading. */
@Component({
  imports: [
    MatButtonModule,
    MatCardModule,
    MatIconModule,
    MatMenuModule,
    MatPaginatorModule,
    RowActions,
    NgTemplateOutlet,
  ],
  selector: 'app-data-cards',
  styleUrl: './data-cards.css',
  templateUrl: './data-cards.html',
})
export class DataCards<T extends ListRecord> {
  readonly columns = input.required<ListColumn<T>[]>();
  readonly rows = input.required<T[]>();
  readonly totalCount = input.required<number>();
  readonly page = input.required<number>();
  readonly pageSize = input.required<number>();
  readonly sort = input.required<string>();
  readonly direction = input.required<SortDirection>();
  /** Replaces the values of a card. */
  readonly card = input<TemplateRef<unknown>>();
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

  protected readonly sortableColumns = computed(() =>
    this.columns().filter((column) => column.sortable !== false),
  );
  protected readonly sortLabel = computed(
    () => this.columns().find((column) => column.key === this.sort())?.label ?? '',
  );

  protected sortBy(sort: string): void {
    this.sortChange.emit({ sort, direction: this.direction() });
  }

  protected reverse(): void {
    this.sortChange.emit({
      sort: this.sort(),
      direction: this.direction() === 'asc' ? 'desc' : 'asc',
    });
  }

  protected changePage({ pageIndex, pageSize }: PageEvent): void {
    this.pageChange.emit({ page: pageIndex + 1, pageSize });
  }
}
