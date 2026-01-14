import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ButtonModule } from 'primeng/button';
import { CheckboxModule } from 'primeng/checkbox';
import { InputTextModule } from 'primeng/inputtext';
import { PasswordModule } from 'primeng/password';
import { RippleModule } from 'primeng/ripple';
import { DividerModule } from 'primeng/divider';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';

import { LoginRequest } from '../../service/authintication/auth.interfaces';
import { LoginService } from '../../service/authintication/login.service';
import { catchError } from 'rxjs/operators';
import { of } from 'rxjs';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    FormsModule,
    ReactiveFormsModule,
    ButtonModule,
    CheckboxModule,
    InputTextModule,
    PasswordModule,
    RippleModule,
    DividerModule,
    ToastModule,
  ],
  providers: [MessageService],
  templateUrl: './log-in.component.html',
  styleUrls: ['./log-in.component.css']
})
export class Login implements OnInit {
  loginForm!: FormGroup;
  showPassword: boolean = false;

  constructor(
    private fb: FormBuilder,
    private router: Router,
    private loginService: LoginService,
    private messageService: MessageService
  ) {}

  ngOnInit(): void {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(8)]],
      rememberMe: [false]
    });
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.loginForm.get(fieldName);
    return !!field && field.invalid && (field.dirty || field.touched);
  }

  togglePassword(): void {
    this.showPassword = !this.showPassword;
  }

  onSubmit(): void {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      this.messageService.add({
        severity: 'error',
        summary: 'Validation Error',
        detail: 'Please fix the validation errors before submitting.'
      });
      return;
    }

    const loginData: LoginRequest = {
      email: this.loginForm.value.email,
      password: this.loginForm.value.password
    };

    console.log('Attempting login with:', loginData);

    this.loginService.login(loginData).pipe(
      catchError(error => {
        this.messageService.add({
          severity: 'error',
          summary: 'Login Failed',
          detail: error.message || 'Invalid email or password.'
        });
        return of(null);
      })
    ).subscribe(response => {
      if (response) {

        console.log("id:" ,response.id)
        this.messageService.add({
          severity: 'success',
          summary: 'Login Successful',
          detail: `Welcome ${response.role || 'User'}!`
        });

        if (response?.role?.toLowerCase() === 'admin') {
          this.router.navigate(['/admin']);
        } else {
          this.router.navigate(['']);
        }
      }
    });
  }

  signInWithGoogle(): void {
    this.messageService.add({
      severity: 'info',
      summary: 'Google Sign Up',
      detail: 'Redirecting to Google...'
    });

    window.open('https://accounts.google.com/o/oauth2/auth', '_blank');
  }

  signInWithFacebook(): void {
    this.messageService.add({
      severity: 'info',
      summary: 'Facebook Sign Up',
      detail: 'Redirecting to Facebook...'
    });

    window.open('https://www.facebook.com/v11.0/dialog/oauth', '_blank');
  }
}
