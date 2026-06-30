import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { ContactFormComponent } from './components/contact-form/contact-form.component';
import { ContactListComponent } from './components/contact-list/contact-list.component';
import { FormsModule } from '@angular/forms';

const routes: Routes = [

  {
    path: '',
    component: ContactListComponent
  },

  {
    path: 'create',
    component: ContactFormComponent
  },

  {
    path: ':id/edit',
    component: ContactFormComponent
  }
];

@NgModule({
  imports: [
    RouterModule.forChild(routes)
  ],
  exports: [
    RouterModule,FormsModule
  ]
})
export class ContactsRoutingModule { }