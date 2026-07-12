import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

import { PurchaseItem } from '../../shared/models/purchase-item.model';
import { AuthService } from '../../core/services/auth.service';
import { AlertService } from '../../core/services/alert.service';
import { PurchaseService } from '../../core/services/purchase.service';
import { LocationService } from '../../core/services/location.service';

@Component({
  selector: 'app-purchase-add',

  standalone: true,

  imports: [CommonModule, ReactiveFormsModule],

  templateUrl: './purchase-add.html',

  styleUrls: ['./purchase-add.css'],
})
export class PurchaseAddComponent {
  purchaseForm!: FormGroup;

  items: PurchaseItem[] = [];

  locations: any= [];

  itemList: string[] = ['Mango', 'Apple', 'Banana', 'Orange', 'Grapes', 'Kiwi', 'Strawberry'];

  constructor(
    private fb: FormBuilder,

    private authService: AuthService,

    private alert: AlertService,
    private purchaseService: PurchaseService,
    private locationService: LocationService,
  ) {
    this.createForm();

     
  }
ngOnInit() {
    this.locationService.getLocations().subscribe({
      next: (res: any) => {
        if (res.success) {
          this.locations = res.data;
        } else {
          this.alert.error(res.message);
        }
      },
      error: () => {
        this.alert.error('Unable to fetch locations');
      },
    });
  }
  
  createForm() {
    this.purchaseForm = this.fb.group({
      item_Name: ['', Validators.required],

      batch: ['', Validators.required],

      standard_Cost: [0, [Validators.required, Validators.min(1)]],

      standard_Price: [0, [Validators.required, Validators.min(1)]],

      quantity: [1, [Validators.required, Validators.min(1)]],

      discount_Percentage: [0, [Validators.min(0), Validators.max(100)]],
    });
  }

  addItem() {
    if (this.purchaseForm.invalid) {
      this.alert.warning('Please fill all required fields');

      return;
    }

    const value = this.purchaseForm.value;

    const totalCost =
      value.standard_Cost * value.quantity -
      value.standard_Cost * value.quantity * (value.discount_Percentage / 100);

    const totalSelling = value.standard_Price * value.quantity;

    const item: PurchaseItem = {
      itemName: value.item_Name,

      batch: value.batch,

      standardCost: value.standard_Cost,

      standardPrice: value.standard_Price,

      quantity: value.quantity,

      discount: value.discount_Percentage,

      totalCost: Number(totalCost.toFixed(2)),

      totalSelling: Number(totalSelling.toFixed(2)),
    };

    this.items.push(item);

    this.purchaseForm.reset({
      quantity: 1,

      discount_Percentage: 0,
    });
  }

  removeItem(index: number) {
    this.items.splice(index, 1);
  }

  get totalItems() {
    return this.items.length;
  }

  get totalQuantity() {
    return this.items.reduce(
      (sum, item) => sum + item.quantity,

      0,
    );
  }

  get totalCost() {
    return this.items.reduce(
      (sum, item) => sum + item.totalCost,

      0,
    );
  }

  get totalSelling() {
    return this.items.reduce(
      (sum, item) => sum + item.totalSelling,

      0,
    );
  }

  save() {
    if (this.items.length === 0) {
      this.alert.warning('Add at least one item');

      return;
    }

    const data = {
      location_Id: this.locations[0].id,

      created_By: 'Logged User',

      items: this.items,
    };

    this.purchaseService.savePurchase(data).subscribe({
      next: (res: any) => {
        if (true) {
          this.alert.success("Purchase saved successfully");

          this.items = [];
        } else {
          this.alert.error('Failed to save purchase',);
        }
      },

      error: () => {
        this.alert.error('Unable to save purchase');
      },
    });
  }
}
