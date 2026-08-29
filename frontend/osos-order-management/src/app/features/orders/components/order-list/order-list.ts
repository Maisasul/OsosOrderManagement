import { Component, EventEmitter, Input, Output } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { Order } from '../../models/order.model';

@Component({
 selector: 'app-order-list',
 imports: [DecimalPipe],
 templateUrl: './order-list.html',
})

export class OrderList {
 @Input() orders: Order[] = [];

 @Output() orderSelected = new EventEmitter<number>();
}