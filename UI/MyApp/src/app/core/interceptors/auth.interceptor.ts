import { Injectable } from '@angular/core';
import {
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpInterceptor
} from '@angular/common/http';
import { Observable } from 'rxjs';
import { TokenService } from '../services/token.service';

@Injectable()
export class AuthInterceptor implements HttpInterceptor {

  constructor(
    private tokenService: TokenService
  ) { }
  intercept(request: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {

     if (request.url.includes('/auth/login') ||request.url.includes('/auth/refresh')) {
    return next.handle(request);
  }

    const token =
      this.tokenService.getAccessToken();

    if (!token) {
      return next.handle(request);
    }

    const clonedRequest =
      request.clone({
        setHeaders: {
          Authorization: `Bearer ${token}`
        }
      });

    return next.handle(clonedRequest);
  }
}
