import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, AbstractControl } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MatSnackBar } from '@angular/material/snack-bar';
import { AuthService } from '../../../../core/services/auth.service';

function passwordMatchValidator(control: AbstractControl) {
  const pw = control.get('newPassword');
  const confirm = control.get('confirmPassword');
  if (pw && confirm && pw.value !== confirm.value) {
    confirm.setErrors({ passwordMismatch: true });
  } else if (confirm?.errors?.['passwordMismatch']) {
    confirm.setErrors(null);
  }
  return null;
}

@Component({
  selector: 'app-reset-password',
  standalone: false,
  templateUrl: './reset-password.component.html',
  styleUrls: ['./reset-password.component.scss'],
})
export class ResetPasswordComponent implements OnInit {
  form: FormGroup;
  isLoading = false;
  hidePassword = true;
  success = false;
  email = '';
  token = '';

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private route: ActivatedRoute,
    private router: Router,
    private snackBar: MatSnackBar
  ) {
    this.form = this.fb.group({
      newPassword: ['', [Validators.required, Validators.minLength(8),
        Validators.pattern(/^(?=.*[A-Z])(?=.*\d)(?=.*[!@#$%^&*]).+$/)]],
      confirmPassword: ['', Validators.required],
    }, { validators: passwordMatchValidator });
  }

  ngOnInit(): void {
    this.email = this.route.snapshot.queryParamMap.get('email') ?? '';
    this.token = this.route.snapshot.queryParamMap.get('token') ?? '';
    if (!this.email || !this.token) {
      this.snackBar.open('Invalid reset link.', 'Close', { duration: 5000 });
      this.router.navigate(['/auth/forgot-password']);
    }
  }

  get newPassword() { return this.form.get('newPassword')!; }
  get confirmPassword() { return this.form.get('confirmPassword')!; }

  onSubmit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.isLoading = true;
    this.authService.resetPassword({
      email: this.email,
      token: this.token,
      newPassword: this.newPassword.value,
      confirmPassword: this.confirmPassword.value,
    }).subscribe({
      next: () => { this.isLoading = false; this.success = true; },
      error: (err) => {
        this.isLoading = false;
        this.snackBar.open(err.error?.message ?? 'Password reset failed.', 'Close', { duration: 5000 });
      },
    });
  }
}
