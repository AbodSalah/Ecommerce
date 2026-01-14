import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Customer {
    id?: number;
    name: string;
    image?: string;
    brand?: { id?: number; name?: string; logo?: string };
    categories?: { id?: number; name?: string; image?: string; productNumber: number; parentId: number }[];
    originalPrice?: number;
    salePercentage?: number;
    createdBy?: string;
    status?: boolean;
}
@Injectable({
    providedIn: 'root'
})
export class ProductPageService {
    private apiUrl = 'https://e-commerce.ap-south-1.elasticbeanstalk.com/api/Products';
    constructor(private http: HttpClient) {}
    private getAuthHeaders(): HttpHeaders {
        return new HttpHeaders({
            Authorization: `Bearer ${sessionStorage.getItem('auth_token')}`
        });
    }

    doGet(): Observable<Customer[]> {
        return this.http.get<Customer[]>(this.apiUrl);
    }
    doPost(customer: Customer): Observable<Customer> {
        return this.http.post<Customer>(this.apiUrl, customer, { headers: this.getAuthHeaders() });
    }
    doEdit(customer: Customer): Observable<Customer> {
        return this.http.put<Customer>(`${this.apiUrl}/${customer.id}`, customer, { headers: this.getAuthHeaders() });
    }
    deleteProduct(id: number): Observable<any> {
        return this.http.delete(`${this.apiUrl}/${id}`, { headers: this.getAuthHeaders() });
    }
    getById(id: number | undefined): Observable<Customer> {
        return this.http.get<Customer>(`${this.apiUrl}/${id}`, { headers: this.getAuthHeaders() });
    }
    activateProduct(id: number) {
        return this.http.patch(`/api/Products/${id}/activate`, {});
    }
    getProductById(id: number) {
        return this.http.get<Customer>(`/api/Products/${id}`);
    }
    getProducts(page: number = 1, size: number = 10, searchValue: string = '', categoryId?: number, status?: number): Observable<any> {
        let params = new HttpParams().set('Page', page).set('Size', size).set('SearchValue', searchValue);

        if (categoryId) params = params.set('CategoryId', categoryId);
        if (status !== undefined) params = params.set('Status', status);

        return this.http.get<any>('https://e-commerce.ap-south-1.elasticbeanstalk.com/api/Products/filter', { headers: this.getAuthHeaders(), params });
    }

    deactivateProduct(id: number) {
        return this.http.patch(`/api/Products/${id}/deactivate`, {headers:this.getAuthHeaders()});
    }
    stockStatus(id:number,isOutOfStock:boolean){
        return this.http.patch(`${this.apiUrl}/${id}/stock-status`,{is_out_of_stock:isOutOfStock},{headers:this.getAuthHeaders()})
    }
    availableProduct(id:number){
        return this.http.patch(`${this.apiUrl}/${id}/available`,{headers:this.getAuthHeaders()})
    }

    uploadImage(file: File): Observable<{ url: string }> {
        const formData = new FormData();
        formData.append('file', file);
        const uploadUrl = 'https://e-commerce.ap-south-1.elasticbeanstalk.com/api/Upload/image?type=2';
        return this.http.post<{ url: string }>(uploadUrl, formData, {
            headers: this.getAuthHeaders()
        });
    }
}
