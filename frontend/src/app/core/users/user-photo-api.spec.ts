import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { UserPhotoApi } from './user-photo-api';

describe('UserPhotoApi', () => {
  let api: UserPhotoApi;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    api = TestBed.inject(UserPhotoApi);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('gets the photo as a blob', () => {
    api.get(3).subscribe();

    const request = http.expectOne('/api/users/3/photo');
    expect(request.request.responseType).toBe('blob');
    request.flush(new Blob());
  });

  it('counts successful changes only', () => {
    const photo = new Blob(['photo']);

    api.put(3, photo).subscribe();
    const put = http.expectOne('/api/users/3/photo');
    expect([put.request.method, put.request.body]).toEqual(['PUT', photo]);
    put.flush(null);
    api.delete(3).subscribe();
    const remove = http.expectOne('/api/users/3/photo');
    expect(remove.request.method).toBe('DELETE');
    remove.flush(null);
    api.delete(3).subscribe({ error: () => undefined });
    http.expectOne('/api/users/3/photo').flush(null, { status: 500, statusText: 'Error' });

    expect(api.revision()).toBe(2);
  });
});
