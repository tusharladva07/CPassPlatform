import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';

import { Observable } from 'rxjs';

import { environment } from 'src/environments/environment';

import { ContactList }
  from '../models/contact-list';

@Injectable({
  providedIn: 'root'
})
export class ContactListService {

  private apiUrl =
    `${environment.apiUrl}/contact-lists`;

  constructor(
    private http: HttpClient
  ) {
  }

  getAll():
    Observable<ContactList[]>
  {
    return this.http.get<
      ContactList[]
    >(this.apiUrl);
  }

  create(request: any) {

    return this.http.post(
      this.apiUrl,
      request);
  }

  delete(id: number) {

    return this.http.delete(
      `${this.apiUrl}/${id}`);
  }

  importCsv(
    id: number,
    file: File)
  {
    const formData =
      new FormData();

    formData.append(
      'file',
      file);

    return this.http.post(
      `${this.apiUrl}/${id}/import`,
      formData);
  }
}