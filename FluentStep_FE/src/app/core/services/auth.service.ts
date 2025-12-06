import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap, catchError, throwError } from 'rxjs';
import { Router } from '@angular/router';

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
  token: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'https://localhost:7170/api/auth';
  private readonly TOKEN_KEY = 'auth_token';
  private readonly USER_KEY = 'currentUser';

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
          console.log('Login response:', res);
          this.setAuthData(res);
          console.log('Auth data saved. Current user:', this.getCurrentUser());
          console.log('Is Admin:', this.isAdmin());
        }),
        catchError(error => {
          console.error('Login error:', error);
          return throwError(() => error);
        })
      );
  }

  logout(): void {
    localStorage.removeItem(this.TOKEN_KEY);
    localStorage.removeItem(this.USER_KEY);
    this.router.navigate(['']);
  }

  getToken(): string | null {
    return localStorage.getItem(this.TOKEN_KEY);
  }

  getCurrentUser(): AuthResponse | null {
    const user = localStorage.getItem(this.USER_KEY);
    return user ? JSON.parse(user) : null;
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

    // Lưu token
    localStorage.setItem(this.TOKEN_KEY, response.token);

    // Lưu user
    localStorage.setItem(this.USER_KEY, JSON.stringify(response));

    // ⭐⭐ QUAN TRỌNG ⭐⭐
    // Thêm đúng format FE đang dùng
    localStorage.setItem("userId", response.id.toString());
    localStorage.setItem("user", JSON.stringify({ id: response.id }));

    console.log("Saved userId:", response.id);
  }
}
