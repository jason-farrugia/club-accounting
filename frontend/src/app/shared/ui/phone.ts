import { BreakpointObserver } from '@angular/cdk/layout';
import { inject, Signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { map } from 'rxjs';

export const PHONE_QUERY = '(max-width: 599.98px)';

/** Whether the screen is phone-width now. Call in an injection context. */
export function injectIsPhone(): Signal<boolean> {
  const observer = inject(BreakpointObserver);
  return toSignal(observer.observe(PHONE_QUERY).pipe(map((state) => state.matches)), {
    initialValue: observer.isMatched(PHONE_QUERY),
  });
}
