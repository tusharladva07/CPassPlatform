import { Injectable } from '@angular/core';
import { User } from 'src/app/features/auth/models/user.model';

@Injectable({
  providedIn: 'root'
})
export class TokenService {

  private readonly ACCESS_TOKEN = 'access_token';
  private readonly REFRESH_TOKEN = 'refresh_token';
  private readonly USER = 'user';

  setTokens(
    accessToken: string,
    refreshToken: string
  ): void {

    localStorage.setItem(
      this.ACCESS_TOKEN,
      accessToken
    );

    localStorage.setItem(
      this.REFRESH_TOKEN,
      refreshToken
    );
  }

  getAccessToken(): string | null {
    return localStorage.getItem(
      this.ACCESS_TOKEN
    );
  }

  getRefreshToken(): string | null {
    return localStorage.getItem(
      this.REFRESH_TOKEN
    );
  }

  setUser(user: User): void {
    localStorage.setItem(
      this.USER,
      JSON.stringify(user)
    );
  }

  getUser(): User | null {
    const user =
      localStorage.getItem(this.USER);

    return user
      ? JSON.parse(user)
      : null;
  }

  clear(): void {
    localStorage.clear();
  }

  isLoggedIn(): boolean {
    return !!this.getAccessToken();
  }
}