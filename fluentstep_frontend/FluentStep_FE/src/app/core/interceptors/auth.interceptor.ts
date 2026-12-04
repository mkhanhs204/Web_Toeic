import { HttpErrorResponse, HttpEvent, HttpInterceptorFn, HttpResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, map, switchMap, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';

const AUTH_SKIP_PATHS = ['/auth/login', '/auth/register', '/auth/refresh', '/auth/google', '/auth/logout'];

function shouldSkipRefresh(url: string): boolean {
  return AUTH_SKIP_PATHS.some((path) => url.includes(path));
}

function unwrapApiResponse(event: HttpEvent<unknown>): HttpEvent<unknown> {
  if (
    event instanceof HttpResponse &&
    event.body &&
    typeof event.body === 'object' &&
    'success' in event.body &&
    'data' in event.body
  ) {
    return event.clone({ body: (event.body as { data: unknown }).data });
  }
  return event;
}

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const token = authService.getToken();

  const authReq = token
    ? req.clone({
        setHeaders: {
          Authorization: `Bearer ${token}`
        }
      })
    : req;

  return next(authReq).pipe(
    catchError((error: unknown) => {
      if (
        error instanceof HttpErrorResponse &&
        error.status === 401 &&
        !shouldSkipRefresh(req.url) &&
        authService.getRefreshToken()
      ) {
        return authService.refreshToken().pipe(
          switchMap((res) => {
            const retriedReq = req.clone({
              setHeaders: {
                Authorization: `Bearer ${res.token}`
              }
            });
            return next(retriedReq);
          }),
          catchError((refreshErr) => {
            authService.logout();
            return throwError(() => refreshErr);
          })
        );
      }

      return throwError(() => error);
    }),
    map(unwrapApiResponse)
  );
};
