import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment }
from '../../../environments/environment';
import { LoginResponse } from 'src/app/features/auth/models/login-response.model';
import { LoginRequest } from 'src/app/features/auth/models/login-request.model';
import { TokenService } from './token.service';


@Injectable({
  providedIn: 'root'
})
export class AuthService {

  constructor(
    private http: HttpClient,private tokenService: TokenService
  ) {}

  login(
    request: LoginRequest
  ): Observable<LoginResponse> {

    return this.http.post<LoginResponse>(
      `${environment.apiUrl}/auth/login`,
      request
    );
  }
refreshToken() {

  const refreshToken =
    this.tokenService.getRefreshToken();

  return this.http.post<LoginResponse>(
    `${environment.apiUrl}/auth/refresh`,
    {
      refreshToken
    }
  );
}

logout(): void {

  const refreshToken =
    this.tokenService.getRefreshToken();

  if (refreshToken) {

    this.http.post(
      `${environment.apiUrl}/auth/logout`,
      {
        refreshToken
      }
    ).subscribe();
  }

  this.tokenService.clear();
}
getCurrentUser() {

  return this.tokenService.getUser();
}
hasRole(role: string): boolean {

  const user =
    this.getCurrentUser();

  if (!user) {
    return false;
  }

  return user.roles.includes(role);
}
}