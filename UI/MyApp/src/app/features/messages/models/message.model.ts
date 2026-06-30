export interface MessageModel {
  id: number;
  application: string;
  channel: string;
  recipient: string;
  subject?: string;
  status: string;
  createdAt: string;
  sentAt?: string;
}