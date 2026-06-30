import { Component, OnInit } from '@angular/core';
import {
  FormBuilder,
  FormGroup,
  Validators
} from '@angular/forms';

import {
  ActivatedRoute,
  Router
} from '@angular/router';

import { ToastrService } from 'ngx-toastr';

import { TemplateService }
  from '../../services/template.service';

@Component({
  selector: 'app-template-form',
  templateUrl: './template-form.component.html'
})
export class TemplateFormComponent
  implements OnInit {
previewResult: any = null;
  form!: FormGroup;

  id = 0;

  isEditMode = false;

  channels = [
    {
      name: 'Email'
    },
    {
      name: 'SMS'
    },
    {
      name: 'Whatsapp'
    }

  ];

  constructor(
    private fb: FormBuilder,
    private templateService: TemplateService,
    private route: ActivatedRoute,
    private router: Router,
    private toastr: ToastrService
  ) {
  }

  ngOnInit(): void {

    this.createForm();

    this.id = Number(
      this.route.snapshot.paramMap.get('id')
    );

    if (this.id) {

      this.isEditMode = true;

      this.loadTemplate();
    }
  }

  createForm(): void {

    this.form = this.fb.group({

      name: [
        '',
        Validators.required
      ],

      channel: [
        '',
        Validators.required
      ],

      subject: [
        '',
        Validators.required
      ],

      content: [
        '',
        Validators.required
      ],

      isActive: [true]
    });
  }
preview(): void {

  if (!this.id) {

    this.toastr.warning(
      'Save the template first.'
    );

    return;
  }

  this.templateService
    .preview({
      templateId: this.id
    })
    .subscribe({

      next: response => {

        this.previewResult =
          response;
      },

      error: () => {

        this.toastr.error(
          'Preview failed'
        );
      }
    });
}
  loadTemplate(): void {

    this.templateService
      .getById(this.id)
      .subscribe({

        next: response => {

  this.form.patchValue({

    name: response.name,

    channel: response.channel,

    subject: response.subject,

    content: response.content,

    isActive: response.isActive
  });
        },

        error: () => {

          this.toastr.error(
            'Failed to load template');

          this.router.navigate([
            '/templates'
          ]);
        }
      });
  }

  save(): void {

    if (this.form.invalid) {

      this.form.markAllAsTouched();

      return;
    }

    const request =
      this.form.getRawValue();

    const operation =
      this.isEditMode
        ? this.templateService.update(
            this.id,
            request)
        : this.templateService.create(
            request);

    operation.subscribe({

      next: () => {

        this.toastr.success(
          this.isEditMode
            ? 'Template updated successfully'
            : 'Template created successfully'
        );

        this.router.navigate([
          '/templates'
        ]);
      },

      error: error => {

        this.toastr.error(
          error.error?.message ??
          'Operation failed'
        );
      }
    });
  }

  back(): void {

    this.router.navigate([
      '/templates'
    ]);
  }

  get f() {

    return this.form.controls;
  }
}