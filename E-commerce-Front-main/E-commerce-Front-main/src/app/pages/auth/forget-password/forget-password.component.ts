import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { RippleModule } from 'primeng/ripple';
import { DividerModule } from 'primeng/divider';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';
import { AppFloatingConfigurator } from '../../../layout/component/app.floatingconfigurator';

import { ForgotPasswordRequest } from '../../service/authintication/auth.interfaces';
import { ForgetPasswordService } from '../../service/authintication/forget-password.service';
import { finalize } from 'rxjs/operators';

@Component({
  selector: 'app-forget-password',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    FormsModule,
    ReactiveFormsModule,
    ButtonModule,
    InputTextModule,
    RippleModule,
    DividerModule,
    ToastModule
],
  providers: [MessageService],
  templateUrl: './forget-password.component.html',
  styleUrls: ['./forget-password.component.css']
})
export class ForgetPassword implements OnInit {
  forgetPasswordForm!: FormGroup;
  isLoading = false;
  emailSent = false;

  constructor(
    private fb: FormBuilder,
    private messageService: MessageService,
    private forgetPasswordService: ForgetPasswordService
  ) {}

  ngOnInit(): void {
    this.forgetPasswordForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]]
    });
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.forgetPasswordForm.get(fieldName);
    return !!field && field.invalid && (field.dirty || field.touched);
  }

  onSubmit(): void {
    if (this.forgetPasswordForm.invalid) {
      this.forgetPasswordForm.markAllAsTouched();
      this.messageService.add({
        severity: 'error',
        summary: 'Error',
        detail: 'Please enter a valid email address.'
      });
      return;
    }

    this.isLoading = true;
    const forgotPasswordData: ForgotPasswordRequest = this.forgetPasswordForm.value;

    this.forgetPasswordService.forgotPassword(forgotPasswordData)
      .pipe(finalize(() => this.isLoading = false))
      .subscribe({
        next: () => {
          this.emailSent = true;
          this.messageService.add({
            severity: 'success',
            summary: 'Success',
            detail: 'Password reset link sent to your email.'
          });
        },
        error: (error) => {
          this.messageService.add({
            severity: 'error',
            summary: 'Request Failed',
            detail: error.message || 'Failed to send reset link. Please try again later.'
          });
        }
      });
  }
}
