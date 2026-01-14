import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { Observable, throwError, of } from 'rxjs';
import { catchError, map, switchMap } from 'rxjs/operators';
import { Router } from '@angular/router';
import {
  Promotion,
  PromotionsResponse,
  PromotionCreateRequest,
  PromotionStatus,
} from '../../../admin/promotions/campaign.model';

interface Product {
  id: number;
  name: string;
  imageUrl: string;
  salePercentage: number;
  originalPrice: number;
  currentPrice: number;
  isOnSale: boolean;
  brand: { id: number; name: string; logo: string };
  status: boolean;
  statusText: string;
  is_out_of_stock: boolean;
  categories: { id: number; name: string }[];
}

@Injectable({
  providedIn: 'root'
})
export class PromotionsService {
  private apiUrl = 'https://e-commerce.ap-south-1.elasticbeanstalk.com/api/admin/promotions';
  private productApiUrl = 'https://e-commerce.ap-south-1.elasticbeanstalk.com/api/Products';

  constructor(private http: HttpClient, private router: Router) {}

  private getAuthHeaders(): HttpHeaders {
    const token = sessionStorage.getItem('auth_token');
    if (!token) {
      this.router.navigate(['/login']);
      throw new Error('No authentication token found');
    }
    return new HttpHeaders({
      Authorization: `Bearer ${token}`,
      'Content-Type': 'application/json',
      Accept: 'application/json'
    });
  }

  private handleError(operation: string) {
    return (error: HttpErrorResponse) => {
      console.error(`${operation} failed:`, error);
      if (error.status === 401) {
        this.router.navigate(['/login']);
      }
      return throwError(() => error);
    };
  }

  getPromotions(): Observable<Promotion[]> {
    return this.http.get<PromotionsResponse>(this.apiUrl, { headers: this.getAuthHeaders() }).pipe(
      map(response => response.items),
      catchError(this.handleError('Get promotions'))
    );
  }

  getPromotion(id: number): Observable<Promotion> {
    return this.http.get<Promotion>(`${this.apiUrl}/${id}`, { headers: this.getAuthHeaders() }).pipe(
      catchError(this.handleError('Get promotion'))
    );
  }

  getProduct(id: number): Observable<Product> {
    return this.http.get<{ success: boolean; data: Product }>(`${this.productApiUrl}/${id}`, { headers: this.getAuthHeaders() }).pipe(
      map(response => response.data),
      catchError(this.handleError('Get product'))
    );
  }

  createPromotion(promotion: PromotionCreateRequest): Observable<Promotion> {
    return this.http.post<Promotion>(this.apiUrl, promotion, { headers: this.getAuthHeaders() }).pipe(
      catchError(this.handleError('Create promotion'))
    );
  }

  updatePromotion(id: number, promotion: Partial<PromotionCreateRequest>): Observable<Promotion> {
    return this.http.put<Promotion>(`${this.apiUrl}/${id}`, promotion, { headers: this.getAuthHeaders() }).pipe(
      catchError(this.handleError('Update promotion'))
    );
  }

  deletePromotion(id: number): Observable<void> {
    return this.updateStatus(id, PromotionStatus.Deleted).pipe(
      map(() => void 0),
      catchError(() => {
        return this.http.delete<void>(`${this.apiUrl}/${id}`, { headers: this.getAuthHeaders() }).pipe(
          catchError(this.handleError('Delete promotion (fallback)'))
        );
      })
    );
  }

  updateStatus(id: number, status: PromotionStatus): Observable<Promotion> {
    return this.http.patch<Promotion>(`${this.apiUrl}/${id}`, { status }, { headers: this.getAuthHeaders() }).pipe(
      catchError(err => {
        if (status === PromotionStatus.Active) {
          return this.http.patch<Promotion>(`${this.apiUrl}/${id}/activate`, {}, { headers: this.getAuthHeaders() });
        }
        if (status === PromotionStatus.Deactive) {
          return this.http.patch<Promotion>(`${this.apiUrl}/${id}/deactivate`, {}, { headers: this.getAuthHeaders() });
        }
        if (status === PromotionStatus.Deleted) {
          return this.http.delete<void>(`${this.apiUrl}/${id}`, { headers: this.getAuthHeaders() }).pipe(
            switchMap(() => of({} as Promotion))
          );
        }
        return throwError(() => err);
      }),
      catchError(this.handleError('Update status'))
    );
  }

  setTargetAll(
    id: number,
    options: { includeInactiveProducts: boolean; includeOutOfStock: boolean }
  ): Observable<Promotion> {
    return this.http.patch<Promotion>(`${this.apiUrl}/${id}/target/all`, options, { headers: this.getAuthHeaders() }).pipe(
      catchError(this.handleError('Set target all products'))
    );
  }

  setTargetBrands(id: number, options: { brandIds: number[] }): Observable<Promotion> {
    return this.http.patch<Promotion>(`${this.apiUrl}/${id}/target/brands`, options, { headers: this.getAuthHeaders() }).pipe(
      catchError(this.handleError('Set target brands'))
    );
  }

  setTargetCategories(id: number, options: { categoryIds: number[] }): Observable<Promotion> {
    return this.http.patch<Promotion>(`${this.apiUrl}/${id}/target/categories`, options, { headers: this.getAuthHeaders() }).pipe(
      catchError(this.handleError('Set target categories'))
    );
  }
}