import { Component, EventEmitter, Output } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';

@Component({
  selector: 'app-api-key-form',
  templateUrl: './api-key-form.component.html'
})
export class ApiKeyFormComponent {

  @Output()
  save = new EventEmitter<any>();

  constructor(
    private fb: FormBuilder
  ) { }

  form = this.fb.group({
    name: this.fb.nonNullable.control(
      '',
      [
        Validators.required,
        Validators.maxLength(100)
      ]
    )
  });

  submit(): void {

    if (this.form.invalid) {

      this.form.markAllAsTouched();

      return;
    }

    this.save.emit(
      this.form.getRawValue()
    );
  }

  resetForm(): void {

    this.form.reset({
      name: ''
    });
  }
}