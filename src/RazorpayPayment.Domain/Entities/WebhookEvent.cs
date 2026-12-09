namespace RazorpayPayment.Domain.Entities;
public sealed class WebhookEvent
{
 public Guid Id { get; set; } = Guid.NewGuid();
 public string EventId { get; set; } = "";
 public string EventType { get; set; } = "";
 public DateTimeOffset ReceivedAtUtc { get; set; } = DateTimeOffset.UtcNow;
 public bool Processed { get; set; }
 public string? ProcessingError { get; set; }
}
