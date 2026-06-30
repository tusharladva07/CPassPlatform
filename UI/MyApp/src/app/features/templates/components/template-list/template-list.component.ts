import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';

import { Template } from '../../models/template';
import { TemplateService } from '../../services/template.service';

@Component({
  selector: 'app-template-list',
  templateUrl: './template-list.component.html'
})
export class TemplateListComponent implements OnInit {

  templates: Template[] = [];

  loading = false;

  constructor(
    private templateService: TemplateService,
    private router: Router,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {

    this.loadTemplates();
  }

  loadTemplates(): void {

    this.loading = true;

    this.templateService
      .getAll()
      .subscribe({

        next: response => {

          this.templates = response;

          this.loading = false;
        },

        error: () => {

          this.loading = false;

          this.toastr.error(
            'Failed to load templates');
        }
      });
  }

  create(): void {

    this.router.navigate([
      '/templates/create'
    ]);
  }

  edit(id: number): void {

    this.router.navigate([
      '/templates',
      id,
      'edit'
    ]);
  }

  delete(id: number): void {

    if (!confirm(
      'Are you sure you want to delete this template?'))
    {
      return;
    }

    this.templateService
      .delete(id)
      .subscribe({

        next: () => {

          this.toastr.success(
            'Template deleted successfully');

          this.loadTemplates();
        },

        error: () => {

          this.toastr.error(
            'Failed to delete template');
        }
      });
  }

}