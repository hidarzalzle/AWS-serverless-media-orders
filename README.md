# ServerlessMediaOrders

Production-style **ASP.NET Core 8 Web API** demo that showcases a practical media-order workflow integrated with AWS services:

- **Amazon RDS (PostgreSQL)** for durable order storage
- **Amazon S3** for direct file uploads via pre-signed URLs
- **Amazon DynamoDB** for immutable order status event history
- **AWS Lambda (.NET isolated)** for serverless background processing simulation
- **API Gateway** invocation model for Lambda trigger flow

---

## Architecture (Clean Architecture Inspired)

```text
┌────────────────────────────────────────────────────────────────┐
│                      ServerlessMediaOrders.Api                │
│               Controllers + Middleware + DI bootstrap          │
└───────────────┬────────────────────────────────────────────────┘
                │
                ▼
┌────────────────────────────────────────────────────────────────┐
│                   ServerlessMediaOrders.Application            │
│          Use cases (OrderService, FileService), interfaces     │
└───────────────┬────────────────────────────────────────────────┘
                │
                ▼
┌────────────────────────────────────────────────────────────────┐
│                  ServerlessMediaOrders.Infrastructure          │
│ EF Core DbContext (RDS), Repositories, AWS SDK services        │
│ (S3Service, DynamoDbService), dependency injection wiring       │
└───────────────┬────────────────────────────────────────────────┘
                │
                ▼
┌────────────────────────────────────────────────────────────────┐
│                    ServerlessMediaOrders.Domain               │
│                   Entities + enums + core models               │
└────────────────────────────────────────────────────────────────┘

┌────────────────────────────────────────────────────────────────┐
│                 ServerlessMediaOrders.Lambda                  │
│ .NET isolated Lambda handler updates order status + events     │
└────────────────────────────────────────────────────────────────┘
```

---

## AWS Services Breakdown

### 1) RDS (PostgreSQL)
- Stores `Order` records via **Entity Framework Core**.
- Repository pattern is implemented by `OrderRepository`.
- Order fields:
  - `Id` (GUID)
  - `UserId` (string)
  - `FileKey` (S3 key)
  - `Status` (`Pending`, `Processing`, `Completed`, `Failed`)
  - `CreatedAt` (UTC timestamp)

### 2) S3
- Endpoint `POST /files/presigned-url` generates upload URLs.
- Upload happens directly from client to S3 (no file stream through API).
- S3 integration wrapped behind `IS3Service` abstraction.

### 3) DynamoDB
- Table: `OrderStatusEvents`
- Partition key: `OrderId`
- Sort key: `Timestamp`
- Every order status transition writes an event through `IDynamoDbService`.

### 4) Lambda
- Project included: `src/ServerlessMediaOrders.Lambda`
- Simulates processing:
  1. Reads `OrderId` from API Gateway payload
  2. Sets status to `Processing`
  3. Writes DynamoDB event
  4. Waits 2 seconds
  5. Sets status to `Completed`

### 5) API Gateway (Simulation)
- Lambda handler expects a standard `APIGatewayProxyRequest` body.
- Example event payload included in:
  - `src/ServerlessMediaOrders.Lambda/sample-apigateway-event.json`

---

## Project Structure

```text
.
├── ServerlessMediaOrders.sln
├── Dockerfile
├── docker-compose.yml
├── docs/
│   └── aws-iam-policy.json
└── src/
    ├── ServerlessMediaOrders.Api/
    ├── ServerlessMediaOrders.Application/
    ├── ServerlessMediaOrders.Domain/
    ├── ServerlessMediaOrders.Infrastructure/
    └── ServerlessMediaOrders.Lambda/
```

---

## Setup Instructions

> Prerequisites: .NET 8 SDK, Docker (optional), AWS account/resources.

### 1) Clone
```bash
git clone https://github.com/your-username/ServerlessMediaOrders.git
cd ServerlessMediaOrders
```

### 2) Configure environment variables
```bash
export AWS_ACCESS_KEY_ID="your-access-key"
export AWS_SECRET_ACCESS_KEY="your-secret-key"
export AWS_REGION="us-east-1"
```

### 3) Configure app settings
Copy and edit:
- `src/ServerlessMediaOrders.Api/appsettings.Development.json`

Set:
- PostgreSQL connection string
- S3 bucket name
- DynamoDB table name

### 4) Start PostgreSQL locally via Docker Compose
```bash
docker compose up -d postgres
```

### 5) Run API
```bash
dotnet run --project src/ServerlessMediaOrders.Api
```

### 6) Run Lambda locally (optional simulation)
```bash
dotnet run --project src/ServerlessMediaOrders.Lambda
```

---

## Environment Variables

| Variable | Purpose |
|---|---|
| `AWS_ACCESS_KEY_ID` | AWS SDK credential |
| `AWS_SECRET_ACCESS_KEY` | AWS SDK credential secret |
| `AWS_REGION` | AWS region |
| `ConnectionStrings__PostgreSql` | PostgreSQL connection string override |
| `AWS__S3BucketName` | S3 bucket used for uploads |
| `AWS__DynamoDbTableName` | DynamoDB events table |

---

## API Endpoints

### Orders (RDS)
- `POST /orders` → create order
- `GET /orders/{id}` → get order by id
- `GET /orders` → list orders
- `PUT /orders/{id}/status` → update status

### Files (S3)
- `POST /files/presigned-url` → generate pre-signed upload URL

---

## Example Requests (curl)

### Create pre-signed URL
```bash
curl -X POST http://localhost:5108/files/presigned-url \
  -H "Content-Type: application/json" \
  -d '{"fileName":"sample.mp4"}'
```

### Create order
```bash
curl -X POST http://localhost:5108/orders \
  -H "Content-Type: application/json" \
  -d '{"userId":"user-123","fileKey":"orders/2026/01/01/example-sample.mp4"}'
```

### Update order status
```bash
curl -X PUT http://localhost:5108/orders/<order-id>/status \
  -H "Content-Type: application/json" \
  -d '{"status":"Completed","message":"Manual override"}'
```

---

## API Gateway + Lambda Local Testing Notes

Use `sample-apigateway-event.json` as a reference to test payload shape when invoking Lambda.

Typical API Gateway mapping body:
```json
{
  "orderId": "11111111-1111-1111-1111-111111111111"
}
```

In production, API Gateway would route `POST /process-order` to the deployed Lambda function.

---

## Docker Support

### Build and run API container
```bash
docker compose up --build
```

Includes:
- API container on `http://localhost:8080`
- PostgreSQL on `localhost:5432`

---

## IAM Policy Sample

A starter IAM policy is included at:
- `docs/aws-iam-policy.json`

Adjust ARNs/resources to your account before use.

---

## Future Improvements

- Add authentication/authorization (Cognito/JWT)
- Add FluentValidation for request validation
- Add health checks and readiness probes
- Add integration tests with Testcontainers
- Add OpenTelemetry traces + metrics
- Add outbox/event bus for resilient status updates
- Add CDK/Terraform templates for full infrastructure provisioning

---

## Notes

This repository is intentionally structured for portfolio/demo clarity while keeping implementation patterns production-friendly (DI, async flows, service abstractions, repository pattern, middleware-based exception handling, and modular projects).
