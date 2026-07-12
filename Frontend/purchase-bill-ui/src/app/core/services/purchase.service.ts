import { Injectable } from '@angular/core';
import { ApiService } from './api.service';

@Injectable({
  providedIn: 'root',
})
export class PurchaseService {
  constructor(private api: ApiService) {}

  savePurchase(data: any) {
    return this.api.post(
      'Purchase',

      data,
    );
  }
}
