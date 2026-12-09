using Microsoft.AspNetCore.Mvc;
using RazorpayPayment.Application.Contracts;
using RazorpayPayment.Application.Services;
namespace RazorpayPayment.API.Controllers;
[ApiController]
[Route("api/payments")]
public sealed class PaymentsController(PaymentService service):ControllerBase
{
 [HttpPost("orders")]
 public async Task<IActionResult> CreateOrder([FromBody]CreatePaymentOrderRequest request,CancellationToken ct)
 {
  try{var result=await service.CreateOrderAsync(request,ct);return CreatedAtAction(nameof(Get),new{paymentId=result.PaymentId},result);}
  catch(ArgumentException ex){return BadRequest(new{error=ex.Message});}
 }
 [HttpPost("verify")]
 public async Task<IActionResult> Verify([FromBody]VerifyPaymentRequest request,CancellationToken ct)
 {
  var ok=await service.VerifyAsync(request,ct);return ok?Ok(new{verified=true,message="Signature verified; wait for captured status before fulfillment."}):BadRequest(new{verified=false,message="Payment verification failed."});
 }
 [HttpGet("{paymentId:guid}")]
 public async Task<IActionResult> Get(Guid paymentId,CancellationToken ct){var result=await service.GetAsync(paymentId,ct);return result is null?NotFound():Ok(result);}
}
