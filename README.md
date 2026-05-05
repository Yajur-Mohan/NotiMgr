# Yaj Customer Notification & Webhook Service

This is Yajur Mohan's PROG7311 ICE Task 2 part: **Automated Customer Notification & Webhook Service**.

The module provides:

- Automated SMS/email-style customer updates
- Recent notification history
- KPI cards for notifications sent, delivery rate, and webhooks triggered
- Webhook registration for enterprise client integrations
- Simple white/blue enterprise dashboard UI
- In-memory storage so it runs without a database
- Dockerfile for easy container setup later

## How to Run

Open a terminal in this folder and run:

```bash
dotnet run
```

Then open:

```text
http://localhost:5085
```

## API Endpoints

### Get KPI Cards

```http
GET /api/notifications/kpis
```

### Get Recent Notifications

```http
GET /api/notifications
```

### Create a Notification

```http
POST /api/notifications
Content-Type: application/json

{
  "trackingNumber": "LOG-2026-01",
  "customerName": "Yajur Mohan",
  "eventType": "Out for Delivery",
  "channel": "Sms",
  "recipient": "+27821234567"
}
```

### Register a Webhook

```http
POST /api/webhooks
Content-Type: application/json

{
  "clientName": "Demo Enterprise Client",
  "endpointUrl": "https://webhook.site/demo-endpoint",
  "secret": "demo-secret"
}
```

### Send a Test Webhook

```http
POST /api/webhooks/test
```

## Docker Commands

```bash
docker build -t yaj-notification-service .
docker run -p 8080:8080 yaj-notification-service
```

Then open:

```text
http://localhost:8080
```

## How the Database Team Can Extend It

Replace `InMemoryNotificationRepository.cs` with an EF Core repository connected to SQL Server, PostgreSQL, MySQL, or another database.

Suggested database tables:

- ShipmentNotifications
- WebhookSubscriptions
- WebhookDeliveryLogs
