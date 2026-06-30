import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormsModule,
  ReactiveFormsModule
} from '@angular/forms';

import { RouterModule, Routes } from '@angular/router';

import { CampaignListComponent }
from './components/campaign-list/campaign-list.component';

import { CampaignFormComponent }
from './components/campaign-form/campaign-form.component';

const routes: Routes = [

  {
    path: '',
    component: CampaignListComponent
  },

  {
    path: 'create',
    component: CampaignFormComponent
  }
];

@NgModule({
  declarations: [
    CampaignListComponent,
    CampaignFormComponent
  ],
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    RouterModule.forChild(routes)
  ]
})
export class CampaignsModule {
}