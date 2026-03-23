namespace CreoliveDigital.Application.DTOs.Payments;

public record PricingPlanDto(
    string Id,
    string Name,
    string Description,
    decimal PriceUsd,
    decimal PriceLkr,
    string BillingPeriod,
    IEnumerable<string> Features,
    bool IsPopular
);

public record CreateCheckoutSessionDto(
    string PlanId,
    string SuccessUrl,
    string CancelUrl
);

public record CheckoutSessionResponseDto(
    string SessionId,
    string CheckoutUrl
);

public record PayHereNotifyDto(
    string MerchantId,
    string OrderId,
    string PaymentId,
    string PayhereAmount,
    string PayhereCurrency,
    string StatusCode,
    string Md5sig,
    string CustomField1  // UserId
);

public record SubscriptionAdminDto(
    int Id,
    string UserId,
    string UserEmail,
    string Plan,
    string Status,
    string Provider,
    DateTime StartedAt,
    DateTime ExpiresAt,
    decimal AmountPaid,
    string Currency
);
