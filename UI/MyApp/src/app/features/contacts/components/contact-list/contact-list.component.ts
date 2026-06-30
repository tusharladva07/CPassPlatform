import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';

import { Contact } from '../../models/contact';
import { ContactService } from '../../services/contact.service';

@Component({
  selector: 'app-contact-list',
  templateUrl: './contact-list.component.html'
})
export class ContactListComponent implements OnInit {

  contacts: Contact[] = [];

  searchText = '';

  loading = false;

  constructor(
    private contactService: ContactService,
    private router: Router,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {

    this.loadContacts();
  }

  loadContacts(): void {

    this.loading = true;

    this.contactService
      .getAll(this.searchText)
      .subscribe({

        next: response => {

          this.contacts = response;

          this.loading = false;
        },

        error: () => {

          this.loading = false;

          this.toastr.error(
            'Failed to load contacts');
        }
      });
  }

  search(): void {

    this.loadContacts();
  }

  create(): void {

    this.router.navigate([
      '/contacts/create'
    ]);
  }

  edit(id: number): void {

    this.router.navigate([
      '/contacts',
      id,
      'edit'
    ]);
  }

  delete(id: number): void {

    if (!confirm(
      'Are you sure you want to delete this contact?'))
    {
      return;
    }

    this.contactService
      .delete(id)
      .subscribe({

        next: () => {

          this.toastr.success(
            'Contact deleted successfully');

          this.loadContacts();
        },

        error: () => {

          this.toastr.error(
            'Failed to delete contact');
        }
      });
  }
}