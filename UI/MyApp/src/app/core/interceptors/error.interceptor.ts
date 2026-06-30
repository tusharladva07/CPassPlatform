import {
  HttpErrorResponse,
  HttpEvent,
  HttpHandler,
  HttpInterceptor,
  HttpRequest
} from '@angular/common/http';

import { Injectable } from '@angular/core';
import { Router } from '@angular/router';

import { ToastrService } from 'ngx-toastr';

import {
  Observable,
  throwError
} from 'rxjs';

import { catchError } from 'rxjs/operators';

@Injectable()
export class ErrorInterceptor
  implements HttpInterceptor {

  constructor(
    private toastr: ToastrService,
    private router: Router
  ) {}

  intercept(
    request: HttpRequest<any>,
    next: HttpHandler
  ): Observable<HttpEvent<any>> {

    return next.handle(request)
      .pipe(

        catchError(
          (error: HttpErrorResponse) => {

            switch (error.status) {

              case 400:

                this.toastr.error(
                  error.error?.message ??
                  'Invalid request.'
                );

                break;

              case 401:

                this.toastr.error(
                  'Session expired.'
                );

                localStorage.clear();

                this.router.navigate([
                  '/login'
                ]);

                break;

              case 403:

                this.toastr.error(
                  'Access denied.'
                );

                break;

              case 404:

                this.toastr.error(
                  'Resource not found.'
                );

                break;

              case 500:

                this.toastr.error(
                  error.error?.message ??
                  'Internal server error.'
                );

                break;

              default:

                this.toastr.error(
                  'Something went wrong.'
                );

                break;
            }

            return throwError(
              () => error
            );
          }
        )
      );
  }
}