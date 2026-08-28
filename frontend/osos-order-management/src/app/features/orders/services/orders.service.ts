import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../../environments/environment';
import { Observable } from 'rxjs';
import { CreateOrderRequest, Order, UpdateOrderStatusRequest } from '../models/order.model';

@Injectable({
  providedIn: 'root',
})
export class OrdersService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/Orders`;

  getOrders(search?: string): Observable<Order[]>{
    let params = new HttpParams();

    if(search?.trim()){
      params = params.set('search', search.trim());
    }
    return this.http.get<Order[]>(this.apiUrl, { params });
  }

  getOrder(id: number): Observable<Order>{
    return this.http.get<Order>(`${this.apiUrl}/${id}`);
  }

  createOrder(request: CreateOrderRequest): Observable<Order> {
    return this.http.post<Order>(this.apiUrl, request);
  }

  updateOrderStatus(id: number, request: UpdateOrderStatusRequest): Observable<void> {
    return this.http.put<void>(
      `${this.apiUrl}/${id}/status`,
      request
    );
  }
}
