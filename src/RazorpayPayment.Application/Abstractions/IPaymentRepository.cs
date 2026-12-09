using RazorpayPayment.Domain.Entities;
namespace RazorpayPayment.Application.Abstractions;
public interface IPaymentRepository
{
 Task AddAsync(PaymentOrder order, CancellationToken ct);
 Task<PaymentOrder?> GetAsync(Guid id, CancellationToken ct);
 Task<bool> TryAttachPaymentAsync(Guid id, string orderId, string paymentId, CancellationToken ct);
 Task<bool> ApplyWebhookAsync(string eventId, string eventType, string? orderId, string? paymentId, CancellationToken ct);
}
