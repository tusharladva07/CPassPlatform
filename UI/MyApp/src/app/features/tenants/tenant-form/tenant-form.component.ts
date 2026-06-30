import {
  Component,
  EventEmitter,
  Input,
  OnChanges,
  OnInit,
  Output,
  SimpleChanges
} from '@angular/core';

import {
  FormBuilder,
  FormGroup,
  Validators
} from '@angular/forms';

import { TenantService } from '../services/tenant.service';
import { Tenant } from '../models/Tenant .model';

@Component({
  selector: 'app-tenant-form',
  templateUrl: './tenant-form.component.html'
})
export class TenantFormComponent
  implements OnInit, OnChanges {

  @Input()tenant: Tenant| null= null;

  @Input()
  isEditMode = false;

  @Input()
  isViewMode = false;

  @Output()
  close = new EventEmitter<void>();

  form!: FormGroup;

  constructor(
    private fb: FormBuilder,
    private tenantService: TenantService
  ) {
        this.formsetup();

   }

  ngOnInit(): void {

  }
formsetup()
{
   this.form = this.fb.group({

  name: [
    '',
    Validators.required
  ],

  domain: [
    '',
    Validators.required
  ],

  adminEmail: [
    '',
    [
      Validators.required,
      Validators.email
    ]
  ],

  adminPassword: [
    '',
    [
      Validators.required,
      Validators.minLength(6)
    ]
  ],

  isActive: [true]
});
}
  ngOnChanges(
    changes: SimpleChanges
  ): void {

    if (!this.form) {
      return;
    }

    if (this.tenant) {

      this.form.patchValue({

        name: this.tenant.name,

        domain: this.tenant.domain,

        isActive: this.tenant.isActive
      });

      if (this.isViewMode) {

        this.form.disable();
      }
      else {

        this.form.enable();

        this.form
          .get('adminEmail')
          ?.disable();

        this.form
          .get('adminPassword')
          ?.disable();
      }
    }
    else {

      this.form.reset({

        name: '',
        domain: '',
        adminEmail: '',
        adminPassword: '',
        isActive: true
      });

      this.form.enable();

      this.form
        .get('adminEmail')
        ?.setValidators([
          Validators.required,
          Validators.email
        ]);

      this.form
        .get('adminPassword')
        ?.setValidators([
          Validators.required,
          Validators.minLength(6)
        ]);

      this.form
        .get('adminEmail')
        ?.updateValueAndValidity();

      this.form
        .get('adminPassword')
        ?.updateValueAndValidity();
    }
  }
isInvalid(controlName: string): boolean {

  const control =
    this.form.get(controlName);

  return !!(
    control &&
    control.invalid &&
    control.touched
  );
}
  save(): void {

    if (this.form.invalid) {

      this.form.markAllAsTouched();

      return;
    }

    if (this.isEditMode && this.tenant) {

      this.tenantService
        .update(
          this.tenant.id,
          {
            name: this.form.value.name,
            domain: this.form.value.domain,
            isActive: this.form.value.isActive
          }
        )
        .subscribe({
          next: () => {
            this.close.emit();
          }
        });

      return;
    }

    this.tenantService
      .create(this.form.getRawValue())
      .subscribe({
        next: () => {
          this.close.emit();
        }
      });
  }

  closeModal(): void {

    this.close.emit();
  }

  resetForm(): void {

    this.form.reset({
      isActive: true
    });
  }
}