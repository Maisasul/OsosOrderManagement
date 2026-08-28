import { TestBed } from '@angular/core/testing';

import { OrdersListStateService } from './orders-list-state.service.js';

describe('OrdersListStateServiceTs', () => {
  let service: OrdersListStateService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(OrdersListStateService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
