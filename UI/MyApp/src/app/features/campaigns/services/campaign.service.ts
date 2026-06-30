import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';

import { Observable } from 'rxjs';

import { environment } from 'src/environments/environment';

import { Campaign } from '../models/campaign';

@Injectable({
  providedIn: 'root'
})
export class CampaignService {

  private apiUrl =
    `${environment.apiUrl}/campaigns`;

  constructor(
    private http: HttpClient
  ) {
  }

  getAll(): Observable<Campaign[]> {

    return this.http.get<Campaign[]>(
      this.apiUrl);
  }

  getById(id: number) {

    return this.http.get(
      `${this.apiUrl}/${id}`);
  }

  create(request: any) {

    return this.http.post(
      this.apiUrl,
      request);
  }

  run(id: number) {

    return this.http.post(
      `${this.apiUrl}/${id}/run`,
      {});
  }
}