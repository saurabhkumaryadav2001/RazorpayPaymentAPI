# RazorpayPaymentAPI

.NET 8 ASP.NET Core Web API starter for Razorpay Checkout with SQL Server.

## Included
- Server-side Razorpay order creation
- HMAC-SHA256 Checkout signature verification with constant-time comparison
- Webhook signature verification against the raw request body
- EF Core SQL Server persistence and webhook event deduplication
- Swagger, health endpoint, Docker Compose, unit tests and GitHub Actions CI

> Educational starter, not a production-ready payment platform. Before real fulfillment, add authenticated customer/order authorization, trusted cart pricing, amount and ownership checks, server-side captured-state confirmation, reconciliation, rate limiting, monitoring, and managed secret storage. Never fulfill from browser callback alone.

## Configure secrets
From `src/RazorpayPayment.API`:

```bash
dotnet user-secrets init
dotnet user-secrets set "Razorpay:KeyId" "rzp_test_REPLACE_ME"
dotnet user-secrets set "Razorpay:KeySecret" "REPLACE_ME"
dotnet user-secrets set "Razorpay:WebhookSecret" "REPLACE_ME"
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost,1433;Database=RazorpayPayments;User Id=sa;Password=Your_strong_Password123;TrustServerCertificate=True;Encrypt=False"
```

Never commit real credentials. Environment variables use double underscores, e.g. `Razorpay__KeyId`.

## Run
```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/RazorpayPayment.API
```
Swagger is at `/swagger` in Development.

Docker: copy `.env.example` to `.env`, replace placeholders, then run `docker compose up --build`. API: http://localhost:8080/swagger

## API
- `POST /api/payments/orders` body: `{ "amountInPaise": 50000, "currency": "INR", "receipt": "demo-001" }`
- `POST /api/payments/verify` body: `{ "paymentId": "<local-guid>", "razorpayOrderId": "order_x", "razorpayPaymentId": "pay_x", "razorpaySignature": "<checkout-signature>" }`
- `GET /api/payments/{paymentId}`
- `POST /api/webhooks/razorpay`

Configure the public HTTPS webhook URL in Razorpay and subscribe to `payment.captured`, `payment.failed`, and `order.paid`. Keep the webhook secret separate from API key secret.

Amounts are in paise. In a real store, calculate amounts from a persisted cart after validating customer ownership and server-side prices; do not trust browser-supplied amounts. A valid Checkout signature is not proof that funds are captured. Fulfill only after trusted captured-state confirmation. Webhook deliveries can repeat; event IDs are deduplicated.

See `database/schema.sql` for the reference schema. No credentials are included in source control.
