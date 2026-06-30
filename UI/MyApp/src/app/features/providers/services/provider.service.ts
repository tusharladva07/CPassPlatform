import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Provider } from "../models/provider";

import { environment } from "src/environments/environment";

@Injectable({
  providedIn: 'root'
})
export class ProviderService {

  private apiUrl =
    `${environment.apiUrl}/providers`;

  constructor(
    private http: HttpClient
  ) {}

  getAll() {
    return this.http.get<Provider[]>(
      this.apiUrl
    );
  }

  getById(id: number) {
    return this.http.get<Provider>(
      `${this.apiUrl}/${id}`
    );
  }

  create(request: any) {
    return this.http.post(
      this.apiUrl,
      request
    );
  }

  update(id: number, request: any) {
    return this.http.put(
      `${this.apiUrl}/${id}`,
      request
    );
  }

  delete(id: number) {
    return this.http.delete(
      `${this.apiUrl}/${id}`
    );
  }

  testConnection(id: number) {
    return this.http.post(
      `${this.apiUrl}/${id}/test`,
      {}
    );
  }
}