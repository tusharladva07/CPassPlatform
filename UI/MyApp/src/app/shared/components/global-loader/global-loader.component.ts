import { Component } from '@angular/core';

import { LoadingService }
from '../../services/loading.service';

@Component({
  selector: 'app-global-loader',
  templateUrl: './global-loader.component.html',
  styleUrls: ['./global-loader.component.css']
})
export class GlobalLoaderComponent {

  loading$ =
    this.loadingService.loading$;

  constructor(
    private loadingService:
      LoadingService
  ) { }
}