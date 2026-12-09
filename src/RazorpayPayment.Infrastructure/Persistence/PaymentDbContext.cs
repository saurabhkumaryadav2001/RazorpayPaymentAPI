using Microsoft.EntityFrameworkCore;
using RazorpayPayment.Domain.Entities;
namespace RazorpayPayment.Infrastructure.Persistence;
public sealed class PaymentDbContext(DbContextOptions<PaymentDbContext> options):DbContext(options)
{
 public DbSet<PaymentOrder> PaymentOrders=>Set<PaymentOrder>();
 public DbSet<WebhookEvent> WebhookEvents=>Set<WebhookEvent>();
 protected override void OnModelCreating(ModelBuilder m)
 {
  m.Entity<PaymentOrder>(e=>{e.HasKey(x=>x.Id);e.HasIndex(x=>x.RazorpayOrderId).IsUnique();e.HasIndex(x=>x.RazorpayPaymentId).IsUnique().HasFilter("[RazorpayPaymentId] IS NOT NULL");e.Property(x=>x.RazorpayOrderId).HasMaxLength(64).IsRequired();e.Property(x=>x.Currency).HasMaxLength(3).IsRequired();e.Property(x=>x.Receipt).HasMaxLength(40).IsRequired();e.Property(x=>x.Status).HasConversion<string>().HasMaxLength(20);});
  m.Entity<WebhookEvent>(e=>{e.HasKey(x=>x.Id);e.HasIndex(x=>x.EventId).IsUnique();e.Property(x=>x.EventId).HasMaxLength(128);e.Property(x=>x.EventType).HasMaxLength(100);});
 }
}
