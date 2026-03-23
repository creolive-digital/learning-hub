import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { MatSnackBar } from '@angular/material/snack-bar';
import { environment } from '../../../../../environments/environment';

@Component({
  selector: 'app-contributor-apply',
  standalone: false,
  templateUrl: './contributor-apply.component.html',
  styleUrls: ['./contributor-apply.component.scss'],
})
export class ContributorApplyComponent {
  form: FormGroup;
  isSubmitting = false;
  submitted = false;

  constructor(
    private fb: FormBuilder,
    private http: HttpClient,
    private router: Router,
    private snackBar: MatSnackBar
  ) {
    this.form = this.fb.group({
      motivation: ['', [Validators.required, Validators.minLength(100), Validators.maxLength(2000)]],
      sampleWorkUrl: ['', Validators.pattern(/^https?:\/\/.+/)],
    });
  }

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.isSubmitting = true;
    this.http.post(`${environment.apiUrl}/contributor/apply`, this.form.value).subscribe({
      next: () => {
        this.submitted = true;
        this.isSubmitting = false;
        this.snackBar.open('Application submitted! We will review it soon.', 'Close', { duration: 5000 });
      },
      error: (err) => {
        this.isSubmitting = false;
        const msg = err?.error?.message || 'Failed to submit application.';
        this.snackBar.open(msg, 'Close', { duration: 4000 });
      },
    });
  }

  get motivation() { return this.form.get('motivation')!; }
  get sampleWorkUrl() { return this.form.get('sampleWorkUrl')!; }
}
