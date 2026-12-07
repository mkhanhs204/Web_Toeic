import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap, catchError, throwError, finalize, shareReplay } from 'rxjs';
import { Router } from '@angular/router';
import { API_CONFIG } from '../config/api.config';

export interface RegisterRequest {
  Full_Name: string;
  Email: string;
  Password: string;
}

export interface LoginRequest {
  Email: string;
  Password: string;
}

export interface AuthResponse {
  id: number;
  full_Name: string;
  email: string;
  role: string;
  avatarUrl?: string;
  token: string;
  refreshToken?: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = `${API_CONFIG.baseUrl}/auth`;
  private readonly TOKEN_KEY = 'auth_token';
  private readonly REFRESH_TOKEN_KEY = 'refresh_token';
  private readonly USER_KEY = 'currentUser';
  private refreshInFlight$: Observable<AuthResponse> | null = null;

  constructor(
    private http: HttpClient,
    private router: Router
  ) {}

  register(request: RegisterRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/register`, request)
      .pipe(
        tap(res => {
          this.setAuthData(res);
        }),
        catchError(error => {
          return throwError(() => error);
        })
      );
  }

  login(request: LoginRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/login`, request)
      .pipe(
        tap(res => {
          this.setAuthData(res);
        }),
        catchError(error => {
          return throwError(() => error);
        })
      );
  }

  loginWithGoogle(idToken: string): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/google`, { idToken })
      .pipe(
        tap(res => {
          this.setAuthData(res);
        }),
        catchError(error => {
          return throwError(() => error);
        })
      );
  }

  refreshToken(): Observable<AuthResponse> {
    const currentRefreshToken = this.getRefreshToken();
    if (!currentRefreshToken) {
      return throwError(() => new Error('No refresh token available'));
    }

    if (!this.refreshInFlight$) {
      this.refreshInFlight$ = this.http
        .post<AuthResponse>(`${this.apiUrl}/refresh`, { refreshToken: currentRefreshToken })
        .pipe(
          tap(res => this.setAuthData(res)),
          shareReplay(1),
          finalize(() => {
            this.refreshInFlight$ = null;
          })
        );
    }

    return this.refreshInFlight$;
  }

  logout(): void {
    const refreshToken = this.getRefreshToken();
    this.clearAuthData();

    if (refreshToken) {
      this.http.post(`${this.apiUrl}/logout`, { refreshToken }).subscribe({
        error: () => {}
      });
    }

    this.router.navigate(['']);
  }

  getToken(): string | null {
    return localStorage.getItem(this.TOKEN_KEY);
  }

  getRefreshToken(): string | null {
    return localStorage.getItem(this.REFRESH_TOKEN_KEY);
  }

  getCurrentUser(): AuthResponse | null {
    const user = localStorage.getItem(this.USER_KEY);
    return user ? JSON.parse(user) : null;
  }

  updateCurrentUserProfile(fullName: string, avatarUrl?: string | null): void {
    const current = this.getCurrentUser();
    if (!current) return;

    const updated: AuthResponse = {
      ...current,
      full_Name: fullName,
      avatarUrl: avatarUrl ?? undefined
    };
    localStorage.setItem(this.USER_KEY, JSON.stringify(updated));
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }

  isAdmin(): boolean {
    const user = this.getCurrentUser();
    return user?.role?.toLowerCase() === 'admin';
  }

  isStudent(): boolean {
    const user = this.getCurrentUser();
    return user?.role?.toLowerCase() === 'student';
  }

  private setAuthData(response: AuthResponse): void {
    localStorage.setItem(this.TOKEN_KEY, response.token);
    if (response.refreshToken) {
      localStorage.setItem(this.REFRESH_TOKEN_KEY, response.refreshToken);
    }
    localStorage.setItem(this.USER_KEY, JSON.stringify(response));
    localStorage.setItem('userId', response.id.toString());
    localStorage.setItem('user', JSON.stringify({ id: response.id }));
  }

  private clearAuthData(): void {
    localStorage.removeItem(this.TOKEN_KEY);
    localStorage.removeItem(this.REFRESH_TOKEN_KEY);
    localStorage.removeItem(this.USER_KEY);
    localStorage.removeItem('userId');
    localStorage.removeItem('user');
  }
}
