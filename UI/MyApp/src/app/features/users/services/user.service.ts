import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { environment } from "src/environments/environment";
import { UpdateUserRequest } from "../models/update-user-request.model";
import { User } from "../models/user.model";
import { CreateUserRequest } from "../models/create-user-request.model";
import { Role } from "../models/role.model";

@Injectable({
  providedIn: 'root'
})
export class UserService {

  private readonly apiUrl =
    `${environment.apiUrl}/users`;

  constructor(
    private http: HttpClient
  ) { }

  getAll() {
    return this.http.get<User[]>(
      this.apiUrl
    );
  }

  getById(id: number) {
    return this.http.get<User>(
      `${this.apiUrl}/${id}`
    );
  }

  create(request: CreateUserRequest) {
    return this.http.post(
      this.apiUrl,
      request
    );
  }

  update(
    id: number,
    request: UpdateUserRequest
  ) {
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
  getRoles() {

  return this.http.get<Role[]>(
    `${this.apiUrl}/roles`
  );
}
}