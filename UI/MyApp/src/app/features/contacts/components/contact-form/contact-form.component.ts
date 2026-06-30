import { Component, OnInit } from '@angular/core';
import {
  FormBuilder,
  FormGroup,
  Validators
} from '@angular/forms';

import { ActivatedRoute, Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';

import { ContactService } from '../../services/contact.service';

@Component({
  selector: 'app-contact-form',
  templateUrl: './contact-form.component.html'
})
export class ContactFormComponent implements OnInit {

  form!: FormGroup;

  id = 0;

  isEditMode = false;

  saving = false;

  constructor(
    private fb: FormBuilder,
    private contactService: ContactService,
    private route: ActivatedRoute,
    private router: Router,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {

    this.createForm();

    this.id =
      Number(
        this.route.snapshot.paramMap.get('id')
      );

    if (this.id) {

      this.isEditMode = true;

      this.loadContact();
    }
  }

  createForm(): void {

    this.form = this.fb.group({

      name: [
        '',
        [
          Validators.required,
          Validators.maxLength(100)
        ]
      ],

      email: [
        '',
        [
          Validators.required,
          Validators.email
        ]
      ],

      phoneNumber: [
        '',
        [
          Validators.required,
          Validators.maxLength(20)
        ]
      ],

      tags: [''],

      isActive: [true]
    });
  }

  loadContact(): void {

    this.contactService
      .getById(this.id)
      .subscribe({

        next: response => {

          this.form.patchValue(response);
        },

        error: () => {

          this.toastr.error(
            'Failed to load contact');

          this.router.navigate([
            '/contacts'
          ]);
        }
      });
  }

  save(): void {

    if (this.form.invalid) {

      this.form.markAllAsTouched();

      return;
    }

    this.saving = true;

    const request =
      this.form.getRawValue();

    const successMessage =
      this.isEditMode
        ? 'Contact updated successfully'
        : 'Contact created successfully';

    const subscriber = {
      next: () => {
        this.toastr.success(successMessage);

        this.router.navigate([
          '/contacts'
        ]);
      },

      error: () => {

        this.saving = false;

        this.toastr.error(
          'Operation failed');
      }
    };

    if (this.isEditMode) {
      this.contactService.update(
        this.id,
        request)
        .subscribe(subscriber);
    } else {
      this.contactService.create(
        request)
        .subscribe(subscriber);
    }
  }

  back(): void {

    this.router.navigate([
      '/contacts'
    ]);
  }

  get f() {

    return this.form.controls;
  }
}