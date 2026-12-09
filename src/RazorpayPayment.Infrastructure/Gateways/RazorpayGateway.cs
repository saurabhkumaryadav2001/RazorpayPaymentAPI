using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using RazorpayPayment.Application.Abstractions;
using RazorpayPayment.Application.Contracts;
using RazorpayPayment.Infrastructure.Configuration;
namespace RazorpayPayment.Infrastructure.Gateways;
public sealed class RazorpayGateway(HttpClient http,IOptions<RazorpayOptions> options):IRazorpayGateway
{
 private readonly RazorpayOptions cfg=options.Value;
 public string PublicKeyId=>cfg.KeyId;
 public async Task<RazorpayOrderResult> CreateOrderAsync(long amountInPaise,string currency,string receipt,Dictionary<string,string>? notes,CancellationToken ct)
 {
  using var response=await http.PostAsJsonAsync("orders",new{amount=amountInPaise,currency,receipt,notes},ct);
  var body=await response.Content.ReadAsStringAsync(ct);
  if(!response.IsSuccessStatusCode) throw new HttpRequestException($"Razorpay order creation failed ({(int)response.StatusCode}).");
  using var json=JsonDocument.Parse(body);var root=json.RootElement;
  return new(root.GetProperty("id").GetString()!,root.GetProperty("amount").GetInt64(),root.GetProperty("currency").GetString()!,root.GetProperty("receipt").GetString()!);
 }
 public bool VerifyCheckoutSignature(string orderId,string paymentId,string signature)=>Verify($"{orderId}|{paymentId}",signature,cfg.KeySecret);
 public bool VerifyWebhookSignature(string rawBody,string signature)=>Verify(rawBody,signature,cfg.WebhookSecret);
 private static bool Verify(string payload,string signature,string secret)
 {
  if(string.IsNullOrWhiteSpace(secret)||string.IsNullOrWhiteSpace(signature))return false;
  byte[] supplied;try{supplied=Convert.FromHexString(signature);}catch(FormatException){return false;}
  var expected=HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret),Encoding.UTF8.GetBytes(payload));
  return supplied.Length==expected.Length&&CryptographicOperations.FixedTimeEquals(supplied,expected);
 }
}
