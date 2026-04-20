using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartParking.Application.DTOs.Payments;
using SmartParking.Application.Features.Payments;

namespace SmartParking.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/payment")]
public class PaymentController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [HttpPost("/api/payments")]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<ActionResult<PaymentResponse>> MakePayment(RecordPaymentRequest request, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new RecordPaymentCommand(request), cancellationToken));
    }
}
