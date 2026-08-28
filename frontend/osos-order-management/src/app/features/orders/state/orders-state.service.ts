import { Injectable } from '@angular/core';
import { BehaviorSubject, combineLatest, map } from 'rxjs';
import { CreateOrderItem } from '../models/order.model';

@Injectable({
  providedIn: 'root',
})
export class OrdersStateService {
  private readonly itemsSubject = new BehaviorSubject<CreateOrderItem[]>([]);
  
  readonly items$ = this.itemsSubject.asObservable();

  readonly subtotal$ = this.items$.pipe(
    map(items => 
      items.reduce((total, item) => total + item.unitPrice * item.quantity, 0)
    )
  );

  readonly discountTotal$ = this.items$.pipe(
    map(items =>
      items.reduce((total, item) => {
        const lineSubtotal = item.unitPrice * item.quantity;
        return total + (item.quantity >= 10 ? lineSubtotal * 0.1 : 0);
      }, 0)
    )
  )

  readonly grandTotal$ = combineLatest([
    this.subtotal$,
    this.discountTotal$,
  ]).pipe(
    map(([subtotal, discount]) => subtotal - discount)
  );

  setItems(items: CreateOrderItem[]): void {
    this.itemsSubject.next(items);
  }

  clear(): void {
    this.itemsSubject.next([]);
  }
}
