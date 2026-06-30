import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';

import { Campaign } from '../../models/campaign';
import { CampaignService } from '../../services/campaign.service';

@Component({
  selector: 'app-campaign-list',
  templateUrl: './campaign-list.component.html'
})
export class CampaignListComponent implements OnInit {

  campaigns: Campaign[] = [];

  loading = false;

  constructor(
    private campaignService: CampaignService,
    private router: Router,
    private toastr: ToastrService
  ) {
  }

  ngOnInit(): void {

    this.loadCampaigns();
  }

  loadCampaigns(): void {

    this.loading = true;

    this.campaignService
      .getAll()
      .subscribe({

        next: response => {

          this.campaigns = response;

          this.loading = false;
        },

        error: () => {

          this.loading = false;

          this.toastr.error(
            'Failed to load campaigns');
        }
      });
  }

  create(): void {

    this.router.navigate([
      '/campaigns/create'
    ]);
  }

  run(id: number): void {

    if (!confirm(
      'Run this campaign?'))
    {
      return;
    }

    this.campaignService
      .run(id)
      .subscribe({

        next: () => {

          this.toastr.success(
            'Campaign started successfully');

          this.loadCampaigns();
        },

        error: error => {

          this.toastr.error(
            error.error?.message ??
            'Failed to run campaign');
        }
      });
  }

  getBadgeClass(
    status: string
  ): string {

    switch (status) {

      case 'Draft':
        return 'bg-secondary';

      case 'Running':
        return 'bg-warning';

      case 'Completed':
        return 'bg-success';

      case 'Failed':
        return 'bg-danger';

      default:
        return 'bg-info';
    }
  }
}