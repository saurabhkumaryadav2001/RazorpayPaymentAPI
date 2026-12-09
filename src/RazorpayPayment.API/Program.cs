using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RazorpayPayment.Application.Abstractions;
using RazorpayPayment.Application.Services;
using RazorpayPayment.Infrastructure.Configuration;
using RazorpayPayment.Infrastructure.Gateways;
using RazorpayPayment.Infrastructure.Persistence;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddControllers();builder.Services.AddEndpointsApiExplorer();builder.Services.AddSwaggerGen();
builder.Services.Configure<RazorpayOptions>(builder.Configuration.GetSection(RazorpayOptions.SectionName));
builder.Services.AddDbContext<PaymentDbContext>(o=>o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<IPaymentRepository,PaymentRepository>();builder.Services.AddScoped<PaymentService>();
builder.Services.AddHttpClient<IRazorpayGateway,RazorpayGateway>((sp,c)=>{
 var cfg=sp.GetRequiredService<IOptions<RazorpayOptions>>().Value;
 if(string.IsNullOrWhiteSpace(cfg.KeyId)||string.IsNullOrWhiteSpace(cfg.KeySecret))throw new InvalidOperationException("Configure Razorpay KeyId and KeySecret.");
 c.BaseAddress=new Uri("https://api.razorpay.com/v1/");
 c.DefaultRequestHeaders.Authorization=new("Basic",Convert.ToBase64String(Encoding.UTF8.GetBytes($"{cfg.KeyId}:{cfg.KeySecret}")));
 c.Timeout=TimeSpan.FromSeconds(30);
});
builder.Services.AddHealthChecks().AddDbContextCheck<PaymentDbContext>();
var app=builder.Build();
if(app.Environment.IsDevelopment()){app.UseSwagger();app.UseSwaggerUI();}
app.UseHttpsRedirection();app.MapControllers();app.MapHealthChecks("/health");app.Run();
public partial class Program;
