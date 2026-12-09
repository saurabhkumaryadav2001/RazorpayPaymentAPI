namespace RazorpayPayment.Domain.Entities;
public enum PaymentStatus { Created, Pending, Authorized, Captured, Failed }
public sealed class PaymentOrder
{
 public Guid Id { get; set; } = Guid.NewGuid();
 public string RazorpayOrderId { get; set; } = "";
 public long AmountInPaise { get; set; }
 public string Currency { get; set; } = "INR";
 public string Receipt { get; set; } = "";
 public PaymentStatus Status { get; set; } = PaymentStatus.Created;
 public string? RazorpayPaymentId { get; set; }
 public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
 public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
