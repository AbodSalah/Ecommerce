import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, tap } from 'rxjs/operators';
import { ForgotPasswordRequest } from './auth.interfaces';

@Injectable({ providedIn: 'root' })
export class ForgetPasswordService {
  private apiUrl = 'https://e-commerce.ap-south-1.elasticbeanstalk.com/api';

  constructor(private http: HttpClient) {}

  forgotPassword(email: ForgotPasswordRequest): Observable<any> {
    const url = `${this.apiUrl}/authentication/request-password-reset`;
    return this.http.post<any>(url, email).pipe(
      tap(() => console.log('Forgot password sent')),
      catchError(error => throwError(() => new Error('Forgot password failed')))
    );
  }
}
