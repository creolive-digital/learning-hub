import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { MatSnackBar } from '@angular/material/snack-bar';
import { ProfileService, SubscriptionInfo } from '../../../../core/services/profile.service';

@Component({
  selector: 'app-profile-subscription',
  standalone: false,
  templateUrl: './subscription.component.html',
  styleUrls: ['./subscription.component.scss'],
})
export class ProfileSubscriptionComponent implements OnInit {
  subscription: SubscriptionInfo | null = null;
  isLoading = true;
  justSubscribed = false;

  constructor(
    private profileService: ProfileService,
    private route: ActivatedRoute,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    // Handle return from Stripe checkout
    this.route.queryParams.subscribe(params => {
      if (params['success'] === 'true') {
        this.justSubscribed = true;
        this.snackBar.open('Payment successful! Your Premium access is now active.', 'Close', { duration: 6000 });
      }
    });

    this.loadSubscription();
  }

  loadSubscription(): void {
    this.isLoading = true;
    this.profileService.getSubscription().subscribe({
      next: (s) => { this.subscription = s; this.isLoading = false; },
      error: () => { this.isLoading = false; },
    });
  }

  get isPremium(): boolean { return this.subscription?.plan !== 'Free'; }
}
