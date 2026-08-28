import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { Login } from './features/auth/pages/login/login';
import { Register } from './features/auth/pages/register/register';
import { OrdersPage } from './features/auth/pages/orders-page/orders-page';

export const routes: Routes = [
 {
   path: '',
   redirectTo: 'login',
   pathMatch: 'full'
 },
 {
   path: 'login',
   component: Login,
 },
 {
   path: 'register',
   component: Register,
 },
 {
  path: 'orders',
  component: OrdersPage,
  canActivate: [authGuard]
 },
 {
  path: '**',
  redirectTo: 'login',
 }
];
