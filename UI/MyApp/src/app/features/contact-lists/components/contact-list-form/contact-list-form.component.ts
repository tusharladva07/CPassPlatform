import {
  Component,
  OnInit
} from '@angular/core';

import {
  FormBuilder,
  Validators
} from '@angular/forms';

import {
  Router
} from '@angular/router';

import {
  ToastrService
} from 'ngx-toastr';

import {
  ContactService
} from '../../../contacts/services/contact.service';

import {
  ContactListService
} from '../../services/contact-list.service';

@Component({
  selector:
    'app-contact-list-form',

  templateUrl:
    './contact-list-form.component.html'
})
export class
ContactListFormComponent
implements OnInit {

  contacts: any[] = [];

  selectedFile?: File;

  form =
    this.fb.group({

      name: [
        '',
        Validators.required
      ],

      description: [''],

      contactIds: [[]]
    });

  constructor(
    private fb:
      FormBuilder,

    private contactService:
      ContactService,

    private service:
      ContactListService,

    private toastr:
      ToastrService,

    private router:
      Router
  ) {
  }

  ngOnInit(): void {

    this.contactService
      .getAll()
      .subscribe(
        x => this.contacts = x
      );
  }

  onFileChange(
    event: any
  ) {

    this.selectedFile =
      event.target.files[0];
  }

  save(): void {

    this.service
      .create(
        this.form.value
      )
      .subscribe({

        next: (id: any) => {

          if (
            this.selectedFile
          ) {

            this.service
              .importCsv(
                id,
                this.selectedFile
              )
              .subscribe(() => {

                this.toastr.success(
                  'Imported successfully');

                this.router.navigate([
                  '/contact-lists'
                ]);
              });

            return;
          }

          this.router.navigate([
            '/contact-lists'
          ]);
        }
      });
  }
}