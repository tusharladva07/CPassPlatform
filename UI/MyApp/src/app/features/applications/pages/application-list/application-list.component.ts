import { Component, ViewChild } from '@angular/core';
import { Application } from '../../models/application.model';
import { ApplicationService } from '../../services/application.service';
import { ApplicationFormComponent } from '../../components/application-form/application-form.component';
import { NotificationService } from 'src/app/shared/services/notification.service';

@Component({
  selector: 'app-application-list',
  templateUrl: './application-list.component.html',
  styleUrls: ['./application-list.component.css']
})
export class ApplicationListComponent {
  applications: Application[] = [];

isViewMode = false;
showModal = false;
selectedApplication: Application | null = null;
isEditMode = false;

  isLoading = false;
  constructor(
    private applicationService: ApplicationService,private notification: NotificationService
  ) {}

  ngOnInit(): void {
    this.loadApplications();
  }

  private loadApplications() {
    this.isLoading = true;
    this.applicationService.getAll().subscribe({
      next: (applications) => {
        this.applications = applications;
        this.isLoading = false;
      },
      error: (error) => {
        this.notification.error('Failed to load applications.');
        this.isLoading = false;
      }
    });
  }
openCreateModal(): void {

  this.isEditMode = false;

  this.selectedApplication = null;
        this.isViewMode = false;

  this.showModal = true;
}
openViewModal(application: Application): void {

  this.applicationService
    .getById(application.id)
    .subscribe({

      next: response => {

        this.selectedApplication = response;

        this.isEditMode = false;

        this.isViewMode = true;

        this.showModal = true;
      }
    });
}


deleteApplication(
  application: Application
): void {

  const confirmed =
    confirm(
      `Delete ${application.name}?`
    );

  if (!confirmed) {
    return;
  }

  this.applicationService
    .delete(application.id)
    .subscribe({

      next: () => {
    this.notification.success('Application deleted successfully.');

        this.loadApplications();
      }
    });
}
openEditModal(
  application: Application
): void {

 this.applicationService
    .getById(application.id)
    .subscribe({

      next: response => {

        this.selectedApplication =
          response;

        this.isEditMode = true;
        this.isViewMode = false;

        this.showModal = true;
      }
    });
}
@ViewChild(ApplicationFormComponent)applicationForm?: ApplicationFormComponent;

closeModal(): void {

  this.showModal = false;

  this.selectedApplication = null;

  this.isEditMode = false;
}
saveApplication(
  request: any
): void {

  if (this.isEditMode &&
      this.selectedApplication) {

    this.applicationService
      .update(
        this.selectedApplication.id,
        request
      )
      .subscribe({

          next: () => {

    this.notification.success('Application updated successfully.');

    this.closeModal();

          this.loadApplications();
},
        error: error => {

  const message =
    error.error?.message ?? '';

  if (
      message.includes('already exists')
  ) {
    this.notification.error('Application already exists.');

    this.applicationForm?.setServerError(message);
  }
}
      });

    return;
  }

  this.applicationService
    .create(request)
    .subscribe({

      next: () => {
    this.notification.success('Application created successfully.');

        this.closeModal();

        this.loadApplications();

      },
        error: error => {

  const message =
    error.error?.message ?? '';

  if (
      message.includes('already exists')
  ) {
    this.notification.error('Application already exists.');
    this.applicationForm?.setServerError(message);
  }
}
    });
}
}
