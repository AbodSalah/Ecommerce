import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Customer {
    id?: number;
    aspNetUserId:string;
    nameOrEmail: string;
    email?: string;
    joinedAt?: string;
    ordersCount?: number;
    isActive?: boolean;
    phoneNumber?:string
}
@Injectable({
    providedIn: 'root'
})
export class UserManagmentService {
    private apiUrl = 'https://e-commerce.ap-south-1.elasticbeanstalk.com/api/admin/users/filter';
    constructor(private http: HttpClient) {}
    private getAuthHeaders(): HttpHeaders {
        return new HttpHeaders({
            Authorization: `Bearer ${sessionStorage.getItem('auth_token')}`
        });
    }

    doGet(): Observable<Customer[]> {
        return this.http.get<Customer[]>(this.apiUrl);
    }

    getById(id: number | undefined): Observable<Customer> {
        return this.http.get<Customer>(`${this.apiUrl}/${id}`, { headers: this.getAuthHeaders() });
    }

    getUsers(page: number = 1, size: number = 10, searchValue: string = '', isActive?: number | null): Observable<any> {
        let params = new HttpParams().set('page', page).set('size', size).set('keyword', searchValue);

        if (isActive !== undefined && isActive != null) {
            params = params.set('isActive', isActive);
        }

        return this.http.get<any>('https://e-commerce.ap-south-1.elasticbeanstalk.com/api/admin/users/filter', { headers: this.getAuthHeaders(), params });
    }
 getUserProfile(userId: string, page: number = 1, size: number = 5, includeItems: boolean = true) {
 let params = new HttpParams()
    .set('page', page.toString())
    .set('size', size.toString())
    .set('includeItems', includeItems ? 'true' : 'false');

return this.http.get<any>(
  `https://e-commerce.ap-south-1.elasticbeanstalk.com/api/admin/users/${userId}/profile`,
 { headers: this.getAuthHeaders(), params });

}
getUserOrders(userId: string, page: number, size: number) {
  return this.http.get(`/api/users/${userId}/orders?page=${page}&size=${size}`);
}


}
