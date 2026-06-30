import {
  Component,
  OnInit
} from '@angular/core';

import {
  Router
} from '@angular/router';

import {
  ToastrService
} from 'ngx-toastr';

import {
  ContactList
} from '../../models/contact-list';

import {
  ContactListService
} from '../../services/contact-list.service';

@Component({
  selector:
    'app-contact-list-list',

  templateUrl:
    './contact-list-list.component.html'
})
export class
ContactListListComponent
implements OnInit {

  lists:
    ContactList[] = [];

  constructor(
    private service:
      ContactListService,

    private router:
      Router,

    private toastr:
      ToastrService
  ) {
  }

  ngOnInit(): void {

    this.load();
  }

  load(): void {

    this.service
      .getAll()
      .subscribe(
        x => this.lists = x
      );
  }

  create(): void {

    this.router.navigate([
      '/contact-lists/create'
    ]);
  }

  delete(
    id: number
  ): void {

    if (!confirm(
      'Delete this list?'))
    {
      return;
    }

    this.service
      .delete(id)
      .subscribe({

        next: () => {

          this.toastr.success(
            'Deleted successfully');

          this.load();
        }
      });
  }
}