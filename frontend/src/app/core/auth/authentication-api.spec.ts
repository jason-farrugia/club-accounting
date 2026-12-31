import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { AuthenticationApi, LoginResponse } from './authentication-api';

describe('AuthenticationApi', () => {
  it('posts the credentials to the relative login URL and returns the tokens', () => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    const http = TestBed.inject(HttpTestingController);
    const tokens: LoginResponse = { accessToken: 'a', refreshToken: 'r', expiresIn: 900 };
    let result: LoginResponse | undefined;

    TestBed.inject(AuthenticationApi)
      .logIn({ username: 'admin', password: 'pass' })
      .subscribe((response) => (result = response));
    const request = http.expectOne('/api/auth/login');
    request.flush(tokens);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ username: 'admin', password: 'pass' });
    expect(result).toEqual(tokens);
    http.verify();
  });
});
