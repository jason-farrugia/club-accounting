import { BreakpointObserver, BreakpointState } from '@angular/cdk/layout';
import { Provider } from '@angular/core';
import { BehaviorSubject, map, Observable } from 'rxjs';

/** Stands in for the screen width: one flag answers every media query. */
export class FakeBreakpointObserver {
  private readonly matches: BehaviorSubject<boolean>;

  constructor(matches = false) {
    this.matches = new BehaviorSubject(matches);
  }

  set(matches: boolean): void {
    this.matches.next(matches);
  }

  isMatched(): boolean {
    return this.matches.value;
  }

  observe(): Observable<BreakpointState> {
    return this.matches.pipe(map((matches) => ({ matches, breakpoints: {} })));
  }

  provide(): Provider {
    return { provide: BreakpointObserver, useValue: this };
  }
}
