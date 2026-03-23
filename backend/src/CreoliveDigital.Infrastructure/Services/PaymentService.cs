using CreoliveDigital.Application.DTOs.Payments;
using CreoliveDigital.Application.Interfaces;
using CreoliveDigital.Domain.Entities;
using CreoliveDigital.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Stripe;
using Stripe.Checkout;
using StripeSubscription = Stripe.Subscription;
using System.Security.Cryptography;
using System.Text;

namespace CreoliveDigital.Infrastructure.Services;

public class PaymentService : IPaymentService
{
    private readonly AppDbContext _db;
    private readonly UserManager<AppUser> _userManager;
    private readonly IConfiguration _config;

    private static readonly List<PricingPlanDto> _plans = new()
    {
        new PricingPlanDto(
            Id: "monthly",
            Name: "Premium Monthly",
            Description: "Full access to all premium lessons and content",
            PriceUsd: 9.99m,
            PriceLkr: 3200m,
            BillingPeriod: "month",
            Features: new[]
            {
                "All premium lessons unlocked",
                "Download resources",
                "Priority support",
                "Ad-free experience",
                "Early access to new content"
            },
            IsPopular: false
        ),
        new PricingPlanDto(
            Id: "yearly",
            Name: "Premium Yearly",
            Description: "Best value — save 40% with annual billing",
            PriceUsd: 71.88m,
            PriceLkr: 22900m,
            BillingPeriod: "year",
            Features: new[]
            {
                "All premium lessons unlocked",
                "Download resources",
                "Priority support",
                "Ad-free experience",
                "Early access to new content",
                "40% discount vs monthly"
            },
            IsPopular: true
        ),
    };

    public PaymentService(AppDbContext db, UserManager<AppUser> userManager, IConfiguration config)
    {
        _db = db;
        _userManager = userManager;
        _config = config;
    }

    public IEnumerable<PricingPlanDto> GetPricingPlans() => _plans;

    public async Task<CheckoutSessionResponseDto> CreateStripeCheckoutAsync(string userId, CreateCheckoutSessionDto dto)
    {
        var stripeSecretKey = _config["Stripe:SecretKey"];
        var plan = _plans.FirstOrDefault(p => p.Id == dto.PlanId)
            ?? throw new ArgumentException("Invalid plan");

        // If no Stripe key configured, return a mock for development
        if (string.IsNullOrEmpty(stripeSecretKey))
        {
            var mockId = $"cs_dev_{Guid.NewGuid():N}";
            return new CheckoutSessionResponseDto(mockId, dto.SuccessUrl + "?session_id=" + mockId);
        }

        StripeConfiguration.ApiKey = stripeSecretKey;

        var priceData = new SessionLineItemPriceDataOptions
        {
            Currency = "usd",
            UnitAmount = (long)(plan.PriceUsd * 100), // in cents
            Recurring = new SessionLineItemPriceDataRecurringOptions
            {
                Interval = plan.BillingPeriod == "year" ? "year" : "month",
            },
            ProductData = new SessionLineItemPriceDataProductDataOptions
            {
                Name = plan.Name,
                Description = plan.Description,
            },
        };

        var options = new SessionCreateOptions
        {
            PaymentMethodTypes = ["card"],
            LineItems =
            [
                new SessionLineItemOptions
                {
                    PriceData = priceData,
                    Quantity = 1,
                }
            ],
            Mode = "subscription",
            SuccessUrl = dto.SuccessUrl + "?session_id={CHECKOUT_SESSION_ID}",
            CancelUrl = dto.CancelUrl,
            ClientReferenceId = userId,
            Metadata = new Dictionary<string, string> { ["userId"] = userId, ["planId"] = plan.Id },
        };

        var service = new SessionService();
        var session = await service.CreateAsync(options);

        return new CheckoutSessionResponseDto(session.Id, session.Url);
    }

    public async Task HandleStripeWebhookAsync(string payload, string stripeSignature)
    {
        var webhookSecret = _config["Stripe:WebhookSecret"] ?? "";
        if (string.IsNullOrEmpty(webhookSecret))
        {
            // Dev mode: skip webhook signature verification
            return;
        }

        Event stripeEvent;
        try
        {
            stripeEvent = EventUtility.ConstructEvent(payload, stripeSignature, webhookSecret);
        }
        catch (StripeException)
        {
            throw new InvalidOperationException("Invalid Stripe webhook signature");
        }

        if (stripeEvent.Type == "checkout.session.completed")
        {
            var session = stripeEvent.Data.Object as Session;
            if (session == null) return;

            var userId = session.Metadata?.GetValueOrDefault("userId") ?? session.ClientReferenceId ?? "";
            var planId = session.Metadata?.GetValueOrDefault("planId") ?? "monthly";

            if (string.IsNullOrEmpty(userId)) return;

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return;

            var expiry = planId == "yearly"
                ? DateTime.UtcNow.AddYears(1)
                : DateTime.UtcNow.AddMonths(1);

            var sub = new Domain.Entities.Subscription
            {
                UserId = userId,
                Plan = planId == "yearly" ? SubscriptionPlan.Yearly : SubscriptionPlan.Monthly,
                Status = SubscriptionStatus.Active,
                Provider = PaymentProvider.Stripe,
                ExternalSubscriptionId = session.SubscriptionId,
                ExternalCustomerId = session.CustomerId,
                StartedAt = DateTime.UtcNow,
                ExpiresAt = expiry,
                AmountPaid = _plans.FirstOrDefault(p => p.Id == planId)?.PriceUsd ?? 0,
                Currency = "USD",
            };
            _db.Subscriptions.Add(sub);
            await _db.SaveChangesAsync();

            if (!await _userManager.IsInRoleAsync(user, "PremiumUser"))
                await _userManager.AddToRoleAsync(user, "PremiumUser");
        }
    }

    public async Task HandlePayHereNotifyAsync(PayHereNotifyDto dto)
    {
        // Verify md5sig
        var merchantSecret = _config["PayHere:MerchantSecret"] ?? "";
        var expectedHash = ComputeMd5(
            $"{dto.MerchantId}{dto.OrderId}{dto.PayhereAmount}{dto.PayhereCurrency}{dto.StatusCode}{ComputeMd5(merchantSecret).ToUpper()}"
        ).ToUpper();

        if (!string.Equals(dto.Md5sig, expectedHash, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Invalid PayHere signature");

        // Status 2 = success
        if (dto.StatusCode != "2") return;

        var userId = dto.CustomField1;
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return;

        // Parse plan from OrderId (e.g. "payhere-monthly-<userId>")
        var planId = dto.OrderId.Contains("yearly") ? "yearly" : "monthly";
        var expiry = planId == "yearly"
            ? DateTime.UtcNow.AddYears(1)
            : DateTime.UtcNow.AddMonths(1);

        var sub = new Domain.Entities.Subscription
        {
            UserId = userId,
            Plan = planId == "yearly" ? SubscriptionPlan.Yearly : SubscriptionPlan.Monthly,
            Status = SubscriptionStatus.Active,
            Provider = PaymentProvider.PayHere,
            ExternalSubscriptionId = dto.PaymentId,
            StartedAt = DateTime.UtcNow,
            ExpiresAt = expiry,
            AmountPaid = decimal.TryParse(dto.PayhereAmount, out var amt) ? amt : 0,
            Currency = dto.PayhereCurrency,
        };
        _db.Subscriptions.Add(sub);
        await _db.SaveChangesAsync();

        if (!await _userManager.IsInRoleAsync(user, "PremiumUser"))
            await _userManager.AddToRoleAsync(user, "PremiumUser");
    }

    public async Task<IEnumerable<SubscriptionAdminDto>> GetAllSubscriptionsAsync()
    {
        var subs = await _db.Subscriptions
            .Include(s => s.User)
            .OrderByDescending(s => s.StartedAt)
            .ToListAsync();

        return subs.Select(s => new SubscriptionAdminDto(
            s.Id, s.UserId, s.User?.Email ?? "",
            s.Plan.ToString(), s.Status.ToString(), s.Provider.ToString(),
            s.StartedAt, s.ExpiresAt, s.AmountPaid, s.Currency
        ));
    }

    public async Task<bool> CancelSubscriptionAsync(int subscriptionId)
    {
        var sub = await _db.Subscriptions.FindAsync(subscriptionId);
        if (sub == null) return false;

        sub.Status = SubscriptionStatus.Cancelled;
        await _db.SaveChangesAsync();

        // Remove PremiumUser role if no other active subs
        var hasActive = await _db.Subscriptions.AnyAsync(s =>
            s.UserId == sub.UserId && s.Id != sub.Id && s.Status == SubscriptionStatus.Active);
        if (!hasActive)
        {
            var user = await _userManager.FindByIdAsync(sub.UserId);
            if (user != null && await _userManager.IsInRoleAsync(user, "PremiumUser"))
                await _userManager.RemoveFromRoleAsync(user, "PremiumUser");
        }

        return true;
    }

    private static string ComputeMd5(string input)
    {
        var bytes = MD5.HashData(Encoding.UTF8.GetBytes(input));
        return BitConverter.ToString(bytes).Replace("-", "");
    }
}
