import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { API_BASE_URL } from '../api-config';

export interface AuthUser {
  userName: string;
  fullName?: string;
  email?: string;
  roleID: string;
  buid: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly tokenKey = 'salesbuzz_token';
  private readonly userKey = 'salesbuzz_user';

  constructor(private http: HttpClient) {}

  signup(body: { userName: string; password: string; roleID: string; fullName?: string; email?: string; buid?: string }) {
    return this.http.post(`${API_BASE_URL}/Auth/signup`, body);
  }

  login(body: { userName: string; password: string }): Observable<any> {
    return this.http.post<any>(`${API_BASE_URL}/Auth/login`, body).pipe(
      tap((response: any) => {
        localStorage.setItem(this.tokenKey, response.token);
        localStorage.setItem(this.userKey, JSON.stringify(response.user));
      })
    );
  }

  logout(): void {
    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem(this.userKey);
  }

  get token(): string | null { return localStorage.getItem(this.tokenKey); }
  get user(): AuthUser | null {
    const raw = localStorage.getItem(this.userKey);
    return raw ? JSON.parse(raw) : null;
  }
  get isLoggedIn(): boolean { return !!this.token; }
}
