import { Component, inject } from '@angular/core';
import { AsyncPipe, DatePipe, DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { OrdersListStateService } from '../../state/orders-list-state.service';
import { OrdersService } from '../../services/orders.service';
import { Subject, debounceTime, distinctUntilChanged, switchMap } from 'rxjs';
import { AuthService } from '../../../../core/services/auth.service';

@Component({
  selector: 'app-orders',
  imports: [AsyncPipe, DatePipe, DecimalPipe, FormsModule, RouterLink],
  templateUrl: './orders.html',
  styleUrl: './orders.css',
})
export class Orders {
  private readonly route = inject(ActivatedRoute);
  private readonly ordersState = inject(OrdersListStateService);
  private readonly ordersService = inject(OrdersService);
  private readonly searchSubject = new Subject<string>();
  private readonly router = inject(Router);
  private readonly authService = inject(AuthService);

  readonly orders$ = this.ordersState.orders$;
  readonly searchTerm$ = this.ordersState.searchTerm$;
  readonly isLoading$ = this.ordersState.isLoading$;
  readonly error$ = this.ordersState.error$;

  readonly currentUser = this.authService.getCurrentUser();

  constructor() {
    const orders = this.route.snapshot.data['orders'];

    this.ordersState.setOrders(orders);

    this.searchSubject
      .pipe(
        debounceTime(300),
        distinctUntilChanged(),
        switchMap(searchTerm => {
          this.ordersState.setLoading(true);
          this.ordersState.clearError();

          return this.ordersService.getOrders(searchTerm);
        })
      )
      .subscribe({
        next: orders => {
          this.ordersState.setOrders(orders);
          this.ordersState.setLoading(false);
        },
        error: () => {
          this.ordersState.setError('Unable to load orders');
          this.ordersState.setLoading(false);
        },
      });
  }

  createOrder(): void {
    this.router.navigate(['/orders/create']);
  }

  onSearch(searchTerm: string): void {
    this.ordersState.setSearchTerm(searchTerm);
    this.searchSubject.next(searchTerm);
  }

  viewOrder(orderId: number): void {
    this.router.navigate(['/orders', orderId]);
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
