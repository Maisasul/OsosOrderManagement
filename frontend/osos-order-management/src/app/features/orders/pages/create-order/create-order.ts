import { Component, inject, OnInit, signal } from '@angular/core';
import { FormArray, FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ProductsService } from '../../services/products.service';
import { OrdersService } from '../../services/orders.service';
import { OrdersStateService } from '../../state/orders-state.service';
import { Router } from '@angular/router';
import { Product } from '../../models/product.model';
import { CreateOrderItem, CreateOrderItemRequest } from '../../models/order.model';
import { AsyncPipe, DecimalPipe } from '@angular/common';

@Component({
  selector: 'app-create-order',
  imports: [ReactiveFormsModule, AsyncPipe, DecimalPipe],
  templateUrl: './create-order.html',
  styleUrl: './create-order.css',
})
export class CreateOrder implements OnInit{
  private readonly fb = inject(FormBuilder);
  private readonly productsService = inject(ProductsService);
  private readonly ordersService = inject(OrdersService);
  readonly ordersState  = inject(OrdersStateService);
  private readonly router = inject(Router);

  products: Product[] = [];

  isLoadingProducts = signal(false);
  isSubmitting = signal(false);
  errorMessage = signal('');
  successMessage = signal('');

  readonly orderForm = this.fb.group({
    items: this.fb.array([]),
  });

  get items(): FormArray{
    return this.orderForm.get('items') as FormArray;
  }

  ngOnInit(): void {
    this.loadProducts();
  }

  private loadProducts(): void{
    this.isLoadingProducts.set(true);
    this.productsService.getProducts().subscribe({
      next: products => {
        console.log('PRODUCTS RECEIVED:', products);
        this.products = products;
        this.isLoadingProducts.set(false);
        console.log('LOADING:', this.isLoadingProducts);
        this.addItem();
      },
      error: () => {
        console.error('PRODUCTS ERROR:', Error);
        this.errorMessage.set('Unable to load products');
        this.isLoadingProducts.set(false);
      },
    });
  }

  addItem(): void{
    const item = this.fb.group({
      productId: [0, [Validators.required, Validators.min(1)]],
      quantity: [1, [Validators.required, Validators.min(1)]],
    });
    this.items.push(item);
  }

  removeItem(index: number): void{
    this.items.removeAt(index);
    this.updateState();
  }

  onProductChange(index: number): void{
    this.updateState();
  }

  onQuantityChange(index: number): void {
    this.updateState();
  }

  private updateState(): void{
    const stateItems: CreateOrderItem[] = this.items.controls
      .map(control => {
        const productId = control.get('productId')?.value;
        const quantity = control.get('quantity')?.value;
        const product = this.products.find(p => p.id === productId);

        if (!product || !quantity) {
          return null;
        }
        return {
          productId: product.id,
          unitPrice: product.unitPrice,
          quantity,
        };
      })
      .filter((item): item is CreateOrderItem => item !== null);
    this.ordersState .setItems(stateItems);
  }

  submit(): void{
    if (this.orderForm.invalid || this.items.length === 0) {
      this.orderForm.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set('');
    this.successMessage.set('');

    const request: CreateOrderItemRequest[] = this.items.controls.map(
      control => ({
        productId: control.get('productId')?.value,
        quantity: control.get('quantity')?.value,
      })
    );

    this.ordersService
      .createOrder({items: request,})
      .subscribe({
        next: response => {
          this.isSubmitting.set(false);
          this.successMessage.set(`Order ${response.orderNumber} created successfully`);
          this.ordersState .clear();
          this.orderForm.reset();
          this.router.navigate(['/orders']);
        },
        error: error => {
          this.isSubmitting.set(false);
          this.errorMessage = error.error?.message ?? 'Unable to create order';
        },
      });
  }
}
