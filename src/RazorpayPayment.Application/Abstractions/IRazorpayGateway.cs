using RazorpayPayment.Application.Contracts;
namespace RazorpayPayment.Application.Abstractions;
public interface IRazorpayGateway
{
 Task<RazorpayOrderResult> CreateOrderAsync(long amountInPaise, string currency, string receipt, Dictionary<string,string>? notes, CancellationToken ct);
 bool VerifyCheckoutSignature(string orderId, string paymentId, string signature);
 bool VerifyWebhookSignature(string rawBody, string signature);
 string PublicKeyId { get; }
}
