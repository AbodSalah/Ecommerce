import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class PromotionService {
  private apiUrl = 'https://e-commerce.ap-south-1.elasticbeanstalk.com/api/Promotions?isActive=true';

  constructor(private http: HttpClient) {}

  getActivePromotions(): Observable<any> {
    return this.http.get<any>(this.apiUrl);
  }
}
