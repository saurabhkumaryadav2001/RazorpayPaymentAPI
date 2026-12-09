namespace RazorpayPayment.Infrastructure.Configuration;
public sealed class RazorpayOptions { public const string SectionName="Razorpay"; public string KeyId { get; set; }=""; public string KeySecret { get; set; }=""; public string WebhookSecret { get; set; }=""; }
