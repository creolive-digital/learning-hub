import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthService } from './auth.service';

export interface PricingPlan {
  id: string;
  name: string;
  description: string;
  priceUsd: number;
  priceLkr: number;
  billingPeriod: string;
  features: string[];
  isPopular: boolean;
}

export interface CreateCheckoutRequest {
  planId: string;
  successUrl: string;
  cancelUrl: string;
}

export interface CheckoutSessionResponse {
  sessionId: string;
  checkoutUrl: string;
}

@Injectable({ providedIn: 'root' })
export class PaymentService {
  private api = `${environment.apiUrl}/payments`;

  constructor(private http: HttpClient, private authService: AuthService) {}

  getPlans(): Observable<PricingPlan[]> {
    return this.http.get<PricingPlan[]>(`${this.api}/plans`);
  }

  createStripeCheckout(dto: CreateCheckoutRequest): Observable<CheckoutSessionResponse> {
    return this.http.post<CheckoutSessionResponse>(`${this.api}/stripe/checkout`, dto);
  }

  /** Build PayHere payment form and submit it (browser redirect) */
  initiatePayHere(plan: PricingPlan): void {
    const user = this.authService.currentUser;
    if (!user) return;

    const orderId = `payhere-${plan.id}-${user.id}`;
    const form = document.createElement('form');
    form.method = 'POST';
    form.action = 'https://sandbox.payhere.lk/pay/checkout'; // use live URL in production

    const fields: Record<string, string> = {
      merchant_id: '1211149', // replace with real merchant ID via env
      return_url: `${window.location.origin}/profile/subscription?success=true`,
      cancel_url: `${window.location.origin}/pricing`,
      notify_url: `${environment.apiUrl}/payments/payhere/notify`,
      order_id: orderId,
      items: plan.name,
      currency: 'LKR',
      amount: plan.priceLkr.toFixed(2),
      first_name: user.fullName?.split(' ')[0] || user.email.split('@')[0],
      last_name: user.fullName?.split(' ').slice(1).join(' ') || '',
      email: user.email,
      phone: '0771234567',
      address: 'No Address',
      city: 'Colombo',
      country: 'Sri Lanka',
      custom_1: user.id,
    };

    Object.entries(fields).forEach(([name, value]) => {
      const input = document.createElement('input');
      input.type = 'hidden';
      input.name = name;
      input.value = value;
      form.appendChild(input);
    });

    document.body.appendChild(form);
    form.submit();
    document.body.removeChild(form);
  }
}
