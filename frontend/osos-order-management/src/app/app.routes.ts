import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { Login } from './features/auth/pages/login/login';
import { Register } from './features/auth/pages/register/register';
import { ordersResolver } from './features/orders/resolvers/orders.resolver';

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
    canActivate: [authGuard],
    resolve: { orders: ordersResolver, },
    loadComponent: () =>
      import('./features/orders/pages/orders/orders')
        .then(m => m.Orders),
  },
  {
    path: 'orders/create',
    loadComponent: () =>
      import('./features/orders/pages/create-order/create-order')
        .then(m => m.CreateOrder),
    canActivate: [authGuard],
  },
  {
    path: 'orders/:id',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/orders/components/order-detail/order-detail')
        .then(m => m.OrderDetail),
  },
  {
    path: '**',
    redirectTo: 'login',
  },

];
