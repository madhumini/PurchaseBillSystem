import { Component } from '@angular/core';
import { LoadingService } from '../../../core/services/loading.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-loading',

  templateUrl: './loading.html',

  styleUrls: ['./loading.css'],
  imports: [CommonModule],
})
export class LoadingComponent {
  loading = false;

  constructor(private service: LoadingService) {
    this.service.loading$.subscribe((x) => (this.loading = x));
  }
}
