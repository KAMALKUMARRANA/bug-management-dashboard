import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { ToastService } from '../services/toast.service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const toast = inject(ToastService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      let message = 'Something went wrong. Please try again.';
      if (error.status === 0)        message = 'Cannot connect to server.';
      else if (error.status === 404) message = error.error?.message ?? 'Not found.';
      else if (error.status === 400) message = error.error?.message ?? 'Invalid request.';
      else if (error.status >= 500)  message = 'Server error. Try again later.';
      toast.showError(message);
      return throwError(() => error);
    })
  );
};
