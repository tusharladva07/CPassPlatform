import { Component, OnInit } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { Provider } from "../models/provider";

import { ProviderService } from '../services/provider.service';
import { Location } from '@angular/common';

@Component({
  selector: 'app-provider-list',
  templateUrl: './provider-list.component.html'
})
export class ProviderListComponent implements OnInit {

  providers: Provider[] = [];

  selectedProvider?: Provider;

  showModal = false;

  isEditMode = false;

  isViewMode = false;

  constructor(
    private providerService: ProviderService,
    private toastr: ToastrService,private location:Location
  ) { }

  ngOnInit(): void {
    this.loadProviders();
  }

  loadProviders(): void {

    this.providerService
      .getAll()
      .subscribe({
        next: response => {
          this.providers = response;
        }
      });
  }
goBack()
{
  this.location.back();
}
  openCreateModal(): void {

    this.selectedProvider = undefined;

    this.isEditMode = false;

    this.isViewMode = false;

    this.showModal = true;
  }

  openEditModal(
    provider: Provider
  ): void {

    this.selectedProvider = provider;

    this.isEditMode = true;

    this.isViewMode = false;

    this.showModal = true;
  }

  openViewModal(
    provider: Provider
  ): void {

    this.selectedProvider = provider;

    this.isEditMode = false;

    this.isViewMode = true;

    this.showModal = true;
  }

  closeModal(): void {

    this.showModal = false;

    this.loadProviders();
  }

  testConnection(
    provider: Provider
  ): void {

    this.providerService
      .testConnection(provider.id)
      .subscribe({
        next: () => {
          this.toastr.success(
            'Connection successful.'
          );
        },
        error: () => {
          this.toastr.error(
            'Connection failed.'
          );
        }
      });
  }

  deleteProvider(
    id: number
  ): void {

    if (!confirm(
      'Delete this provider?'
    )) {
      return;
    }

    this.providerService
      .delete(id)
      .subscribe({
        next: () => {

          this.toastr.success(
            'Provider deleted.'
          );

          this.loadProviders();
        }
      });
  }
}