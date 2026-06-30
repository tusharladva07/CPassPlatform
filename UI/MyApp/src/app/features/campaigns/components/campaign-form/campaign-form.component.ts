import { Component, OnInit } from '@angular/core';
import {
  FormBuilder,
  FormGroup,
  Validators
} from '@angular/forms';

import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';

import { CampaignService } from '../../services/campaign.service';
import { ApplicationService } from 'src/app/features/applications/services/application.service';
import { TemplateService } from 'src/app/features/templates/services/template.service';
import { ContactService } from 'src/app/features/contacts/services/contact.service';

@Component({
  selector: 'app-campaign-form',
  templateUrl: './campaign-form.component.html'
})
export class CampaignFormComponent implements OnInit {

  form!: FormGroup;

  applications: any[] = [];

  templates: any[] = [];

  contacts: any[] = [];

  channels = [
    {
      value: 'Email',
      name: 'Email'
    },
    {
      value: 'Sms',
      name: 'SMS'
    }
  ];

  constructor(
    private fb: FormBuilder,
    private campaignService: CampaignService,
    private applicationService: ApplicationService,
    private templateService: TemplateService,
    private contactService: ContactService,
    private router: Router,
    private toastr: ToastrService
  ) {
  }

  ngOnInit(): void {

    this.createForm();

    this.loadApplications();

    this.loadTemplates();

    this.loadContacts();
  }

  createForm(): void {

    this.form = this.fb.group({

      name: [
        '',
        Validators.required
      ],

      applicationId: [
        null,
        Validators.required
      ],

      templateId: [
        null,
        Validators.required
      ],

      channel: [
        'Email',
        Validators.required
      ],

      contactIds: [
        [],
        Validators.required
      ]
    });
  }

  loadApplications(): void {

    this.applicationService
      .getAll()
      .subscribe(x =>
        this.applications = x);
  }

  loadTemplates(): void {

    this.templateService
      .getAll()
      .subscribe(x =>
        this.templates = x);
  }

  loadContacts(): void {

    this.contactService
      .getAll()
      .subscribe(x =>
        this.contacts = x);
  }

  onContactsChanged(
    event: Event
  ): void {

    const select =
      event.target as HTMLSelectElement;

    const values =
      Array.from(select.selectedOptions)
        .map(x => Number(x.value));

    this.form
      .get('contactIds')
      ?.setValue(values);
  }

  save(): void {

    if (this.form.invalid) {

      this.form.markAllAsTouched();

      return;
    }

    this.campaignService
      .create(
        this.form.getRawValue()
      )
      .subscribe({

        next: () => {

          this.toastr.success(
            'Campaign created successfully');

          this.router.navigate([
            '/campaigns'
          ]);
        },

        error: error => {

          this.toastr.error(
            error.error?.message ??
            'Failed to create campaign');
        }
      });
  }

  back(): void {

    this.router.navigate([
      '/campaigns'
    ]);
  }

  get f() {

    return this.form.controls;
  }
}