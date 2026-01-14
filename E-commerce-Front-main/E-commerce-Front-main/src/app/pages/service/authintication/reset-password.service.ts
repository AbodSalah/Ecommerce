import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, tap } from 'rxjs/operators';
import { ResetPasswordRequest } from './auth.interfaces';

@Injectable({
  providedIn: 'root'
})
export class ResetPasswordService {
  private apiUrl = 'https://e-commerce.ap-south-1.elasticbeanstalk.com/api/Authentication/reset-password';

  constructor(private http: HttpClient) {}

  resetPassword(data: ResetPasswordRequest): Observable<any> {
    return this.http.post<any>(this.apiUrl, data).pipe(
      tap(response => {
        console.log('Password reset successful:', response);
      }),
      catchError(error => {
        console.error('Password reset failed:', error);
        return throwError(() => new Error(error.error?.message || 'Password reset failed.'));
      })
    );
  }
}
