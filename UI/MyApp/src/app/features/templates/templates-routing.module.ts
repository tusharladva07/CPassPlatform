import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { TemplateListComponent } from './components/template-list/template-list.component';
import { TemplateFormComponent } from './components/template-form/template-form.component';

const routes: Routes = [

  {
    path: '',
    component: TemplateListComponent
  },

  {
    path: 'create',
    component: TemplateFormComponent
  },

  {
    path: ':id/edit',
    component: TemplateFormComponent
  }
];

@NgModule({
  imports: [
    RouterModule.forChild(routes)
  ],
  exports: [
    RouterModule
  ]
})
export class TemplatesRoutingModule { }