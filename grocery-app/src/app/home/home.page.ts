import { Component, OnInit } from '@angular/core';
import { ApiService, Product } from '../services/api.service';

@Component({
  selector: 'app-home',
  templateUrl: 'home.page.html',
  styleUrls: ['home.page.scss'],
  standalone: false,
})
export class HomePage {

  products: Product[] = [];
  quantities: Record<number, number> = {};
  message = '';
  loading = false;

  constructor(private readonly api: ApiService) {}

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.loading = true;
    this.api.getProducts().subscribe({
      next: (products) => {
        this.products = products;
        for (const p of products) {
          if (this.quantities[p.id] == null) {
            this.quantities[p.id] = 1;
          }
        }
        this.loading = false;
      },
      error: () => {
        this.message = 'Failed to load products.';
        this.loading = false;
      },
    });
  }

  placeOrder(productId: number): void {
    const quantity = Number(this.quantities[productId] ?? 0);
    this.message = '';

    if (!Number.isFinite(quantity) || quantity <= 0) {
      this.message = 'Quantity must be greater than 0.';
      return;
    }

    this.api.placeOrder({ productId, quantity }).subscribe({
      next: (res) => {
        this.message = `Order placed! OrderId: ${res.orderId}, Total: ${res.totalPrice}`;
        this.loadProducts();
      },
      error: (err) => {
        const backendMessage = err?.error?.message;
        this.message = backendMessage || 'Order failed.';
      },
    });
  }
}
