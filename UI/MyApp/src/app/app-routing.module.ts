import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { MainLayoutComponent } from './layouts/main-layout/main-layout.component';
import { LoginComponent } from './features/auth/login/login.component';
import { AuthLayoutComponent } from './layouts/auth-layout/auth-layout.component';
import { authGuard } from './core/guards/auth.guard';
import { loginGuard } from './core/guards/login.guard';
import { ApplicationListComponent } from './features/applications/pages/application-list/application-list.component';
import { ApiKeyListComponent } from './features/api-keys/pages/api-key-list/api-key-list.component';
import { DashboardComponent } from './features/dashboard/pages/dashboard/dashboard.component';
import { UserListComponent } from './features/users/pages/user-list/user-list.component';
import { TenantListComponent } from './features/tenants/tenant-list/tenant-list.component';
import { ProviderListComponent } from './features/providers/provider-list/provider-list.component';
import { MessageListComponent } from './features/messages/message-list/message-list.component';

const routes: Routes = [
   {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  },

  {
    path: '',
    component: AuthLayoutComponent,
      canActivate: [loginGuard],
    children: [
      {
        path: 'login',
        component: LoginComponent
      }
    ]
  },
{
  path: '',
  component: MainLayoutComponent,
  canActivate: [authGuard],
  children: [

    {
      path: 'dashboard',
      component: DashboardComponent
    },

    {
      path: 'applications',
      component: ApplicationListComponent
    },

    {
      path: 'applications/:applicationId/api-keys',
      component: ApiKeyListComponent
    },

    {
      path: 'users',
      component: UserListComponent
    },

    {
      path: 'tenants',
      component: TenantListComponent,
      data: {
        roles: ['SuperAdmin']
      }
    },

    {
      path: 'providers',
      component: ProviderListComponent,
      data: {
        roles: ['TenantAdmin', 'SuperAdmin']
      }
    },

    {
      path: 'messages',
      component: MessageListComponent,
      data: {
        roles: ['TenantAdmin', 'SuperAdmin']
      }
    },
    {
  path: 'contacts',

  loadChildren: () =>
    import('./features/contacts/contacts.module')
      .then(m => m.ContactsModule)
},
{
  path: 'templates',

  loadChildren: () =>
    import('./features/templates/templates.module')
      .then(m => m.TemplatesModule)
},
{
  path: 'campaigns',

  loadChildren: () =>
    import('./features/campaigns/campaigns.module')
      .then(x => x.CampaignsModule)
},
{
  path: 'contact-lists',

  loadChildren: () =>
    import(
      './features/contact-lists/contact-lists.module'
    ).then(
      m => m.ContactListsModule
    )
}
  ]
},
  {
    path: '**',
    redirectTo: 'login'
  }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
