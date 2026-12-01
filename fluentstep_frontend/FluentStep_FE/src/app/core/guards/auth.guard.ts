import { inject } from '@angular/core';
import { Router, CanActivateFn } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const authGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.isLoggedIn()) {
    return true;
  }

  router.navigate(['/login'], { queryParams: { returnUrl: state.url } });
  return false;
};

export const adminGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  const isLoggedIn = authService.isLoggedIn();
  const isAdmin = authService.isAdmin();
  const currentUser = authService.getCurrentUser();

  console.log('Admin Guard Check:', {
    isLoggedIn,
    isAdmin,
    currentUser,
    role: currentUser?.role
  });

  if (isLoggedIn && isAdmin) {
    return true;
  }

  if (!isLoggedIn) {
    console.log('Not logged in, redirecting to login');
    router.navigate(['/login'], { queryParams: { returnUrl: state.url } });
  } else {
    console.log('Logged in but not admin, redirecting to home');
    router.navigate(['/']);
  }
  return false;
};

