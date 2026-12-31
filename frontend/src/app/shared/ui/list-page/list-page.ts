import {
  Component,
  computed,
  contentChild,
  contentChildren,
  input,
  OnInit,
  output,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { RouterLink } from '@angular/router';
import { catchError, debounceTime, map, Observable, of, Subject, switchMap } from 'rxjs';
import { injectIsPhone } from '../phone';
import { DataCards } from './data-cards';
import { DataTable } from './data-table';
import { ListCard } from './list-card';
import { ListCell } from './list-cell';
import {
  ListColumn,
  ListQuery,
  ListRecord,
  PageChange,
  PagedResult,
  PAGE_SIZES,
  RowAction,
  SortChange,
  SortDirection,
} from './list-types';

export const SEARCH_DEBOUNCE_MILLISECONDS = 300;

/**
 * A maintenance list: title, New action, search and one page of records, searched, sorted and
 * paged by the server through `load`. Content is shown above the records. An `appListCell`
 * template replaces the text of a column, an `appListCard` template the content of a card.
 */
@Component({
  imports: [
    DataCards,
    DataTable,
    MatButtonModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    ReactiveFormsModule,
    RouterLink,
  ],
  selector: 'app-list-page',
  styleUrl: './list-page.css',
  templateUrl: './list-page.html',
})
export class ListPage<T extends ListRecord> implements OnInit {
  readonly title = input.required<string>();
  readonly newLabel = input.required<string>();
  readonly newLink = input.required<string>();
  readonly searchLabel = input.required<string>();
  /** The first sortable column is the default sort. */
  readonly columns = input.required<ListColumn<T>[]>();
  readonly load = input.required<(query: ListQuery) => Observable<PagedResult<T>>>();
  readonly editLink = input.required<(row: T) => string | unknown[]>();
  readonly rowName = input.required<(row: T) => string>();
  /** For a user who may only look: no New action and no row actions. */
  readonly readOnly = input(false);
  readonly canDelete = input<(row: T) => boolean>(() => true);
  readonly rowAction = input<(row: T) => RowAction | null>(() => null);
  readonly deleteChosen = output<T>();
  readonly actionChosen = output<T>();

  private readonly cellTemplates = contentChildren(ListCell);
  protected readonly cells = computed(
    () => new Map(this.cellTemplates().map((cell) => [cell.key(), cell.template])),
  );
  protected readonly card = contentChild(ListCard);

  protected readonly isPhone = injectIsPhone();
  protected readonly searchControl = new FormControl('', { nonNullable: true });
  protected readonly page = signal(1);
  protected readonly pageSize = signal(PAGE_SIZES[0]);
  protected readonly sort = signal('');
  protected readonly direction = signal<SortDirection>('asc');
  protected readonly result = signal<PagedResult<T> | null>(null);
  protected readonly failed = signal(false);

  private search = '';
  private readonly requests = new Subject<void>();

  constructor() {
    this.searchControl.valueChanges
      .pipe(
        debounceTime(SEARCH_DEBOUNCE_MILLISECONDS),
        map((value) => value.trim()),
        takeUntilDestroyed(),
      )
      .subscribe((search) => {
        if (search !== this.search) {
          this.search = search;
          this.page.set(1);
          this.reload();
        }
      });

    // switchMap drops the answer to an earlier request.
    this.requests
      .pipe(
        switchMap(() => this.load()(this.query()).pipe(catchError(() => of(null)))),
        takeUntilDestroyed(),
      )
      .subscribe((result) => this.show(result));
  }

  ngOnInit(): void {
    this.sort.set(this.columns().find((column) => column.sortable !== false)?.key ?? '');
    this.reload();
  }

  /** Asks for the current page again. */
  reload(): void {
    this.requests.next();
  }

  protected changeSort({ sort, direction }: SortChange): void {
    this.sort.set(sort);
    this.direction.set(direction);
    this.page.set(1);
    this.reload();
  }

  protected changePage({ page, pageSize }: PageChange): void {
    this.page.set(pageSize === this.pageSize() ? page : 1);
    this.pageSize.set(pageSize);
    this.reload();
  }

  private query(): ListQuery {
    return {
      page: this.page(),
      pageSize: this.pageSize(),
      search: this.search,
      sort: this.sort(),
      direction: this.direction(),
    };
  }

  private show(result: PagedResult<T> | null): void {
    this.failed.set(!result);
    // The last records of this page are gone: go back to the last page that has some.
    if (result && !result.items.length && result.totalCount && this.page() > 1) {
      const lastPage = Math.ceil(result.totalCount / this.pageSize());
      this.page.set(Math.min(this.page() - 1, lastPage));
      this.reload();
      return;
    }
    this.result.set(result);
  }
}
