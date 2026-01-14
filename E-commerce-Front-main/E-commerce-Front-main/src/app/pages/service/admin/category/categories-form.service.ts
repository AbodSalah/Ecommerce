import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Product {
  id?: number;
  name: string;
  image: string;
  parentId?: number;
  status: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class CategoryFormService {
  private apiUrl = 'https://e-commerce.ap-south-1.elasticbeanstalk.com/api/Categories';
  private uploadUrl = 'https://e-commerce.ap-south-1.elasticbeanstalk.com/api/Upload/image?type=2';

  constructor(private http: HttpClient) {}

  private getAuthHeaders(): HttpHeaders {
    return new HttpHeaders({
      Authorization: `Bearer ${sessionStorage.getItem('auth_token')}`
    });
  }

  getCategories(): Observable<{ success: boolean; data: Product[] }> {
    return this.http.get<{ success: boolean; data: Product[] }>(this.apiUrl);
  }

  createCategory(product: Product): Observable<any> {
    return this.http.post(this.apiUrl, product, { headers: this.getAuthHeaders() });
  }

  updateCategory(product: Product): Observable<any> {
    return this.http.put(`${this.apiUrl}/${product.id}`, product, { headers: this.getAuthHeaders() });
  }

  deleteCategory(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`, { headers: this.getAuthHeaders() });
  }

  uploadImage(file: File): Observable<{ url: string }> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<{ url: string }>(this.uploadUrl, formData);
  }
}
