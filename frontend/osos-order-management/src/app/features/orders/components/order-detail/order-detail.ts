import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { OrdersService } from '../../services/orders.service';
import { Order, OrderStatus } from '../../models/order.model';

@Component({
 selector: 'app-order-detail',
 imports: [DecimalPipe, DatePipe],
 templateUrl: './order-detail.html',
})
export class OrderDetail implements OnInit {

 private readonly route = inject(ActivatedRoute);
 private readonly router = inject(Router);
 private readonly ordersService = inject(OrdersService);

 order = signal<Order | null>(null);

 isLoading = signal(true);

 isUpdatingStatus = false;
 errorMessage = '';
 successMessage = '';

 readonly statusValues: Record<OrderStatus, number> = {
  Pending: 1,
  Confirmed: 2,
  Shipped: 3,
  Delivered: 4,
  Cancelled: 5,
 };

 ngOnInit(): void {
  const id = Number(this.route.snapshot.paramMap.get('id'));

  console.log('ORDER ID:', id);

  if (!id) {
   this.errorMessage = 'Invalid order ID';
   this.isLoading.set(false);
   return;
  }

  this.loadOrder(id);
 }

 private loadOrder(id: number): void {
  this.isLoading.set(true);
  this.errorMessage = '';

  this.ordersService.getOrder(id).subscribe({

   next: order => {
    console.log('ORDER RECEIVED:', order);

    this.order.set(order);
    this.isLoading.set(false);

    console.log('ORDER AFTER SET:', this.order());
    console.log('LOADING AFTER SET:', this.isLoading());
   },

   error: error => {
    this.errorMessage =
     error.error?.message ?? 'Unable to load order';

    this.isLoading.set(false);
   },

  });
 }

 updateStatus(status: OrderStatus): void {

  const currentOrder = this.order();

  if (!currentOrder || this.isUpdatingStatus) {
   return;
  }

  this.isUpdatingStatus = true;
  this.errorMessage = '';
  this.successMessage = '';

  const statusValue = this.statusValues[status];

  this.ordersService
   .updateOrderStatus(currentOrder.id, {
    status: statusValue
   })
   .subscribe({

    next: () => {
     this.isUpdatingStatus = false;

     this.successMessage =
      'Order status updated successfully';

     this.loadOrder(currentOrder.id);
    },

    error: error => {
     this.isUpdatingStatus = false;

     this.errorMessage =
      error.error?.message ??
      'Unable to update order status';
    },

   });
 }

 goBack(): void {
  this.router.navigate(['/orders']);
 }
}