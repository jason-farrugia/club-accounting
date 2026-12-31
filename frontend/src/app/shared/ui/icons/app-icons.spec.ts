import { TestBed } from '@angular/core/testing';
import { MatIconRegistry } from '@angular/material/icon';
import { firstValueFrom } from 'rxjs';
import { APP_ICON_PATHS, provideAppIcons } from './app-icons';

describe('provideAppIcons', () => {
  it('registers every icon', async () => {
    TestBed.configureTestingModule({ providers: [provideAppIcons()] });
    const registry = TestBed.inject(MatIconRegistry);

    for (const [name, path] of Object.entries(APP_ICON_PATHS)) {
      const svg = await firstValueFrom(registry.getNamedSvgIcon(name));

      expect(svg.querySelector('path')!.getAttribute('d')).toBe(path);
    }
  });
});
