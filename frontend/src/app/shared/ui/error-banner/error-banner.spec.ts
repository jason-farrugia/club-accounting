import { TestBed } from '@angular/core/testing';
import { provideAppIcons } from '../icons/app-icons';
import { ErrorBanner } from './error-banner';

describe('ErrorBanner', () => {
  it('shows the message and reports its dismissal', async () => {
    TestBed.configureTestingModule({ providers: [provideAppIcons()] });
    const fixture = TestBed.createComponent(ErrorBanner);
    fixture.componentRef.setInput('message', 'It failed.');
    const dismissed = vi.fn();
    fixture.componentInstance.dismissed.subscribe(dismissed);
    await fixture.whenStable();
    const element = fixture.nativeElement as HTMLElement;

    expect(element.querySelector('[role=alert]')!.textContent).toBe('It failed.');
    element.querySelector<HTMLButtonElement>('[aria-label="Dismiss message"]')!.click();

    expect(dismissed).toHaveBeenCalledOnce();
  });
});
