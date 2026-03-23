import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { MatSnackBar } from '@angular/material/snack-bar';
import { PaymentService, PricingPlan } from '../../../../core/services/payment.service';
import { AuthService } from '../../../../core/services/auth.service';
import { SeoService } from '../../../../core/services/seo.service';

@Component({
  selector: 'app-pricing-page',
  standalone: false,
  templateUrl: './pricing-page.component.html',
  styleUrls: ['./pricing-page.component.scss'],
})
export class PricingPageComponent implements OnInit {
  plans: PricingPlan[] = [];
  isLoading = true;
  isProcessing = false;

  freePlanFeatures = [
    'Access to all free lessons',
    'Community comments',
    'Use browser-based tools',
    'Blog reading',
  ];

  constructor(
    private paymentService: PaymentService,
    private authService: AuthService,
    private router: Router,
    private snackBar: MatSnackBar,
    private seo: SeoService
  ) {}

  ngOnInit(): void {
    this.seo.setPageMeta({
      title: 'Pricing — Creolive Digital',
      description: 'Choose a plan that fits your learning journey. Unlock all premium lessons with a Creolive subscription.',
    });
    this.paymentService.getPlans().subscribe({
      next: (plans) => { this.plans = plans; this.isLoading = false; },
      error: () => { this.isLoading = false; },
    });
  }

  subscribe(plan: PricingPlan): void {
    if (!this.authService.isLoggedIn) {
      this.router.navigate(['/auth/login'], { queryParams: { returnUrl: '/pricing' } });
      return;
    }
    if (this.authService.isPremium) {
      this.snackBar.open('You already have an active Premium subscription.', 'Close', { duration: 4000 });
      return;
    }
    this.isProcessing = true;
    this.paymentService.createStripeCheckout({
      planId: plan.id,
      successUrl: `${window.location.origin}/profile/subscription?success=true`,
      cancelUrl: `${window.location.origin}/pricing`,
    }).subscribe({
      next: (session) => {
        window.location.href = session.checkoutUrl;
      },
      error: () => {
        this.isProcessing = false;
        this.snackBar.open('Unable to start checkout. Please try again.', 'Close', { duration: 4000 });
      },
    });
  }

  subscribePayHere(plan: PricingPlan): void {
    if (!this.authService.isLoggedIn) {
      this.router.navigate(['/auth/login'], { queryParams: { returnUrl: '/pricing' } });
      return;
    }
    this.paymentService.initiatePayHere(plan);
  }

  get isLoggedIn(): boolean { return this.authService.isLoggedIn; }
  get isPremium(): boolean { return this.authService.isPremium; }
}
