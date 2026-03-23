using CreoliveDigital.Application.DTOs.Payments;
using CreoliveDigital.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CreoliveDigital.API.Controllers.Payments;

[ApiController]
[Route("api/payments")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    /// <summary>GET /api/payments/plans — public pricing plans</summary>
    [HttpGet("plans")]
    public IActionResult GetPlans()
    {
        var plans = _paymentService.GetPricingPlans();
        return Ok(plans);
    }

    /// <summary>POST /api/payments/stripe/checkout — create Stripe checkout session</summary>
    [HttpPost("stripe/checkout")]
    [Authorize]
    public async Task<IActionResult> CreateStripeCheckout([FromBody] CreateCheckoutSessionDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return Unauthorized();

        try
        {
            var session = await _paymentService.CreateStripeCheckoutAsync(userId, dto);
            return Ok(session);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>POST /api/payments/stripe/webhook — Stripe webhook handler</summary>
    [HttpPost("stripe/webhook")]
    [AllowAnonymous]
    public async Task<IActionResult> StripeWebhook()
    {
        var payload = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
        var stripeSignature = Request.Headers["Stripe-Signature"].FirstOrDefault() ?? "";

        try
        {
            await _paymentService.HandleStripeWebhookAsync(payload, stripeSignature);
            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>POST /api/payments/payhere/notify — PayHere IPN handler</summary>
    [HttpPost("payhere/notify")]
    [AllowAnonymous]
    public async Task<IActionResult> PayHereNotify([FromForm] PayHereNotifyDto dto)
    {
        try
        {
            await _paymentService.HandlePayHereNotifyAsync(dto);
            return Ok();
        }
        catch (InvalidOperationException)
        {
            return BadRequest("Invalid signature");
        }
    }
}
