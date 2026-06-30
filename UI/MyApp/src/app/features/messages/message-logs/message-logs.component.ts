import {
  Component,
  EventEmitter,
  Input,
  Output
} from '@angular/core';

import { MessageLogModel }
from '../models/message-log.model';

@Component({
  selector: 'app-message-logs',
  templateUrl: './message-logs.component.html'
})
export class MessageLogsComponent {

  @Input()
  logs: MessageLogModel[] = [];

  @Output()
  close =
    new EventEmitter<void>();

  getStatusClass(
    status: string
  ): string {

    switch (status) {

      case 'Sent':
        return 'success';

      case 'Failed':
        return 'danger';

      case 'Pending':
        return 'warning';

      default:
        return 'secondary';
    }
  }
}