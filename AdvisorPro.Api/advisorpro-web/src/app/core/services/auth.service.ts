import { HttpClient } from '@angular/common/http';
import { computed, Injectable, signal } from '@angular/core';
import { LoginRequest, LoginResponse, RefreshRequest } from '../models/auth.model';
import { Observable, tap, throwError } from 'rxjs';
import { API_BASE_URL } from '../config/api.config';

const ACCESS_TOKEN = 'accessToken';
const REFRESH_TOKEN = 'refreshToken';
const USER_EMAIL = 'userEmail';
const USER_ID = 'userId';
const USER_ROLES = 'roles';

@Injectable({
  providedIn: 'root',
})

export class AuthService {
  //inside
  private _token = signal<string | null>(localStorage.getItem(ACCESS_TOKEN));
  private _email = signal<string | null>(localStorage.getItem(USER_EMAIL));
  private _userId = signal<string | null>(localStorage.getItem(USER_ID));
  private _userRoles = signal<string[]>(JSON.parse(localStorage.getItem(USER_ROLES) ?? "[]"));

  //outside, readonly
  token = computed(() => this._token());
  email = computed(() => this._email());
  userId = computed(() => this._userId());
  userRoles = computed(() => this._userRoles());

  constructor(private http: HttpClient) { }

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${API_BASE_URL}/account/login`, request).pipe(
      //localStorage
      tap(response => this.setSession(response))
    );
  }

  refresh(): Observable<LoginResponse> {
    const refreshToken = localStorage.getItem(REFRESH_TOKEN);
    if (!refreshToken) {
      return throwError(() => new Error('No refresh token available'));
    }

    const request: RefreshRequest = {
      refreshToken: refreshToken
    };

    return this.http.post<LoginResponse>(`${API_BASE_URL}/account/refresh`, request).pipe(
      tap(response => this.setSession(response))
    );
  }

  logoutApi(): Observable<void> {
    return this.http.post<void>(`${API_BASE_URL}/account/logout`, {});
  }

  private setSession(response: LoginResponse) {
    localStorage.setItem(ACCESS_TOKEN, response.accessToken);
    this._token.set(response.accessToken);

    localStorage.setItem(USER_EMAIL, response.email);
    this._email.set(response.email);

    localStorage.setItem(USER_ID, response.userId);
    this._userId.set(response.userId);

    localStorage.setItem(USER_ROLES, JSON.stringify(response.roles ?? []));
    this._userRoles.set(response.roles ?? []);

    localStorage.setItem(REFRESH_TOKEN, response.refreshToken);
  }

  logout(): void {
    localStorage.removeItem(ACCESS_TOKEN);
    this._token.set(null);

    localStorage.removeItem(USER_EMAIL);
    this._email.set(null);

    localStorage.removeItem(USER_ID);
    this._userId.set(null);

    localStorage.removeItem(USER_ROLES);
    this._userRoles.set([]);

    localStorage.removeItem(REFRESH_TOKEN);
  }

  getToken(): string | null {
    return this._token();
  }

  isLoggedIn(): boolean {
    return !!this._token();
  }

  hasRole(role: string): boolean {
    return this._userRoles().includes(role);
  }

  isAdmin(): boolean {
    return this.hasRole('Admin');
  }
}
