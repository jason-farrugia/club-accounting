import { Component } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of, Subject } from 'rxjs';
import { FakeBreakpointObserver } from '../../../../testing/fake-breakpoint-observer';
import { provideAppIcons } from '../icons/app-icons';
import { ListCard } from './list-card';
import { ListCell } from './list-cell';
import { ListPage, SEARCH_DEBOUNCE_MILLISECONDS } from './list-page';
import { ListColumn, ListQuery, PagedResult } from './list-types';

interface Boat {
  id: number;
  name: string;
  harbour: string;
}

const COLUMNS: ListColumn<Boat>[] = [
  { key: 'name', label: 'Name', value: (boat) => boat.name },
  { key: 'harbour', label: 'Harbour', value: (boat) => boat.harbour },
];

const BOATS: Boat[] = [
  { id: 1, name: 'Flagship', harbour: 'North' },
  { id: 2, name: 'Dinghy', harbour: 'South' },
];

describe('ListPage', () => {
  let fixture: ComponentFixture<ListPage<Boat>>;
  let element: HTMLElement;
  let queries: ListQuery[];
  let answers: Subject<PagedResult<Boat>>[];
  let deleted: Boat[];

  async function render(phone = false, readOnly = false): Promise<void> {
    queries = [];
    answers = [];
    deleted = [];
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideAppIcons(),
        new FakeBreakpointObserver(phone).provide(),
      ],
    });
    fixture = TestBed.createComponent<ListPage<Boat>>(ListPage);
    const inputs = {
      title: 'Boats',
      newLabel: 'New boat',
      newLink: '/boats/new',
      searchLabel: 'Search boats',
      columns: COLUMNS,
      load: (query: ListQuery) => {
        queries.push(query);
        const answer = new Subject<PagedResult<Boat>>();
        answers.push(answer);
        return answer;
      },
      editLink: (boat: Boat) => ['/boats', boat.id],
      rowName: (boat: Boat) => boat.name,
      canDelete: (boat: Boat) => boat.id !== 1,
      readOnly,
    };
    for (const [name, value] of Object.entries(inputs)) {
      fixture.componentRef.setInput(name, value);
    }
    fixture.componentInstance.deleteChosen.subscribe((boat) => deleted.push(boat));
    element = fixture.nativeElement;
    await fixture.whenStable();
  }

  afterEach(() => vi.useRealTimers());

  async function answer(
    items: Boat[] = BOATS,
    totalCount = items.length,
    index = answers.length - 1,
  ): Promise<void> {
    answers[index].next({ items, totalCount });
    await fixture.whenStable();
  }

  const last = () => queries.at(-1)!;
  const named = (name: string) =>
    element.querySelector<HTMLElement>(`[aria-label="${name}"]`) ??
    document.querySelector<HTMLElement>(`[aria-label="${name}"]`);

  async function click(target: Element | null | undefined): Promise<void> {
    (target as HTMLElement).click();
    await fixture.whenStable();
  }

  const header = (label: string) =>
    [...element.querySelectorAll('th')]
      .find((cell) => cell.textContent!.trim() === label)
      ?.querySelector('.mat-sort-header-container');

  function type(text: string): void {
    const input = element.querySelector('input')!;
    input.value = text;
    input.dispatchEvent(new Event('input'));
    vi.advanceTimersByTime(SEARCH_DEBOUNCE_MILLISECONDS);
  }

  it('asks for the first page of ten by the first column and shows it', async () => {
    await render();
    await answer();

    expect(queries).toEqual([
      { page: 1, pageSize: 10, search: '', sort: 'name', direction: 'asc' },
    ]);
    expect(element.querySelector('h1')!.textContent).toBe('Boats');
    expect(element.textContent).toContain('New boat');
    expect(element.textContent).toContain('Flagship');
    expect(element.textContent).toContain('1 – 2 of 2');
    expect(named('Search boats')).not.toBeNull();
  });

  it('names the row actions and withholds delete where asked', async () => {
    await render();
    await answer();

    expect(named('Edit Flagship')!.getAttribute('href')).toBe('/boats/1');
    expect(named('Delete Flagship')).toBeNull();
    await click(named('Delete Dinghy'));

    expect(deleted).toEqual([BOATS[1]]);
  });

  it('sorts both ways from the first page', async () => {
    await render();
    await answer(BOATS, 30);
    await click(named('Next page'));
    await answer(BOATS, 30);

    await click(header('Harbour'));
    expect(last()).toMatchObject({ page: 1, sort: 'harbour', direction: 'asc' });
    await answer(BOATS, 30);
    await click(header('Harbour'));
    expect(last()).toMatchObject({ sort: 'harbour', direction: 'desc' });
    await answer(BOATS, 30);
    await click(header('Harbour'));
    expect(last()).toMatchObject({ sort: 'harbour', direction: 'asc' });
  });

  it('searches the trimmed text from the first page after a pause', async () => {
    await render();
    await answer(BOATS, 30);
    await click(named('Next page'));
    await answer(BOATS, 30);
    expect(last().page).toBe(2);
    vi.useFakeTimers();

    type('  flag ');

    expect(last()).toMatchObject({ page: 1, search: 'flag' });
    const requests = queries.length;
    type('flag');
    expect(queries.length).toBe(requests);
  });

  it('offers page sizes 10, 25 and 50 and returns to the first page', async () => {
    await render();
    await answer(BOATS, 60);
    await click(named('Next page'));
    await answer(BOATS, 60);
    expect(element.textContent).toContain('11 – 20 of 60');

    await click(element.querySelector('mat-paginator mat-select .mat-mdc-select-trigger'));
    const options = [...document.querySelectorAll('mat-option')];
    expect(options.map((option) => option.textContent!.trim())).toEqual(['10', '25', '50']);
    await click(options[1]);

    expect(last()).toMatchObject({ page: 1, pageSize: 25 });
  });

  it('ignores the late answer to an earlier request', async () => {
    await render();
    fixture.componentInstance.reload();

    await answer([BOATS[1]], 1, 1);
    await answer([BOATS[0]], 1, 0);

    expect(element.textContent).toContain('Dinghy');
    expect(element.textContent).not.toContain('Flagship');
  });

  it('steps back when the page has become empty', async () => {
    await render();
    await answer(BOATS, 11);
    await click(named('Next page'));

    await answer([], 10);

    expect(last().page).toBe(1);
    await answer(BOATS, 10);
    expect(element.textContent).toContain('Flagship');
  });

  it('says when nothing is found', async () => {
    await render();

    await answer([]);

    expect(element.textContent).toContain('Nothing found.');
    expect(element.querySelector('table')).toBeNull();
  });

  it('says when the list cannot be loaded and recovers', async () => {
    await render();

    answers[0].error(new Error('down'));
    await fixture.whenStable();

    expect(element.textContent).toContain('The list could not be loaded.');
    expect(element.textContent).not.toContain('Nothing found.');
    fixture.componentInstance.reload();
    await answer();
    expect(element.textContent).toContain('Flagship');
  });

  describe('with a picture column and a state action', () => {
    @Component({
      imports: [ListCard, ListCell, ListPage],
      template: `<app-list-page
        title="Boats"
        newLabel="New boat"
        newLink="/boats/new"
        searchLabel="Search boats"
        [columns]="columns"
        [load]="load"
        [editLink]="editLink"
        [rowName]="rowName"
        [canDelete]="canDelete"
        [rowAction]="rowAction"
        (actionChosen)="chosen.push($event)"
      >
        <ng-template appListCell="flag" let-boat
          ><b>flag {{ boat.id }}</b></ng-template
        >
        <ng-template appListCard let-boat
          ><i>card {{ boat.name }}</i></ng-template
        >
      </app-list-page>`,
    })
    class Host {
      readonly columns: ListColumn<Boat>[] = [
        { key: 'flag', label: 'Flag', value: () => '', sortable: false, compact: true },
        ...COLUMNS,
      ];
      readonly sorts: string[] = [];
      readonly chosen: Boat[] = [];
      readonly load = (query: ListQuery) => {
        this.sorts.push(query.sort);
        return of({ items: BOATS, totalCount: 2 });
      };
      readonly editLink = (boat: Boat) => ['/boats', boat.id];
      readonly rowName = (boat: Boat) => boat.name;
      readonly canDelete = (boat: Boat) => boat.id === 1;
      readonly rowAction = (boat: Boat) =>
        boat.id === 2 ? { label: 'Restore', icon: 'restore' } : null;
    }

    async function renderHost(phone: boolean): Promise<Host> {
      TestBed.configureTestingModule({
        providers: [
          provideRouter([]),
          provideAppIcons(),
          new FakeBreakpointObserver(phone).provide(),
        ],
      });
      const host = TestBed.createComponent(Host);
      element = host.nativeElement;
      fixture = host as unknown as ComponentFixture<ListPage<Boat>>;
      await host.whenStable();
      return host.componentInstance;
    }

    it('shows the cell template, sorts by the first sortable column and offers the action', async () => {
      const host = await renderHost(false);

      expect(host.sorts).toEqual(['name']);
      expect(element.querySelector('tbody td b')!.textContent).toBe('flag 1');
      const flag = element.querySelector('th.compact')!;
      expect(flag.querySelector('.hidden')!.textContent).toBe('Flag');
      await click(flag);
      expect(host.sorts).toEqual(['name']);
      expect(named('Delete Dinghy')).toBeNull();
      expect(named('Restore Flagship')).toBeNull();
      await click(named('Restore Dinghy'));
      expect(host.chosen).toEqual([BOATS[1]]);
    });

    it('shows the card template with the actions on a phone', async () => {
      const host = await renderHost(true);

      expect(element.querySelector('li i')!.textContent).toBe('card Flagship');
      expect(named('Delete Flagship')).not.toBeNull();
      await click(named('Restore Dinghy'));
      expect(host.chosen).toEqual([BOATS[1]]);
      await click(named('Sort by: Name'));
      const offered = [...document.querySelectorAll('[mat-menu-item]')];
      expect(offered.map((item) => item.textContent!.trim())).toEqual(['Name', 'Harbour']);
    });
  });

  describe('on a phone', () => {
    it('shows cards without a page size choice', async () => {
      await render(true);
      await answer(BOATS, 12);

      expect(element.querySelector('table')).toBeNull();
      expect(element.querySelectorAll('li mat-card').length).toBe(2);
      expect(element.querySelector('mat-select')).toBeNull();
      expect(element.textContent).toContain('1 – 10 of 12');
    });

    it('sorts with the Sort by control and the direction button', async () => {
      await render(true);
      await answer();

      await click(named('Sort by: Name'));
      await click(
        [...document.querySelectorAll('[mat-menu-item]')].find(
          (item) => item.textContent!.trim() === 'Harbour',
        ),
      );
      expect(last()).toMatchObject({ sort: 'harbour', direction: 'asc' });
      await answer();
      await click(named('Sort descending'));

      expect(last()).toMatchObject({ sort: 'harbour', direction: 'desc' });
      await answer();
      expect(named('Sort ascending')).not.toBeNull();
    });

    it('can be searched, paged, edited and deleted', async () => {
      await render(true);
      await answer(BOATS, 12);

      await click(named('Next page'));
      expect(last().page).toBe(2);
      await answer(BOATS, 12);
      vi.useFakeTimers();
      type('din');
      vi.useRealTimers();
      expect(last().search).toBe('din');
      await answer();

      expect(named('Edit Dinghy')!.getAttribute('href')).toBe('/boats/2');
      await click(named('Delete Dinghy'));
      expect(deleted).toEqual([BOATS[1]]);
    });
  });

  for (const phone of [false, true]) {
    it(`offers no New or row actions when read-only, ${phone ? 'on a phone' : 'as a table'}`, async () => {
      await render(phone, true);
      await answer();

      expect(element.textContent).toContain('Flagship');
      expect(element.textContent).not.toContain('New boat');
      expect(element.querySelector('app-row-actions')).toBeNull();
      expect(element.querySelector('.mat-column-actions')).toBeNull();
      expect(element.querySelector('mat-paginator')).not.toBeNull();
    });
  }

  it('searches, sorts and pages a read-only list', async () => {
    await render(false, true);
    await answer(BOATS, 30);

    element.querySelector<HTMLElement>('th.mat-column-harbour .mat-sort-header-container')!.click();
    element.querySelector<HTMLButtonElement>('[aria-label="Next page"]')!.click();
    vi.useFakeTimers();
    const search = element.querySelector<HTMLInputElement>('input')!;
    search.value = 'flag';
    search.dispatchEvent(new Event('input'));
    vi.advanceTimersByTime(SEARCH_DEBOUNCE_MILLISECONDS);

    expect(queries.map((query) => [query.sort, query.page, query.search])).toEqual([
      ['name', 1, ''],
      ['harbour', 1, ''],
      ['harbour', 2, ''],
      ['harbour', 1, 'flag'],
    ]);
  });
});
