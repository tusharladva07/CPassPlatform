import { Component, OnInit } from '@angular/core';
import { Location } from '@angular/common';
import { TenantService } from '../services/tenant.service';
import { Tenant } from '../models/Tenant .model';

@Component({
  selector: 'app-tenant-list',
  templateUrl: './tenant-list.component.html'
})
export class TenantListComponent implements OnInit {

  tenants: Tenant[] = [];

  selectedTenant: Tenant | null = null;

  showModal = false;

  isEditMode = false;

  isViewMode = false;

  constructor(
    private tenantService: TenantService,private location: Location
  ) { }

  ngOnInit(): void {
    this.loadTenants();
  }

  goBack()
  {
      this.location.back();
  }
  loadTenants(): void {

    this.tenantService.getAll()
      .subscribe(res =>{
        if(res)
        {
            this.tenants = res.data;
        }
      });
  }

  openCreateModal(): void {

    this.selectedTenant = null;

    this.isEditMode = false;

    this.isViewMode = false;

    this.showModal = true;
  }

  openEditModal(
    tenant: Tenant
  ): void {

    this.selectedTenant = tenant;

    this.isEditMode = true;

    this.isViewMode = false;

    this.showModal = true;
  }

  openViewModal(
    tenant: Tenant
  ): void {

    this.selectedTenant = tenant;

    this.isEditMode = false;

    this.isViewMode = true;

    this.showModal = true;
  }

  closeModal(): void {

    this.showModal = false;

    this.loadTenants();
  }

  disableTenant(
    id: number
  ): void {

    if (!confirm(
      'Disable this tenant?'
    )) {
      return;
    }

    this.tenantService
      .disable(id)
      .subscribe({
        next: () => {
          this.loadTenants();
        }
      });
  }
}