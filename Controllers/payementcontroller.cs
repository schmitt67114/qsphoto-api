using Microsoft.AspNetCore.Mvc;
using Stripe.Checkout;

namespace QSPhoto.Api.Controllers;

[ApiController]
[Route("api/payment")]
public class PaymentController : ControllerBase
{
    [HttpPost("create-session")]
    public IActionResult CreateSession([FromBody] PaymentRequest request)
    {
        var options = new SessionCreateOptions
        {
            Mode = "payment",
            SuccessUrl = "https://example.com/success",
            CancelUrl = "https://example.com/cancel",
            LineItems = new List<SessionLineItemOptions>
            {
                new SessionLineItemOptions
                {
                    Quantity = 1,
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "eur",
                        UnitAmount = request.Amount,
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = "Photo QSPhoto"
                        }
                    }
                }
            }
        };

        var service = new SessionService();
        var session = service.Create(options);

        return Ok(new { session.Url, session.Id });
    }

    [HttpGet("status/{sessionId}")]
    public IActionResult CheckStatus(string sessionId)
    {
        var service = new SessionService();
        var session = service.Get(sessionId);

        return Ok(session.PaymentStatus);
    }
}

public class PaymentRequest
{
    public string PhotoPath { get; set; }
    public bool Print { get; set; }
    public string Email { get; set; }
    public long Amount { get; set; }
}