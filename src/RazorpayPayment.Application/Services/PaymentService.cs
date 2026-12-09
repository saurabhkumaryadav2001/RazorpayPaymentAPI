using System.Text.Json;
using RazorpayPayment.Application.Abstractions;
using RazorpayPayment.Application.Contracts;
using RazorpayPayment.Domain.Entities;
namespace RazorpayPayment.Application.Services;
public sealed class PaymentService(IPaymentRepository repository, IRazorpayGateway gateway)
{
 public async Task<CreatePaymentOrderResponse> CreateOrderAsync(CreatePaymentOrderRequest request, CancellationToken ct)
 {
  if(request.AmountInPaise<=0 || request.AmountInPaise>100_000_000) throw new ArgumentOutOfRangeException(nameof(request),"Invalid amount.");
  if(!string.Equals(request.Currency,"INR",StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Only INR is supported.");
  var receipt=string.IsNullOrWhiteSpace(request.Receipt)?Guid.NewGuid().ToString("N"):request.Receipt.Trim();
  if(receipt.Length>40) throw new ArgumentException("Receipt cannot exceed 40 characters.");
  var remote=await gateway.CreateOrderAsync(request.AmountInPaise,"INR",receipt,request.Notes,ct);
  var order=new PaymentOrder{RazorpayOrderId=remote.Id,AmountInPaise=remote.Amount,Currency=remote.Currency,Receipt=remote.Receipt};
  await repository.AddAsync(order,ct);
  return new(order.Id,order.RazorpayOrderId,order.AmountInPaise,order.Currency,gateway.PublicKeyId);
 }
 public async Task<bool> VerifyAsync(VerifyPaymentRequest request,CancellationToken ct)
 {
  var order=await repository.GetAsync(request.PaymentId,ct);
  if(order is null || order.RazorpayOrderId!=request.RazorpayOrderId) return false;
  if(!gateway.VerifyCheckoutSignature(request.RazorpayOrderId,request.RazorpayPaymentId,request.RazorpaySignature)) return false;
  return await repository.TryAttachPaymentAsync(order.Id,order.RazorpayOrderId,request.RazorpayPaymentId,ct);
 }
 public async Task<PaymentResponse?> GetAsync(Guid id,CancellationToken ct)
 {
  var p=await repository.GetAsync(id,ct);
  return p is null?null:new(p.Id,p.RazorpayOrderId,p.RazorpayPaymentId,p.AmountInPaise,p.Currency,p.Status,p.CreatedAtUtc);
 }
 public async Task<bool> HandleWebhookAsync(string rawBody,string signature,string eventId,string eventType,CancellationToken ct)
 {
  if(!gateway.VerifyWebhookSignature(rawBody,signature)) return false;
  using var doc=JsonDocument.Parse(rawBody);
  string? orderId=null,paymentId=null;
  if(doc.RootElement.TryGetProperty("payload",out var payload) && payload.TryGetProperty("payment",out var payment) && payment.TryGetProperty("entity",out var entity))
  {
   if(entity.TryGetProperty("order_id",out var o)) orderId=o.GetString();
   if(entity.TryGetProperty("id",out var p)) paymentId=p.GetString();
  }
  else if(doc.RootElement.TryGetProperty("payload",out payload) && payload.TryGetProperty("order",out var order) && order.TryGetProperty("entity",out var orderEntity) && orderEntity.TryGetProperty("id",out var orderValue)) orderId=orderValue.GetString();
  return await repository.ApplyWebhookAsync(eventId,eventType,orderId,paymentId,ct);
 }
}
