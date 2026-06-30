import {
  Component,
  OnInit,
  ViewChild
} from '@angular/core';

import { User } from '../../models/user.model';
import { Location } from '@angular/common';

import { UserService }
from '../../services/user.service';

import { UserFormComponent }
from '../../components/user-form/user-form.component';
import { NotificationService } from 'src/app/shared/services/notification.service';

@Component({
  selector: 'app-user-list',
  templateUrl: './user-list.component.html'
})
export class UserListComponent
  implements OnInit {

  @ViewChild(UserFormComponent)
  userForm?: UserFormComponent;

  users: User[] = [];

  isLoading = false;

  showModal = false;

  isEditMode = false;

  isViewMode = false;

  selectedUser: User | null = null;

  constructor(
    private userService: UserService,private notification: NotificationService,private location: Location  
  ) { }

  ngOnInit(): void {

    this.loadUsers();
  }

  loadUsers(): void {

    this.isLoading = true;

    this.userService
      .getAll()
      .subscribe({

        next: response => {

          this.users = response;

          this.isLoading = false;
        },

        error: error => {

          this.notification.error('Failed to load users.');
          this.isLoading = false;
        }
      });
  }

  openCreateModal(): void {

    this.selectedUser = null;

    this.isEditMode = false;

    this.isViewMode = false;

    this.showModal = true;
  }

  openEditModal(
    user: User
  ): void {

    this.userService
      .getById(user.id)
      .subscribe({

        next: response => {

          this.selectedUser = response;

          this.isEditMode = true;

          this.isViewMode = false;

          this.showModal = true;
        }
      });
  }
goBack()
{
    this.location.back();
}
  openViewModal(
    user: User
  ): void {

    this.userService
      .getById(user.id)
      .subscribe({

        next: response => {

          this.selectedUser = response;

          this.isEditMode = false;

          this.isViewMode = true;

          this.showModal = true;
        }
      });
  }

  closeModal(): void {

    this.showModal = false;

    this.selectedUser = null;

    this.isEditMode = false;

    this.isViewMode = false;
  }

  saveUser(
    request: any
  ): void {

    const operation =
      this.isEditMode
        ? this.userService.update(
            this.selectedUser!.id,
            request
          )
        : this.userService.create(
            request
          );

    operation.subscribe({

      next: () => {

    this.notification.success(
      this.isEditMode
        ? 'User updated successfully.'
        : 'User created successfully.'
    );

    this.closeModal();

    this.loadUsers();
},

      error: error => {

        this.notification.error('Failed to save user.');

        const message =
          error.error?.message ?? '';

        if (
          message
            .toLowerCase()
            .includes('already exists')
        ) {

          this.userForm
            ?.setDuplicateEmailError(
              message
            );

          return;
        }

        this.notification.error('Failed to save user.');
      }
    });
  }

  deleteUser(
    user: User
  ): void {

    if (
      !confirm(
        `Delete ${user.email}?`
      )
    ) {
      return;
    }

    this.userService
      .delete(user.id)
      .subscribe({

        next: () => {

          this.notification.success('User deleted successfully.');
          this.loadUsers();
        }
      });
  }
}