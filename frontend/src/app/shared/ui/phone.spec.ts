import { TestBed } from '@angular/core/testing';
import { FakeBreakpointObserver } from '../../../testing/fake-breakpoint-observer';
import { injectIsPhone } from './phone';

describe('injectIsPhone', () => {
  it('follows the screen width', () => {
    const screen = new FakeBreakpointObserver(true);
    TestBed.configureTestingModule({ providers: [screen.provide()] });
    const isPhone = TestBed.runInInjectionContext(injectIsPhone);

    expect(isPhone()).toBe(true);
    screen.set(false);
    expect(isPhone()).toBe(false);
  });
});
