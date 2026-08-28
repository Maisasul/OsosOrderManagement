import { inject } from '@angular/core';
import { ResolveFn } from '@angular/router';

import { OrdersService } from '../services/orders.service';
import { Order } from '../models/order.model';

export const ordersResolver: ResolveFn<Order[]> = () => {
  const ordersService = inject(OrdersService);

  return ordersService.getOrders();
};