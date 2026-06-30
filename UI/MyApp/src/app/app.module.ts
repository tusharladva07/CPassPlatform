import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { AuthLayoutComponent } from './layouts/auth-layout/auth-layout.component';
import { MainLayoutComponent } from './layouts/main-layout/main-layout.component';
import { LoginComponent } from './features/auth/login/login.component';
import { ReactiveFormsModule } from '@angular/forms';
import { HTTP_INTERCEPTORS, HttpClientModule } from '@angular/common/http';
import { AuthInterceptor } from './core/interceptors/auth.interceptor';
import { ErrorInterceptor } from './core/interceptors/error.interceptor';
import { ApplicationListComponent } from './features/applications/pages/application-list/application-list.component';
import { ApplicationFormComponent } from './features/applications/components/application-form/application-form.component';
import { ApiKeyListComponent } from './features/api-keys/pages/api-key-list/api-key-list.component';
import { ApiKeyFormComponent } from './features/api-keys/components/api-key-form/api-key-form.component';
import { DashboardComponent } from './features/dashboard/pages/dashboard/dashboard.component';
import { UserListComponent } from './features/users/pages/user-list/user-list.component';
import { UserFormComponent } from './features/users/components/user-form/user-form.component';
import { BrowserAnimationsModule }from '@angular/platform-browser/animations';
import { ToastrModule } from 'ngx-toastr';
import { TenantListComponent } from './features/tenants/tenant-list/tenant-list.component';
import { TenantFormComponent } from './features/tenants/tenant-form/tenant-form.component';
import { ProviderListComponent } from './features/providers/provider-list/provider-list.component';
import { ProviderFormComponent } from './features/providers/provider-form/provider-form.component';
import { MessageListComponent } from './features/messages/message-list/message-list.component';
import { MessageFormComponent } from './features/messages/message-form/message-form.component';
import { MessageLogsComponent } from './features/messages/message-logs/message-logs.component';
import { NgChartsModule } from 'ng2-charts';
import { LoadingInterceptor } from './core/interceptors/loading.interceptor';
import { GlobalLoaderComponent } from './shared/components/global-loader/global-loader.component';
@NgModule({
  declarations: [
    AppComponent,
    AuthLayoutComponent,
    MainLayoutComponent,
    LoginComponent,
    DashboardComponent,
    ApplicationListComponent,
    ApplicationFormComponent,
    ApiKeyListComponent,
    ApiKeyFormComponent,
    UserListComponent,
    UserFormComponent,
    TenantListComponent,
    TenantFormComponent,
    ProviderListComponent,
    ProviderFormComponent,
    MessageListComponent,
    MessageFormComponent,
    MessageLogsComponent,
    GlobalLoaderComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    ReactiveFormsModule,
    HttpClientModule,BrowserAnimationsModule,NgChartsModule,
 ToastrModule.forRoot({

      positionClass:
        'toast-top-right',

      closeButton: true,

      progressBar: true,

      timeOut: 3000,

      preventDuplicates: true
    })
  ],
  providers: [
    {provide: HTTP_INTERCEPTORS, useClass: AuthInterceptor, multi: true},
     {
    provide: HTTP_INTERCEPTORS,
    useClass: ErrorInterceptor,
    multi: true
  },
   {
    provide: HTTP_INTERCEPTORS,
    useClass: LoadingInterceptor,
    multi: true
  }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
