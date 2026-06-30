// features/api-keys/services/api-key.service.ts

import { environment } from "src/environments/environment";
import { CreateApiKeyRequest } from "../models/create-api-key-request.model";
import { ApiKey } from "../models/api-key.model";
import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";

@Injectable({
  providedIn: 'root'
})
export class ApiKeyService {

  private readonly apiUrl =
    `${environment.apiUrl}/api-keys`;

  constructor(
    private http: HttpClient
  ) {}

  getByApplicationId(
    applicationId: number
  ) {

    return this.http.get<ApiKey[]>(
      `${environment.apiUrl}/applications/${applicationId}/api-keys`
    );
  }

  create(
    applicationId: number,
    request: CreateApiKeyRequest
  ) {

    return this.http.post<any>(
      `${environment.apiUrl}/applications/${applicationId}/api-keys`,
      request
    );
  }

  revoke(
    id: number
  ) {

    return this.http.delete(
      `${this.apiUrl}/${id}`
    );
  }
}