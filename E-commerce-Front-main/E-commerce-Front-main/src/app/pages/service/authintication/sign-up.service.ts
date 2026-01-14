import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, tap } from 'rxjs/operators';
import { SignUpRequest, AuthResponse } from './auth.interfaces';

@Injectable({ providedIn: 'root' })
export class SignUpService {
  private apiUrl = 'https://e-commerce.ap-south-1.elasticbeanstalk.com/api';

  constructor(private http: HttpClient) {}

  signUp(userData: SignUpRequest): Observable<AuthResponse> {
    const url = `${this.apiUrl}/authentication/register`;
    const headers = new HttpHeaders({ 'Content-Type': 'application/json' });
    return this.http.post<AuthResponse>(url, userData, { headers }).pipe(
      tap(response => {
        console.log('Signup success:', response);
        sessionStorage.setItem('auth_token', response.token);
        sessionStorage.setItem('auth_user', JSON.stringify(response));
      }),
      catchError(error => {
        return throwError(() => new Error('Signup failed'));
      })
    );
  }
}
