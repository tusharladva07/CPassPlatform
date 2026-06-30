import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { environment } from "src/environments/environment";
import { Role } from "../models/role.model";

@Injectable({
  providedIn: 'root'
})
export class RoleService {

  private readonly apiUrl =
    `${environment.apiUrl}/roles`;

  constructor(
    private http: HttpClient
  ) {}

  getAll() {
    return this.http.get<Role[]>(
      this.apiUrl
    );
  }
}