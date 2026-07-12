import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  {
    path: '',

    redirectTo: 'login',

    pathMatch: 'full',
  },

  {
    path: 'login',

    loadComponent: () => import('./Pages/login/login').then((m) => m.LoginComponent),
  },

  {
    path: 'purchase',

    canActivate: [authGuard],

    loadComponent: () =>
      import('./Pages/purchase-add/purchase-add').then((m) => m.PurchaseAddComponent),
  },
];
