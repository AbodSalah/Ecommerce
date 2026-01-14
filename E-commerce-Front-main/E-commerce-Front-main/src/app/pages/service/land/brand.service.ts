import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class BrandService {
  private apiUrl = 'https://e-commerce.ap-south-1.elasticbeanstalk.com/api/Brands?Active=true';

  constructor(private http: HttpClient) {}

  getActiveBrands(): Observable<any> {
    return this.http.get<any>(this.apiUrl);
  }
}
