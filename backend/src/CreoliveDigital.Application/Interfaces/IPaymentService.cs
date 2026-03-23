using CreoliveDigital.Application.DTOs.Payments;

namespace CreoliveDigital.Application.Interfaces;

public interface IPaymentService
{
    IEnumerable<PricingPlanDto> GetPricingPlans();
    Task<CheckoutSessionResponseDto> CreateStripeCheckoutAsync(string userId, CreateCheckoutSessionDto dto);
    Task HandleStripeWebhookAsync(string payload, string stripeSignature);
    Task HandlePayHereNotifyAsync(PayHereNotifyDto dto);
    Task<IEnumerable<SubscriptionAdminDto>> GetAllSubscriptionsAsync();
    Task<bool> CancelSubscriptionAsync(int subscriptionId);
}
