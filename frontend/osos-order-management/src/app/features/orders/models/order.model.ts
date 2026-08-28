export type OrderStatus =
 | 'Pending'
 | 'Confirmed'
 | 'Shipped'
 | 'Delivered'
 | 'Cancelled';

export interface Order {
 id: number;
 orderNumber: string;
 status: OrderStatus;
 subTotal: number;
 discountTotal: number;
 grandTotal: number;
 createdAt: string;
 items?: OrderLineItem[];
}

export interface OrderLineItem {
 productId: number;
 productName: string;
 unitPrice: number;
 quantity: number;
 lineDiscount: number;
 lineTotal: number;
}

export interface CreateOrderRequest {
 items: CreateOrderItemRequest[];
}

export interface CreateOrderItemRequest {
 productId: number;
 quantity: number;
}

//only for Frontend
export interface CreateOrderItem {
 productId: number;
 unitPrice: number;
 quantity: number;
}

export interface UpdateOrderStatusRequest {
 status: number;
}