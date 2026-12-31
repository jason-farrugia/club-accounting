import { TestBed } from '@angular/core/testing';
import { provideAppIcons } from '../icons/app-icons';
import { Avatar } from './avatar';

describe('Avatar', () => {
  async function render(src: string | null) {
    TestBed.configureTestingModule({ providers: [provideAppIcons()] });
    const fixture = TestBed.createComponent(Avatar);
    fixture.componentRef.setInput('src', src);
    fixture.componentRef.setInput('size', 36);
    await fixture.whenStable();
    return { fixture, element: fixture.nativeElement as HTMLElement };
  }

  it('shows the person icon without a picture', async () => {
    const { element } = await render(null);

    expect(element.querySelector('img')).toBeNull();
    expect(element.querySelector('mat-icon')).not.toBeNull();
    expect(element.style.getPropertyValue('--app-avatar-size')).toBe('36px');
  });

  it('shows the picture and says when it cannot be displayed', async () => {
    const { fixture, element } = await render('blob:test/1');
    let failed = 0;
    fixture.componentInstance.failed.subscribe(() => failed++);

    element.querySelector('img')!.dispatchEvent(new Event('error'));

    expect(element.querySelector('img')!.getAttribute('src')).toBe('blob:test/1');
    expect(failed).toBe(1);
  });
});
