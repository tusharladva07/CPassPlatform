import { Component, OnInit } from '@angular/core';
import { ApiKey } from '../../models/api-key.model';
import { ApiKeyService } from '../../services/api-key.service';
import { ActivatedRoute } from '@angular/router';
import { Location } from '@angular/common';
import { NotificationService } from 'src/app/shared/services/notification.service';


@Component({
  selector: 'app-api-key-list',
  templateUrl: './api-key-list.component.html',
  styleUrls: ['./api-key-list.component.css']
})
export class ApiKeyListComponent implements OnInit {

   applicationId!: number;

  apiKeys: ApiKey[] = [];

  showModal = false;

  generatedKey = '';

  
  constructor(
    private route: ActivatedRoute,
    private apiKeyService: ApiKeyService,private location: Location,private notification: NotificationService

  ) {}
  ngOnInit(): void {
      this.applicationId =
      Number(
        this.route.snapshot.paramMap.get(
          'applicationId'
        )
      );

    this.loadApiKeys();
  }
  loadApiKeys() {
  this.apiKeyService
      .getByApplicationId(
        this.applicationId
      )
      .subscribe({

        next: response => {

          this.apiKeys = response;
        }
      });
  }

  copyApiKey(): void {

  navigator.clipboard.writeText(
    this.generatedKey
  );

 this.notification.success(
  'API Key copied.'
);
}

   openModal(): void {

    this.generatedKey = '';

    this.showModal = true;
  }

  goBack(): void {

  this.location.back();
}
  closeModal(): void {

    this.showModal = false;
      this.generatedKey = '';
  }

  createApiKey(
    request: any
  ): void {

    this.apiKeyService
      .create(
        this.applicationId,
        request
      )
      .subscribe({

        next: response => {

          this.generatedKey =
            response.apiKey;

          this.loadApiKeys();
        }
      });
  }

  revoke(
    apiKey: ApiKey
  ): void {

    if (
      !confirm(
        `Revoke ${apiKey.name}?`
      )
    ) {
      return;
    }

    this.apiKeyService
      .revoke(apiKey.id)
      .subscribe({

        next: () => {

          this.loadApiKeys();
        }
      });
  }
}
