import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from 'src/environments/environment';
import { Template } from '../models/template';

@Injectable({
  providedIn: 'root'
})
export class TemplateService {

  private readonly apiUrl =
    `${environment.apiUrl}/templates`;

  constructor(
    private http: HttpClient
  ) { }

  getAll(): Observable<Template[]> {

    return this.http.get<Template[]>(
      this.apiUrl);
  }

  getById(id: number): Observable<Template> {

    return this.http.get<Template>(
      `${this.apiUrl}/${id}`);
  }

  create(request: any) {

    return this.http.post(
      this.apiUrl,
      request);
  }

  update(
    id: number,
    request: any
  ) {

    return this.http.put(
      `${this.apiUrl}/${id}`,
      request);
  }

  delete(id: number) {

    return this.http.delete(
      `${this.apiUrl}/${id}`);
  }
  preview(request: any) {

  return this.http.post<any>(
    `${this.apiUrl}/preview`,
    request
  );
}
}