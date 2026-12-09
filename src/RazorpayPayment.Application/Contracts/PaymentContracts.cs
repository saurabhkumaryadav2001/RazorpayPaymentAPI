using RazorpayPayment.Domain.Entities;
namespace RazorpayPayment.Application.Contracts;
public sealed record CreatePaymentOrderRequest(long AmountInPaise, string Currency = "INR", string? Receipt = null, Dictionary<string,string>? Notes = null);
public sealed record CreatePaymentOrderResponse(Guid PaymentId, string RazorpayOrderId, long AmountInPaise, string Currency, string KeyId);
public sealed record VerifyPaymentRequest(Guid PaymentId, string RazorpayOrderId, string RazorpayPaymentId, string RazorpaySignature);
public sealed record PaymentResponse(Guid Id, string RazorpayOrderId, string? RazorpayPaymentId, long AmountInPaise, string Currency, PaymentStatus Status, DateTimeOffset CreatedAtUtc);
public sealed record RazorpayOrderResult(string Id, long Amount, string Currency, string Receipt);
