import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { MatSnackBar } from '@angular/material/snack-bar';
import { environment } from '../../../../environments/environment';

interface SubscriptionAdminDto {
  id: number;
  userId: string;
  userEmail: string;
  plan: string;
  status: string;
  provider: string;
  startedAt: string;
  expiresAt: string;
  amountPaid: number;
  currency: string;
}

@Component({
  selector: 'app-admin-subscriptions',
  standalone: false,
  templateUrl: './admin-subscriptions.component.html',
  styleUrls: ['./admin-subscriptions.component.scss'],
})
export class AdminSubscriptionsComponent implements OnInit {
  subscriptions: SubscriptionAdminDto[] = [];
  isLoading = true;
  displayedColumns = ['userEmail', 'plan', 'status', 'provider', 'amount', 'expires', 'actions'];

  constructor(private http: HttpClient, private snackBar: MatSnackBar) {}

  ngOnInit(): void {
    this.loadSubscriptions();
  }

  loadSubscriptions(): void {
    this.isLoading = true;
    this.http.get<SubscriptionAdminDto[]>(`${environment.apiUrl}/admin/subscriptions`).subscribe({
      next: (s) => { this.subscriptions = s; this.isLoading = false; },
      error: () => { this.isLoading = false; },
    });
  }

  cancel(id: number): void {
    if (!confirm('Cancel this subscription? The user will lose Premium access.')) return;
    this.http.delete(`${environment.apiUrl}/admin/subscriptions/${id}`).subscribe({
      next: () => {
        this.subscriptions = this.subscriptions.filter(s => s.id !== id);
        this.snackBar.open('Subscription cancelled.', 'Close', { duration: 3000 });
      },
      error: () => this.snackBar.open('Failed to cancel.', 'Close', { duration: 3000 }),
    });
  }
}
