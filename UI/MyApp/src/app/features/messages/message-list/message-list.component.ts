import {
  Component,
  OnInit
} from '@angular/core';

import { MessageService }
from '../services/message.service';

import { MessageModel }
from '../models/message.model';
import { Location } from '@angular/common';
import { MessageLogModel } from '../models/message-log.model';

@Component({
  selector: 'app-message-list',
  templateUrl: './message-list.component.html'
})
export class MessageListComponent
implements OnInit {
showLogsModal = false;

selectedLogs: MessageLogModel[] = [];
  messages: MessageModel[] = [];

  showSendModal = false;

  constructor(
    private messageService: MessageService,private location:Location
  ) { }

  ngOnInit(): void {

    this.loadMessages();
  }

  loadMessages(): void {

    this.messageService
      .getAll()
      .subscribe({

        next: response => {

          this.messages = response;
          this.messages.forEach(msg => {
            msg.status = msg.status || 'Failed'; // Default status
          });
        }
      });
  }

  openSendModal(): void {

    this.showSendModal = true;
  }

  closeSendModal(): void {

    this.showSendModal = false;

    this.loadMessages();
  }
  goBack()
  {
    this.location.back();
  }
  viewLogs(
  messageId: number
): void {

  this.messageService
    .getLogs(messageId)
    .subscribe({

      next: response => {

        this.selectedLogs =
          response;

        this.showLogsModal =
          true;
      }
    });
}

closeLogsModal(): void {

  this.showLogsModal = false;

  this.selectedLogs = [];
}
}