import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from 'src/environments/environment';
import { Contact } from '../models/contact';

@Injectable({
  providedIn: 'root'
})
export class ContactService {

  private readonly apiUrl =
    `${environment.apiUrl}/contacts`;

  constructor(
    private http: HttpClient
  ) { }

  getAll(search?: string): Observable<Contact[]> {

    let params = new HttpParams();

    if (search) {

      params = params.set('search', search);
    }

    return this.http.get<Contact[]>(
      this.apiUrl,
      { params });
  }

  getById(id: number): Observable<Contact> {

    return this.http.get<Contact>(
      `${this.apiUrl}/${id}`);
  }

  create(request: any): Observable<number> {

    return this.http.post<number>(
      this.apiUrl,
      request);
  }

  update(
    id: number,
    request: any
  ): Observable<void> {

    return this.http.put<void>(
      `${this.apiUrl}/${id}`,
      request);
  }

  delete(id: number): Observable<void> {

    return this.http.delete<void>(
      `${this.apiUrl}/${id}`);
  }
}