import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { environment } from "src/environments/environment";
import { CreateTenantRequest, Tenant, UpdateTenantRequest } from "../models/Tenant .model";

@Injectable({
  providedIn: 'root'
})
export class TenantService {

  private apiUrl =
    `${environment.apiUrl}/admin/tenants`;

  constructor(
    private http: HttpClient
  ) { }

  getAll() {
    return this.http.get<any>(
      this.apiUrl
    );
  }

  getById(id: number) {
    return this.http.get<Tenant>(
      `${this.apiUrl}/${id}`
    );
  }

  create(request: CreateTenantRequest) {
    return this.http.post(
      this.apiUrl,
      request
    );
  }

  update(
    id: number,
    request: UpdateTenantRequest
  ) {
    return this.http.put(
      `${this.apiUrl}/${id}`,
      request
    );
  }

  disable(id: number) {
    return this.http.patch(
      `${this.apiUrl}/${id}/disable`,
      {}
    );
  }
}