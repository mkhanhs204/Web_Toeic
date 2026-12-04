import { AfterViewInit, Component, ElementRef, NgZone, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { AuthResponse, AuthService, LoginRequest } from '../../core/services/auth.service';
import { API_CONFIG } from '../../core/config/api.config';

declare global {
  interface Window {
    google?: {
      accounts?: {
        id?: {
          initialize: (config: { client_id: string; callback: (response: { credential?: string }) => void }) => void;
          renderButton: (parent: HTMLElement, options: Record<string, unknown>) => void;
        };
      };
    };
  }
}

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login implements AfterViewInit {
  @ViewChild('googleBtnContainer') googleBtnContainer?: ElementRef<HTMLDivElement>;

  loginRequest: LoginRequest = {
    Email: '',
    Password: ''
  };
  errorMessage: string = '';
  isLoading: boolean = false;
  readonly hasGoogleClientId: boolean = Boolean(API_CONFIG.googleClientId);

  constructor(
    private authService: AuthService,
    private router: Router,
    private ngZone: NgZone
  ) {}

  ngAfterViewInit(): void {
    this.initGoogleSignIn();
  }

  onSubmit(): void {
    if (!this.loginRequest.Email || !this.loginRequest.Password) {
      this.errorMessage = 'Please fill in all fields';
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';

    this.authService.login(this.loginRequest).subscribe({
      next: (response) => {
        this.isLoading = false;
        this.navigateByRole(response);
      },
      error: (error) => {
        this.isLoading = false;
        this.errorMessage = error.error?.message || 'Login failed. Please check your credentials.';
      }
    });
  }

  private initGoogleSignIn(): void {
    if (!this.hasGoogleClientId || !this.googleBtnContainer) {
      return;
    }

    const googleId = window.google?.accounts?.id;
    if (!googleId) {
      return;
    }

    googleId.initialize({
      client_id: API_CONFIG.googleClientId,
      callback: (response) => {
        if (response.credential) {
          this.ngZone.run(() => this.handleGoogleCredential(response.credential!));
        }
      }
    });

    googleId.renderButton(this.googleBtnContainer.nativeElement, {
      theme: 'outline',
      size: 'large',
      width: 340,
      text: 'continue_with'
    });
  }

  private handleGoogleCredential(idToken: string): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.authService.loginWithGoogle(idToken).subscribe({
      next: (response) => {
        this.isLoading = false;
        this.navigateByRole(response);
      },
      error: (error) => {
        this.isLoading = false;
        this.errorMessage = error.error?.message || 'Google sign-in failed.';
      }
    });
  }

  private navigateByRole(response: AuthResponse): void {
    if (response.role?.toLowerCase() === 'admin') {
      this.router.navigate(['/admin/dashboard']);
    } else {
      this.router.navigate(['/']);
    }
  }
}

