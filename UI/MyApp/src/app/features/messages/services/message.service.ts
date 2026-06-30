import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { environment } from "src/environments/environment";
import { MessageModel } from "../models/message.model";

@Injectable({
  providedIn: 'root'
})
export class MessageService {

  private apiUrl =
    `${environment.apiUrl}/messages`;

  constructor(
    private http: HttpClient
  ) { }

  getAll() {
    return this.http.get<MessageModel[]>(
      this.apiUrl
    );
  }

  getLogs(id: number) {
    return this.http.get<any[]>(
      `${this.apiUrl}/${id}/logs`
    );
  }

  sendEmail(request: any) {
    return this.http.post(
      `${this.apiUrl}/email`,
      request
    );
  }

  sendSms(request: any) {
    return this.http.post(
      `${this.apiUrl}/sms`,
      request
    );
  }
}