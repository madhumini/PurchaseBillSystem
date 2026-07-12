import { Injectable } from '@angular/core';
import { ApiService } from './api.service';

@Injectable({
  providedIn: 'root',
})
export class LocationService {
  constructor(private api: ApiService) {}

  getLocations() {
    return this.api.get('location');
  }
}
