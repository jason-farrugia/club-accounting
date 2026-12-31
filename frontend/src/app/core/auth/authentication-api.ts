import { HttpClient } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { Observable } from 'rxjs';

export const LOGIN_URL = '/api/auth/login';
export const ME_URL = '/api/auth/me';

export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
  refreshToken: string;
  /** Access token lifetime in seconds. */
  expiresIn: number;
}

export interface SignedInUser {
  id: number;
  username: string;
  /** Role codes. */
  roles: string[];
}

@Service()
export class AuthenticationApi {
  private readonly http = inject(HttpClient);

  logIn(request: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(LOGIN_URL, request);
  }

  me(): Observable<SignedInUser> {
    return this.http.get<SignedInUser>(ME_URL);
  }
}
