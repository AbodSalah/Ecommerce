import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class AuthStateService {
  private isAuthenticatedSubject = new BehaviorSubject<boolean>(!!sessionStorage.getItem('auth_token'));
  isAuthenticated$ = this.isAuthenticatedSubject.asObservable();

  logout(): void {
    sessionStorage.removeItem('auth_token');
    sessionStorage.removeItem('auth_user');
    this.isAuthenticatedSubject.next(false);
  }
}
