namespace CreoliveDigital.Domain.Entities;

public enum SubscriptionPlan { Monthly, Yearly }
public enum SubscriptionStatus { Active, Expired, Cancelled }
public enum PaymentProvider { Stripe, PayHere }

public class Subscription : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public SubscriptionPlan Plan { get; set; } = SubscriptionPlan.Monthly;
    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;
    public PaymentProvider Provider { get; set; } = PaymentProvider.Stripe;
    public string? ExternalSubscriptionId { get; set; }
    public string? ExternalCustomerId { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; }
    public decimal AmountPaid { get; set; }
    public string Currency { get; set; } = "USD";

    // Navigation
    public AppUser User { get; set; } = null!;
}
