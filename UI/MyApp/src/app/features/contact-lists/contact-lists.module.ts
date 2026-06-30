import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import {
  FormsModule,
  ReactiveFormsModule
} from '@angular/forms';

import {
  RouterModule,
  Routes
} from '@angular/router';

import {
  ContactListListComponent
} from './components/contact-list-list/contact-list-list.component';

import {
  ContactListFormComponent
} from './components/contact-list-form/contact-list-form.component';

const routes: Routes = [

  {
    path: '',
    component:
      ContactListListComponent
  },

  {
    path: 'create',
    component:
      ContactListFormComponent
  }
];

@NgModule({
  declarations: [
    ContactListListComponent,
    ContactListFormComponent
  ],
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    RouterModule.forChild(
      routes)
  ]
})
export class ContactListsModule {
}