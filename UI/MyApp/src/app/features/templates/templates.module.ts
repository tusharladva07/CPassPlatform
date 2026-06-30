import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormsModule,
  ReactiveFormsModule
} from '@angular/forms';

import { TemplatesRoutingModule }
  from './templates-routing.module';

import { TemplateListComponent }
  from './components/template-list/template-list.component';

import { TemplateFormComponent }
  from './components/template-form/template-form.component';

@NgModule({
  declarations: [
    TemplateListComponent,
    TemplateFormComponent
  ],
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    TemplatesRoutingModule
  ]
})
export class TemplatesModule { }