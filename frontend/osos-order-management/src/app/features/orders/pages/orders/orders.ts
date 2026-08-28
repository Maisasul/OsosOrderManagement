import { Component, inject } from '@angular/core';
import { AsyncPipe, DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { OrdersListStateService } from '../../state/orders-list-state.service';
import { OrdersService } from '../../services/orders.service';

@Component({
  selector: 'app-orders',
  imports: [AsyncPipe, DecimalPipe, FormsModule],
  templateUrl: './orders.html',
  styleUrl: './orders.css',
})
export class Orders {
  private readonly route = inject(ActivatedRoute);
  private readonly ordersState = inject(OrdersListStateService);
  private readonly ordersService = inject(OrdersService);
  private readonly router = inject(Router);

  readonly orders$ = this.ordersState.orders$;
  readonly searchTerm$ = this.ordersState.searchTerm$;
  readonly isLoading$ = this.ordersState.isLoading$;
  readonly error$ = this.ordersState.error$;

  constructor(){
    const orders = this.route.snapshot.data['orders'];
    this.ordersState.setOrders(orders);
  }

  createOrder(): void{
    this.router.navigate(['/orders/create']);
  }

  onSearch(searchTerm: string): void {
    this.ordersState.setSearchTerm(searchTerm);
  }
}
