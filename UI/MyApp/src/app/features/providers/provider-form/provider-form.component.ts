import {
  Component,
  EventEmitter,
  Input,
  OnChanges,
  Output,
  SimpleChanges
} from '@angular/core';

import {
  FormArray,
  FormBuilder,
  FormGroup,
  Validators
} from '@angular/forms';

import { ToastrService } from 'ngx-toastr';

import { Provider } from "../models/provider";
import { ProviderService } from '../services/provider.service';

@Component({
  selector: 'app-provider-form',
  templateUrl: './provider-form.component.html'
})
export class ProviderFormComponent
  implements OnChanges {

  @Input() provider?: Provider;

  @Input() isEditMode = false;

  @Input() isViewMode = false;

  @Output() close =
    new EventEmitter<void>();

  form: FormGroup;

  providerTypes = [
    'Email',
    'Sms',
    'WhatsApp',
    'PushNotification'
  ];

  constructor(
    private fb: FormBuilder,
    private providerService: ProviderService,
    private toastr: ToastrService
  ) {

    this.form = this.fb.group({

      name: [
        '',
        Validators.required
      ],

      type: [
        '',
        Validators.required
      ],

      isActive: [true],

      settings: this.fb.array([])
    });
  }

  ngOnChanges(
    changes: SimpleChanges
  ): void {

    this.resetForm();

    if (!this.provider) {
      return;
    }

    this.providerService
      .getById(this.provider.id)
      .subscribe({

        next: provider => {

          this.form.patchValue({

            name: provider.name,

            type: provider.type,

            isActive: provider.isActive
          });

          provider.settings
            .forEach(setting => {

              this.settings.push(
                this.createSettingGroup(
                  setting
                )
              );
            });

          if (this.isViewMode) {
            this.form.disable();
          }
        }
      });
  }

  get settings(): FormArray {

    return this.form.get(
      'settings'
    ) as FormArray;
  }

  createSettingGroup(
    setting?: any
  ): FormGroup {

    return this.fb.group({

      key: [
        setting?.key ?? '',
        Validators.required
      ],

      value: [
        setting?.value ?? '',
        Validators.required
      ],

      isSecret: [
        setting?.isSecret ?? false
      ]
    });
  }

  addSetting(): void {

    this.settings.push(
      this.createSettingGroup()
    );
  }

  removeSetting(
    index: number
  ): void {

    this.settings.removeAt(index);
  }

  save(): void {

    if (this.form.invalid) {

      this.form.markAllAsTouched();

      return;
    }

    const payload =
      this.form.getRawValue();

    if (
      this.isEditMode &&
      this.provider
    ) {

      this.providerService
        .update(
          this.provider.id,
          payload
        )
        .subscribe({

          next: () => {

            this.toastr.success(
              'Provider updated.'
            );

            this.close.emit();
          }
        });

      return;
    }

    this.providerService
      .create(payload)
      .subscribe({

        next: () => {

          this.toastr.success(
            'Provider created.'
          );

          this.close.emit();
        }
      });
  }

  resetForm(): void {

    this.form.reset({

      name: '',

      type: '',

      isActive: true
    });

    this.settings.clear();

    this.form.enable();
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
}