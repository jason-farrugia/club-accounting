import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { stubObjectUrls } from '../../../testing/object-urls';
import { provideAppIcons } from '../../shared/ui/icons/app-icons';
import { UserPhoto } from './user-photo';
import { UserPhotoApi } from './user-photo-api';

describe('UserPhoto', () => {
  let fixture: ComponentFixture<UserPhoto>;
  let element: HTMLElement;
  let http: HttpTestingController;
  let urls: ReturnType<typeof stubObjectUrls>;
  let presence: boolean[];

  beforeEach(async () => {
    urls = stubObjectUrls();
    presence = [];
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), provideAppIcons()],
    });
    fixture = TestBed.createComponent(UserPhoto);
    fixture.componentRef.setInput('userId', 3);
    fixture.componentInstance.presence.subscribe((present) => presence.push(present));
    element = fixture.nativeElement;
    http = TestBed.inject(HttpTestingController);
    await fixture.whenStable();
  });

  afterEach(() => {
    http.verify();
    urls.restore();
  });

  const source = () => element.querySelector('img')?.getAttribute('src') ?? null;

  async function answer(url = '/api/users/3/photo'): Promise<void> {
    http.expectOne(url).flush(new Blob(['photo']));
    await fixture.whenStable();
  }

  it('shows the loaded photo and releases it when the component goes', async () => {
    await answer();

    expect(source()).toBe('blob:test/1');
    expect(presence).toEqual([true]);
    fixture.destroy();
    expect(urls.revoked).toEqual(['blob:test/1']);
  });

  it('shows the placeholder when there is no photo', async () => {
    http
      .expectOne('/api/users/3/photo')
      .flush(new Blob(), { status: 404, statusText: 'Not Found' });
    await fixture.whenStable();

    expect(source()).toBeNull();
    expect(element.querySelector('mat-icon')).not.toBeNull();
    expect(presence).toEqual([false]);
  });

  it('shows the placeholder when the image cannot be displayed', async () => {
    await answer();

    element.querySelector('img')!.dispatchEvent(new Event('error'));
    await fixture.whenStable();

    expect(source()).toBeNull();
  });

  it('loads again for another user and after a change, releasing the old URL', async () => {
    await answer();
    fixture.componentRef.setInput('userId', 4);
    await fixture.whenStable();
    await answer('/api/users/4/photo');
    expect(urls.revoked).toEqual(['blob:test/1']);

    TestBed.inject(UserPhotoApi).delete(4).subscribe();
    http.expectOne((request) => request.method === 'DELETE').flush(null);
    await fixture.whenStable();
    await answer('/api/users/4/photo');

    expect(source()).toBe('blob:test/3');
    expect(urls.revoked).toEqual(['blob:test/1', 'blob:test/2']);
  });
});
