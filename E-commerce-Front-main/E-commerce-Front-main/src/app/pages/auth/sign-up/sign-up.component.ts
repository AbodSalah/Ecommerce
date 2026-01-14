import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, FormsModule, ReactiveFormsModule } from '@angular/forms';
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
import { AppFloatingConfigurator } from '../../../layout/component/app.floatingconfigurator';

import { SignUpRequest } from '../../service/authintication/auth.interfaces';
import { SignUpService } from '../../service/authintication/sign-up.service';
import { finalize } from 'rxjs/operators';

@Component({
  selector: 'app-signup',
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
    ToastModule
    
  ],
  providers: [MessageService],
  templateUrl: './sign-up.component.html',
  styleUrls: ['./sign-up.component.css']
})
export class Signup implements OnInit {
  signupForm!: FormGroup;
  isLoading = false;
  showPassword: boolean = false;

  constructor(
    private fb: FormBuilder,
    private messageService: MessageService,
    private signUpService: SignUpService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.signupForm = this.fb.group({
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [
        Validators.required,
        Validators.minLength(8),
        Validators.pattern(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$/)
      ]]
    });
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.signupForm.get(fieldName);
    return !!field && field.invalid && (field.dirty || field.touched);
  }

  togglePassword(): void {
    this.showPassword = !this.showPassword;
  }

  onSubmit(): void {
    if (this.signupForm.invalid) {
      this.signupForm.markAllAsTouched();
      this.messageService.add({
        severity: 'error',
        summary: 'Error',
        detail: 'Please fix the validation errors before submitting the form.'
      });
      return;
    }

    this.isLoading = true;

    const signupData: SignUpRequest = {
      firstName: this.signupForm.value.firstName,
      lastName: this.signupForm.value.lastName,
      email: this.signupForm.value.email,
      password: this.signupForm.value.password
    };

    console.log('Submitting registration data:', signupData);

    this.signUpService.signUp(signupData)
      .pipe(finalize(() => this.isLoading = false))
      .subscribe({
        next: (response) => {
          console.log('Registration successful:', response);
          sessionStorage.removeItem('auth_token');
          sessionStorage.removeItem('auth_user');

          this.messageService.add({
            severity: 'success',
            summary: 'Success',
            detail: 'Registration successful! Please log in.'
          });

          setTimeout(() => {
            this.router.navigate(['/auth/login']);
          }, 1500);
        },
        error: (error) => {
          console.error('Registration error:', error);
          this.messageService.add({
            severity: 'error',
            summary: 'Registration Failed',
            detail: error.message || 'An error occurred during registration. Please try again.'
          });
        }
      });
  }

  signUpWithGoogle(): void {
    this.messageService.add({
      severity: 'info',
      summary: 'Google Sign Up',
      detail: 'Redirecting to Google...'
    });

    window.open('https://accounts.google.com/o/oauth2/auth', '_blank');
  }

  signUpWithFacebook(): void {
    this.messageService.add({
      severity: 'info',
      summary: 'Facebook Sign Up',
      detail: 'Redirecting to Facebook...'
    });

    window.open('https://www.facebook.com/v11.0/dialog/oauth', '_blank');
  }
}