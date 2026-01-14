import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, throwError, BehaviorSubject } from 'rxjs';
import { catchError, tap } from 'rxjs/operators';
import { LoginRequest, AuthResponse } from './auth.interfaces';

@Injectable({ providedIn: 'root' })
export class LoginService {
  private apiUrl = 'https://e-commerce.ap-south-1.elasticbeanstalk.com/api';
  private tokenKey = 'auth_token';
  private isAuthenticatedSubject = new BehaviorSubject<boolean>(this.hasValidToken());
  public isAuthenticated$ = this.isAuthenticatedSubject.asObservable();

  constructor(private http: HttpClient) {
    this.isAuthenticatedSubject.next(this.hasValidToken());
    console.log('AuthService initialized. User authenticated:', this.hasValidToken());
  }

  public getToken(): string | null {
    try {
      return sessionStorage.getItem(this.tokenKey);
    } catch (error) {
      console.error('Error retrieving token:', error);
      return null;
    }
  }

  public hasValidToken(): boolean {
    try {
      const token = this.getToken();
      return !!token;
    } catch (error) {
      console.error('Error validating token:', error);
      return false;
    }
  }

  login(loginData: LoginRequest): Observable<AuthResponse> {
    console.group('Login Process');
    const url = `${this.apiUrl}/authentication/login`;
    return this.http.post<AuthResponse>(url, loginData).pipe(
      tap(response => {
        console.log('Login success:', response);
        sessionStorage.setItem(this.tokenKey, response.token);
        sessionStorage.setItem('auth_user', JSON.stringify(response));
        this.isAuthenticatedSubject.next(true);
        console.groupEnd();
      }),
      catchError(error => {
        console.groupEnd();
        return throwError(() => new Error(error.error?.message || 'Login failed'));
      })
    );
  }

  public isAuthenticated(): boolean {
    const isAuth = this.isAuthenticatedSubject.value;
    console.log('Authentication status checked:', isAuth);
    return isAuth;
  }

  public isLoggedIn(): boolean {
    return this.hasValidToken();
  }
}
