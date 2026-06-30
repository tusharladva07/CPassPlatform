export interface DashboardStats {

  totalMessages: number;

  messagesToday: number;

  sentMessages: number;

  failedMessages: number;

  deliveryRate: number;

  activeApplications: number;
}

export interface ChannelBreakdown {

  channel: string;

  count: number;
}

export interface MessageTrend {

  date: string;

  count: number;
}