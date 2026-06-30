import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class DashboardService {

  private readonly apiUrl =
    `${environment.apiUrl}/dashboard`;

  constructor(
    private http: HttpClient
  ) { }

  getStats() {
    return this.http.get<any>(
      `${this.apiUrl}/stats`
    );
  }

  getChannelBreakdown() {
    return this.http.get<any[]>(
      `${this.apiUrl}/channel-breakdown`
    );
  }

  getMessagesOverTime() {
    return this.http.get<any[]>(
      `${this.apiUrl}/messages-over-time`
    );
  }
}