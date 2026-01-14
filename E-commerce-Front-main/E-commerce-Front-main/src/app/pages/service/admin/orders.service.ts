import { Injectable } from '@angular/core';
import { HttpClient, HttpParams, HttpHeaders, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { Router } from '@angular/router';

export interface Order {
  orderId: number;
  orderDate: string;
  customerId?: number;
  customerName: string;
  customerEmail?: string;
  itemsCount?: number;
  totalAmount: number;
  paymentMethod: number;
  status: number;
}

export interface OrdersResponse {
  items: Order[];
  totalItems: number;
  totalPages: number;
  currentPage: number;
}

export interface Filters {
  CustomerName: string;
  Status: number[];
  PaymentMethod: number | null;
  FromDate: Date | null;
  ToDate: Date | null;
  Page: number;
  Size: number;
  SortBy: string;
  SortOrder: 'asc' | 'desc';
}

@Injectable({ providedIn: 'root' })
export class OrdersService {
  private readonly apiUrl = 'https://e-commerce.ap-south-1.elasticbeanstalk.com/api/admin/orders';

  constructor(private http: HttpClient, private router: Router) {}

  private getAuthHeaders(): HttpHeaders {
    const token = sessionStorage.getItem('auth_token');

    if (!token) {
      console.error('No auth token found');
      this.router.navigate(['/login']);
      return new HttpHeaders({ 'Content-Type': 'application/json' });
    }
    return new HttpHeaders({
      Authorization: `Bearer ${token}`,
      'Content-Type': 'application/json'
    });
  }

  getOrders(filters: Partial<Filters>): Observable<OrdersResponse> {
    let params = new HttpParams();
    if (filters.CustomerName) params = params.set('CustomerName', filters.CustomerName);
    if (filters.Status?.length) params = params.set('Status', filters.Status.join(','));
    if (filters.PaymentMethod !== null && filters.PaymentMethod !== undefined) {
      params = params.set('PaymentMethod', filters.PaymentMethod.toString());
    }
    if (filters.FromDate) params = params.set('FromDate', filters.FromDate.toISOString());
    if (filters.ToDate) params = params.set('ToDate', filters.ToDate.toISOString());
    if (filters.Page) params = params.set('Page', filters.Page.toString());
    if (filters.Size) params = params.set('Size', filters.Size.toString());
    if (filters.SortBy) params = params.set('SortBy', filters.SortBy);
    if (filters.SortOrder) params = params.set('SortOrder', filters.SortOrder);

    console.log('Fetching orders:', { url: this.apiUrl, params, headers: this.getAuthHeaders() });
    return this.http.get<OrdersResponse>(this.apiUrl, { params, headers: this.getAuthHeaders() }).pipe(
      catchError((err: HttpErrorResponse) => {
        console.error('GetOrders Error:', {
          status: err.status,
          statusText: err.statusText,
          body: err.error,
          url: err.url,
          message: err.message
        });
        return throwError(() => err);
      })
    );
  }

  updateOrderStatus(orderId: number, status: number): Observable<any> {
    if (![1, 2, 3, 4, 5, 6, 7].includes(status)) {
      console.error('Invalid status value:', status);
      return throwError(() => new Error('Invalid status value'));
    }

    console.log('Sending updateOrderStatus request:', { orderId, status });
    
    return this.http.put<any>(
      `${this.apiUrl}/${orderId}/status`,
      status, 
      { headers: this.getAuthHeaders() }
    ).pipe(
      catchError((err: HttpErrorResponse) => {
        console.error('UpdateOrderStatus Error:', {
          status: err.status,
          statusText: err.statusText,
          body: err.error,
          url: err.url,
          message: err.message
        });
        return throwError(() => err);
      })
    );
  }

  getOrderById(orderId: string | number): Observable<any> {
    const url = `${this.apiUrl}/${orderId}`;

    console.log('Fetching order by ID:', { url, headers: this.getAuthHeaders() });

    return this.http.get<any>(url, { headers: this.getAuthHeaders() }).pipe(
      catchError((err: HttpErrorResponse) => {
        console.error('GetOrderById Error:', {
          status: err.status,
          statusText: err.statusText,
          body: err.error,
          url: err.url,
          message: err.message
        });
        return throwError(() => err);
      })
    );
  }

  refundOrder(orderId: string | number): Observable<any> {
    const url = `${this.apiUrl}/${orderId}/refund`;
    console.log('Initiating refund:', { url, headers: this.getAuthHeaders() });
    return this.http.post<any>(url, {}, { headers: this.getAuthHeaders() }).pipe(
      catchError((err: HttpErrorResponse) => {
        console.error('RefundOrder Error:', {
          status: err.status,
          statusText: err.statusText,
          body: err.error,
          url: err.url,
          message: err.message
        });
        return throwError(() => err);
      })
    );
  }


exportOrders(filters: Partial<Filters>): Observable<Blob> {
    const exportUrl = `${this.apiUrl}/export`; 
    let params = new HttpParams();

    if (filters.CustomerName) params = params.set('CustomerName', filters.CustomerName);
    if (filters.Status?.length) params = params.set('Status', filters.Status.join(','));
    if (filters.PaymentMethod !== null && filters.PaymentMethod !== undefined) {
      params = params.set('PaymentMethod', filters.PaymentMethod.toString());
    }
    if (filters.FromDate) params = params.set('FromDate', filters.FromDate.toISOString());
    if (filters.ToDate) params = params.set('ToDate', filters.ToDate.toISOString());
    if (filters.SortBy) params = params.set('SortBy', filters.SortBy);
    if (filters.SortOrder) params = params.set('SortOrder', filters.SortOrder);


    return this.http.get(exportUrl, {
      params,
      headers: this.getAuthHeaders(),
      responseType: 'blob'
    });
  }
}





