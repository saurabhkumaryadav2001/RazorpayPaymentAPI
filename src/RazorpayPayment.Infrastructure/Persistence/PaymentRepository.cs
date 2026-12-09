using Microsoft.EntityFrameworkCore;
using RazorpayPayment.Application.Abstractions;
using RazorpayPayment.Domain.Entities;
namespace RazorpayPayment.Infrastructure.Persistence;
public sealed class PaymentRepository(PaymentDbContext db):IPaymentRepository
{
 public async Task AddAsync(PaymentOrder order,CancellationToken ct){db.PaymentOrders.Add(order);await db.SaveChangesAsync(ct);}
 public Task<PaymentOrder?> GetAsync(Guid id,CancellationToken ct)=>db.PaymentOrders.SingleOrDefaultAsync(x=>x.Id==id,ct);
 public async Task<bool> TryAttachPaymentAsync(Guid id,string orderId,string paymentId,CancellationToken ct)
 {
  var p=await db.PaymentOrders.SingleOrDefaultAsync(x=>x.Id==id&&x.RazorpayOrderId==orderId,ct);
  if(p is null||(p.RazorpayPaymentId is not null&&p.RazorpayPaymentId!=paymentId))return false;
  p.RazorpayPaymentId=paymentId;if(p.Status==PaymentStatus.Created)p.Status=PaymentStatus.Pending;p.UpdatedAtUtc=DateTimeOffset.UtcNow;await db.SaveChangesAsync(ct);return true;
 }
 public async Task<bool> ApplyWebhookAsync(string eventId,string eventType,string? orderId,string? paymentId,CancellationToken ct)
 {
  if(string.IsNullOrWhiteSpace(eventId))return false;
  if(await db.WebhookEvents.AnyAsync(x=>x.EventId==eventId,ct))return true;
  var evt=new WebhookEvent{EventId=eventId,EventType=eventType};db.WebhookEvents.Add(evt);
  try
  {
   if(!string.IsNullOrWhiteSpace(orderId))
   {
    var p=await db.PaymentOrders.SingleOrDefaultAsync(x=>x.RazorpayOrderId==orderId,ct);
    if(p is not null){if(!string.IsNullOrWhiteSpace(paymentId))p.RazorpayPaymentId=paymentId;p.Status=eventType switch{"payment.captured" or "order.paid"=>PaymentStatus.Captured,"payment.failed"=>PaymentStatus.Failed,"payment.authorized"=>PaymentStatus.Authorized,_=>p.Status};p.UpdatedAtUtc=DateTimeOffset.UtcNow;}
   }
   evt.Processed=true;await db.SaveChangesAsync(ct);return true;
  }
  catch(DbUpdateException){db.ChangeTracker.Clear();return await db.WebhookEvents.AnyAsync(x=>x.EventId==eventId,ct);}
 }
}
