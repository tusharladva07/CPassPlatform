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
  Validators
} from '@angular/forms';

import { User } from '../../models/user.model';
import { Role } from '../../models/role.model';
import { UserService } from '../../services/user.service';

@Component({
  selector: 'app-user-form',
  templateUrl: './user-form.component.html'
})
export class UserFormComponent
  implements OnInit, OnChanges {

  @Input()
  user: User | null = null;

  @Input()
  isViewMode = false;

  @Output()
  save = new EventEmitter<any>();

  roles: Role[] = [];

  serverError = '';

  constructor(
    private fb: FormBuilder,
    private userService: UserService
  ) { }

  form = this.fb.group({

    firstName: this.fb.nonNullable.control(
      '',
      [
        Validators.required,
        Validators.maxLength(50)
      ]
    ),

    lastName: this.fb.nonNullable.control(
      '',
      [
        Validators.required,
        Validators.maxLength(50)
      ]
    ),

    email: this.fb.nonNullable.control(
      '',
      [
        Validators.required,
        Validators.email
      ]
    ),

    password: this.fb.nonNullable.control(
      '',
      []
    ),

    roleIds: this.fb.nonNullable.control<number[]>(
      [],
      [
        control =>
          control.value.length > 0
            ? null
            : { noRoles: true }
      ]
    )
  });

  ngOnInit(): void {

    this.loadRoles();
  }

  ngOnChanges(
    changes: SimpleChanges
  ): void {

    this.serverError = '';

    if (this.user) {

      this.form.reset({
        firstName: this.user.firstName,
        lastName: this.user.lastName,
        email: this.user.email,
        password: '',
        roleIds: [...this.user.roleIds]
      });

      this.form.controls.password
        .clearValidators();

      this.form.controls.email.disable();
    }
    else {

      this.form.reset({
        firstName: '',
        lastName: '',
        email: '',
        password: '',
        roleIds: []
      });

      this.form.controls.password
        .setValidators([
          Validators.required,
          Validators.minLength(8)
        ]);

      this.form.controls.email.enable();
    }

    this.form.controls.password
      .updateValueAndValidity();

    if (this.isViewMode) {

      this.form.disable();
    }
    else {

      this.form.enable();

      if (this.user) {
        this.form.controls.email.disable();
      }
    }
  }

  loadRoles(): void {

    this.userService
      .getRoles()
      .subscribe({

        next: response => {

          this.roles = response;
        }
      });
  }

  onRoleChanged(
    event: Event,
    roleId: number
  ): void {

    if (this.isViewMode) {
      return;
    }

    const checked =
      (event.target as HTMLInputElement)
        .checked;

    const roleIds = [
      ...this.form.controls.roleIds.value
    ];

    if (checked &&
      !roleIds.includes(roleId)) {

      roleIds.push(roleId);
    }

    if (!checked) {

      const index =
        roleIds.indexOf(roleId);

      if (index > -1) {

        roleIds.splice(index, 1);
      }
    }

    this.form.controls.roleIds
      .setValue(roleIds);

    this.form.controls.roleIds
      .markAsTouched();
  }

  submit(): void {

    this.serverError = '';

    if (this.form.invalid) {

      this.form.markAllAsTouched();

      return;
    }

    const request = {

      ...this.form.getRawValue(),

      email:
        this.user?.email ??
        this.form.controls.email.value
    };

    this.save.emit(request);
  }

  resetForm(): void {

    if (this.user) {

      this.ngOnChanges(
        {} as SimpleChanges
      );

      return;
    }

    this.form.reset({
      firstName: '',
      lastName: '',
      email: '',
      password: '',
      roleIds: []
    });
  }

  setDuplicateEmailError(
    message: string
  ): void {

    this.serverError = message;

    this.form.controls.email
      .setErrors({
        duplicate: true
      });
  }
}