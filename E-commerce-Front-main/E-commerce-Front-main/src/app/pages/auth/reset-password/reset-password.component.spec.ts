import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ResetPassword } from './reset-password.component';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { ReactiveFormsModule } from '@angular/forms';
import { MessageService } from 'primeng/api';

describe('ResetPassword', () => {
  let component: ResetPassword;
  let fixture: ComponentFixture<ResetPassword>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        ResetPassword,
        NoopAnimationsModule,
        ReactiveFormsModule
      ],
      providers: [MessageService]
    }).compileComponents();
    
    fixture = TestBed.createComponent(ResetPassword);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should validate password input', () => {
    const passwordControl = component.resetPasswordForm.controls['password'];
    
    // Empty password
    passwordControl.setValue('');
    expect(passwordControl.valid).toBeFalsy();
    expect(passwordControl.hasError('required')).toBeTruthy();
    
    // Too short password
    passwordControl.setValue('Abc123');
    expect(passwordControl.valid).toBeFalsy();
    expect(passwordControl.hasError('minlength')).toBeTruthy();
    
    // Missing uppercase letter
    passwordControl.setValue('abcdefg123');
    expect(passwordControl.valid).toBeFalsy();
    expect(passwordControl.hasError('pattern')).toBeTruthy();
    
    // Missing lowercase letter
    passwordControl.setValue('ABCDEFG123');
    expect(passwordControl.valid).toBeFalsy();
    expect(passwordControl.hasError('pattern')).toBeTruthy();
    
    // Missing number
    passwordControl.setValue('ABCDEFGhij');
    expect(passwordControl.valid).toBeFalsy();
    expect(passwordControl.hasError('pattern')).toBeTruthy();
    
    // Valid password
    passwordControl.setValue('Password123');
    expect(passwordControl.valid).toBeTruthy();
  });
  
  it('should validate password matching', () => {
    const passwordControl = component.resetPasswordForm.controls['password'];
    const confirmPasswordControl = component.resetPasswordForm.controls['confirmPassword'];
    
    // Set a valid password
    passwordControl.setValue('Password123');
    
    // Non-matching confirmation
    confirmPasswordControl.setValue('Password456');
    fixture.detectChanges();
    
    expect(confirmPasswordControl.hasError('passwordMismatch')).toBeTruthy();
    expect(component.resetPasswordForm.valid).toBeFalsy();
    
    // Matching confirmation
    confirmPasswordControl.setValue('Password123');
    fixture.detectChanges();
    
    expect(confirmPasswordControl.valid).toBeTruthy();
    expect(component.resetPasswordForm.valid).toBeTruthy();
  });
});