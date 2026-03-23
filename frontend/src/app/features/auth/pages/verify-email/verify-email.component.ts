import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { AuthService } from '../../../../core/services/auth.service';

@Component({
  selector: 'app-verify-email',
  standalone: false,
  templateUrl: './verify-email.component.html',
  styleUrls: ['./verify-email.component.scss'],
})
export class VerifyEmailComponent implements OnInit {
  state: 'loading' | 'success' | 'error' | 'sent' = 'loading';
  message = '';
  email = '';
  isResending = false;

  constructor(private route: ActivatedRoute, private authService: AuthService) {}

  ngOnInit(): void {
    const userId = this.route.snapshot.queryParamMap.get('userId');
    const token = this.route.snapshot.queryParamMap.get('token');
    this.email = this.route.snapshot.queryParamMap.get('email') ?? '';

    if (userId && token) {
      this.authService.verifyEmail(userId, token).subscribe({
        next: (res) => { this.state = 'success'; this.message = res.message; },
        error: (err) => { this.state = 'error'; this.message = err.error?.message ?? 'Verification failed.'; },
      });
    } else {
      // Landed here from register flow - just show "check your email" message
      this.state = 'sent';
    }
  }

  resend(): void {
    if (!this.email) return;
    this.isResending = true;
    this.authService.resendVerification(this.email).subscribe({
      next: () => { this.isResending = false; },
      error: () => { this.isResending = false; },
    });
  }
}
