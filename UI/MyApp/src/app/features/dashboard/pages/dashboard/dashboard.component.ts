import { Component, OnDestroy, OnInit } from '@angular/core';
import { ChannelBreakdown, DashboardStats, MessageTrend } from '../../models/DashboardStats';
import { DashboardService } from '../../services/dashboard.service';
import { ChartConfiguration } from 'chart.js/dist/types/index';
import { interval, startWith, Subscription } from 'rxjs';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit, OnDestroy {
private refreshSubscription?: Subscription;
  stats: DashboardStats = {
    totalMessages: 0,
    messagesToday: 0,
    sentMessages: 0,
    failedMessages: 0,
    deliveryRate: 0,
    activeApplications: 0
  };

  channelData: any[] = [];

  trendData: any[] = [];

  isLoading = false;
  pieChartData:
    ChartConfiguration<'pie'>['data'] = {

      labels: [],

      datasets: [
        {
          data: []
        }
      ]
    };

  lineChartData:
    ChartConfiguration<'line'>['data'] = {

      labels: [],

      datasets: [
        {
          label: 'Messages',
          data: [],
          tension: 0.3
        }
      ]
    };
  constructor(
    private dashboardService: DashboardService) { }

  ngOnInit(): void {
this.loadDashboard(); 
  }
  loadDashboard(): void {
    this.stats = {
      totalMessages: 0,
      messagesToday: 0,
      sentMessages: 0,
      failedMessages: 0,
      deliveryRate: 0,
      activeApplications: 0
    };
this.refreshSubscription = interval(60000)
  .pipe(startWith(0))
  .subscribe({
    next: () => {
      console.log('Refreshing data...', new Date());

      this.loadStats();
      this.loadChannelBreakdown();
      this.loadMessageTrend();
    },
    error: err => {
      console.error(err);
    }
  });
  }
  ngOnDestroy(): void {

    this.refreshSubscription?.unsubscribe();
  }
  loadStats(): void {

    this.dashboardService
      .getStats()
      .subscribe({

        next: response => {

          this.stats = response;
        }
      });
  }

  loadChannelBreakdown(): void {

    this.dashboardService
      .getChannelBreakdown()
      .subscribe({

        next: (
          response:
            ChannelBreakdown[]
        ) => {

          this.pieChartData = {

            labels:
              response.map(
                x => x.channel
              ),

            datasets: [
              {
                data:
                  response.map(
                    x => x.count
                  )
              }
            ]
          };
        }
      });
  }

  loadMessageTrend(): void {

    this.dashboardService
      .getMessagesOverTime()
      .subscribe({

        next: (
          response:
            MessageTrend[]
        ) => {

          this.lineChartData = {

            labels:
              response.map(
                x => x.date
              ),

            datasets: [
              {
                label: 'Messages',

                data:
                  response.map(
                    x => x.count
                  ),

                tension: 0.4
              }
            ]
          };
        }
      });
  }
}
