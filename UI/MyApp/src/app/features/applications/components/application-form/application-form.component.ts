import { Component, EventEmitter, Input, OnChanges, OnInit, Output, SimpleChanges } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { Application_scopes } from '../../constants/application-scopes';
import { Application } from '../../models/application.model';
import { ApplicationProvider } from '../../models/create-application';
import { Provider } from 'src/app/features/providers/models/provider';
import { ProviderService } from 'src/app/features/providers/services/provider.service';



@Component({
  selector: 'app-application-form',
  templateUrl: './application-form.component.html'
})
export class ApplicationFormComponent implements OnChanges,OnInit {
@Input()application?: Application | null;
@Input()
isViewMode = false;
emailProviders: Provider[] = [];

smsProviders: Provider[] = [];
  @Output()
  save = new EventEmitter<any>();
providers!: ApplicationProvider[];
  scopes = Application_scopes;
  serverError: string = '';

  constructor(
    private fb: FormBuilder,private providerService:ProviderService
  ) {}
  ngOnInit(): void {
    this.loadProviders();
  }
ngOnChanges(
  changes: SimpleChanges
): void {
if (this.isViewMode) {

    this.form.disable();

} else {

    this.form.enable();
}
  if (this.application) {

const emailProvider =
    this.application.providers.find(x =>
            x.channel === 'Email') ;

const smsProvider =
    this.application.providers
        ?.find(x =>
            x.channel === 'Sms');

this.form.patchValue({

    name:
        this.application.name,

    description:
        this.application.description,
    scopes:
        [...this.application.scopes],
    emailProviderId:
        emailProvider?.providerId ?? null,

    smsProviderId:
        smsProvider?.providerId ?? null
});

    return;
  }

  this.form.reset({
    name: '',
    description: '',
    scopes: []
  });
}
loadProviders(): void {

    this.providerService
        .getAll()
        .subscribe({

            next: response => {

                this.emailProviders =
                    response.filter(
                        x => x.type === 'Email'
                    );

                this.smsProviders =
                    response.filter(
                        x => x.type === 'Sms'
                    );
            }
        });
}

  form = this.fb.group({
    name: [
      '',
      [
        Validators.required,
        Validators.maxLength(100)
      ]
    ],

    description: [''],
    emailProviderId:
        this.fb.control<number | null>(null),

    smsProviderId:
        this.fb.control<number | null>(null),
  scopes: this.fb.nonNullable.control<string[]>(
    [],
    [
      control =>
        control.value.length > 0
          ? null
          : { noScopesSelected: true }
    ]
  )
  });

  onScopeChanged(
    event: Event,
    scope: string
  ): void {

    const checked =
      (event.target as HTMLInputElement)
      .checked;

    const currentScopes:string[] =
      [...this.form.value.scopes!];

    if (checked) {

      currentScopes.push(scope);
    }
    else {

      const index =
        currentScopes.indexOf(scope);

      if (index >= 0) {

        currentScopes.splice(index, 1);
      }
    }

    this.form.patchValue({
      scopes: currentScopes
    });
  }

resetForm(): void {

  if (this.application) {

    // Edit mode → restore original values
    this.form.patchValue({
      name: this.application.name,
      description: this.application.description ?? '',
      scopes: [...this.application.scopes]
    });

    return;
  }

  // Create mode → clear everything
  this.form.reset({
    name: '',
    description: '',
    scopes: []
  });
}
  submit(): void {

    if (this.form.invalid) {

      this.form.markAllAsTouched();

      return;
    }
providers: [
    {
        providerId: this.form.value.emailProviderId,
        channel: 'Email',
        isDefault: true
    },
    {
        providerId: this.form.value.smsProviderId,
        channel: 'Sms',
        isDefault: true
    }
]
const value = this.form.getRawValue();

const request = {

    name: value.name,

    description: value.description,
    scopes: value.scopes,
    providers: new Array<ApplicationProvider>(),
};
if (value.emailProviderId) {

    request.providers.push({

        providerId:
            Number(value.emailProviderId),

        channel: 'Email',

        isDefault: true
    });
}
if (value.smsProviderId) {

    request.providers.push({

        providerId:
            Number(value.smsProviderId),

        channel: 'Sms',

        isDefault: true
    });
}
    this.save.emit(

      request
    );
  }
  setServerError(
  message: string
): void {

  this.serverError = message;

  this.form.controls.name.setErrors({
    duplicate: true
  });
}
}
