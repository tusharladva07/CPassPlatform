import {
  Component,
  EventEmitter,
  OnInit,
  Output
} from '@angular/core';

import {
  FormBuilder,
  Validators
} from '@angular/forms';

import { ToastrService }
from 'ngx-toastr';

import { MessageService }
from '../services/message.service';

import { ApplicationService }
from '../../applications/services/application.service';

@Component({
  selector: 'app-message-form',
  templateUrl: './message-form.component.html'
})
export class MessageFormComponent
implements OnInit {

  @Output()
  close =
    new EventEmitter<void>();

  applications: any[] = [];

  channels = [
    'Email',
    'Sms'
  ];

  form = this.fb.group({

    applicationId: [
      '',
      Validators.required
    ],

    channel: [
      '',
      Validators.required
    ],

    to: [''],

    subject: [''],

    body: [''],

    message: ['']
  });
  isSaving: boolean= false;

  constructor(
    private fb: FormBuilder,
    private toastr: ToastrService,
    private messageService: MessageService,
    private applicationService: ApplicationService
  ) { }

  ngOnInit(): void {

    this.loadApplications();

    this.form
      .get('channel')
      ?.valueChanges
      .subscribe(x =>
        this.updateValidators(x!)
      );
  }

  loadApplications(): void {

    this.applicationService
      .getAll()
      .subscribe({

        next: response => {

          this.applications = response;
        }
      });
  }

  updateValidators(
    channel: string
  ): void {

    const to =
      this.form.get('to');

    const subject =
      this.form.get('subject');

    const body =
      this.form.get('body');

    const message =
      this.form.get('message');

    to?.clearValidators();
    subject?.clearValidators();
    body?.clearValidators();
    message?.clearValidators();

    if (channel === 'Email') {

      to?.setValidators([
        Validators.required,
        Validators.email
      ]);

      subject?.setValidators([
        Validators.required
      ]);

      body?.setValidators([
        Validators.required
      ]);
    }

    if (channel === 'Sms') {

      to?.setValidators([
        Validators.required
      ]);

      message?.setValidators([
        Validators.required
      ]);
    }

    to?.updateValueAndValidity();
    subject?.updateValueAndValidity();
    body?.updateValueAndValidity();
    message?.updateValueAndValidity();
  }

  isInvalid(
    controlName: string
  ): boolean {

    const control =
      this.form.get(controlName);

    return !!(
      control &&
      control.invalid &&
      control.touched
    );
  }

  resetForm(): void {

    this.form.reset({
      applicationId: '',
      channel: ''
    });
  }

  save(): void {

    if (this.form.invalid) {

      this.form.markAllAsTouched();

      return;
    }
    this.isSaving = true;

    const value =
      this.form.getRawValue();

    if (value.channel === 'Email') {

      this.messageService
        .sendEmail({

          applicationId:
            value.applicationId,

          to:
            value.to,

          subject:
            value.subject,

          body:
            value.body
        })
        .subscribe({

          next: () => {

            this.toastr.success(
              'Email sent successfully.'
            );

            this.close.emit();
          },

                error: error => {

                    this.toastr.error(
                        error.error?.message ??
                        'Unable to send email.'
                    );

                    this.isSaving = false;
                },

                complete: () => {

                    this.isSaving = false;
                }
        });

      return;
    }

    this.messageService
      .sendSms({

        applicationId:
          value.applicationId,

        to:
          value.to,

        message:
          value.message
      })
      .subscribe({

        next: () => {

          this.toastr.success(
            'SMS sent successfully.'
          );

          this.close.emit();
        },

            error: error => {

                this.toastr.error(
                    error.error?.message ??
                    'Unable to send SMS.'
                );

                this.isSaving = false;
            },

            complete: () => {

                this.isSaving = false;
            }
      });
  }
}