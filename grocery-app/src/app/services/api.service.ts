import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';

export interface Product {
  id: number;
  name: string;
  price: number;
  stock: number;
}

export interface CreateOrderRequest {
  productId: number;
  quantity: number;
}

export interface CreateOrderResponse {
  orderId: number;
  totalPrice: number;
  createdAt: string;
}

@Injectable({
  providedIn: 'root',
})
export class ApiService {
  private readonly baseUrl = environment.apiBaseUrl;

  constructor(private readonly http: HttpClient) {}

  getProducts() {
    return this.http.get<Product[]>(`${this.baseUrl}/products`);
  }

  placeOrder(request: CreateOrderRequest) {
    return this.http.post<CreateOrderResponse>(`${this.baseUrl}/orders`, request);
  }
}
