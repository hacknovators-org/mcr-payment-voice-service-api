# Service Integration Guide

## Overview
This document explains how the **Authentication Service** (Java/Spring Boot) integrates with the **Payments Service** (C#/.NET) via Azure Service Bus.

## Architecture

```
┌─────────────────────────┐          ┌──────────────────────┐          ┌─────────────────────────┐
│  Auth Service (Java)    │          │  Azure Service Bus   │          │ Payments Service (C#)   │
│  Port: 8088             │ ────────>│  Queue               │ ────────>│  Port: 5135/7057        │
│                         │          │  user-authenticated  │          │                         │
└─────────────────────────┘          └──────────────────────┘          └─────────────────────────┘
```

## Message Flow

### 1. Authentication Event (Java → Service Bus)
When a user logs in or signs up:
- Java service publishes message to Service Bus **queue** named `user-authenticated`
- Message contains: `eventType`, `user`, `accessToken`, `refreshToken`, `expiresIn`, etc.

### 2. Message Consumption (Service Bus → C#)
- C# service continuously listens to the queue
- Deserializes the message into `AuthEvent` object
- Stores session in `InMemorySessionStore` with TTL
- Logs success/failure

### 3. Session Retrieval (API)
- GET `/api/sessions/{userId}` - Retrieve cached session by user ID

## Configuration

### Java Service (application.yaml)
```yaml
azure:
  servicebus:
    connection-string: "Endpoint=sb://devopsnamespaceservicebus.servicebus.windows.net/;..."
    entity-name: "user-authenticated"  # QUEUE name
```

### C# Service (appsettings.json)
```json
{
  "ServiceBus": {
    "ConnectionString": "Endpoint=sb://devopsnamespaceservicebus.servicebus.windows.net/;...",
    "QueueName": "user-authenticated"
  }
}
```

## Message Format

### Sent by Java Service
```json
{
  "eventType": "LOGIN",
  "user": {
    "id": "a1bb0e72-f683-4080-bb4a-ce3d5cb2133c",
    "email": "user@example.com",
    "email_confirmed_at": "2025-10-06T06:45:50.098045Z",
    "created_at": "2025-10-06T06:44:10.451457Z",
    "updated_at": "2025-10-06T19:47:09.168715Z"
  },
  "accessToken": "eyJhbGc...",
  "refreshToken": "f4v2qw...",
  "tokenType": "bearer",
  "expiresIn": 3600,
  "expiresAt": 3600,
  "timestamp": "2025-10-06T19:47:09.370884863Z"
}
```

### Consumed by C# Service
The `AuthEvent` class deserializes this JSON and stores:
- `AccessToken`, `RefreshToken`, `ExpiresIn` → `SessionInfo`
- User ID → Cache key
- TTL = `ExpiresIn` seconds

## API Endpoints

### Payments Service (C#)

#### 1. Get User Session
```http
GET http://localhost:5135/api/sessions/{userId}
```

**Response (Success):**
```json
{
  "success": true,
  "message": "Session found",
  "data": {
    "userId": "a1bb0e72-f683-4080-bb4a-ce3d5cb2133c",
    "accessToken": "eyJhbGc...",
    "refreshToken": "f4v2qw...",
    "expiresIn": 3600
  }
}
```

**Response (Not Found):**
```json
{
  "success": false,
  "message": "No active session found for user a1bb0e72-f683-4080-bb4a-ce3d5cb2133c"
}
```

#### 2. Health Check
```http
GET http://localhost:5135/api/health
```

**Response:**
```json
{
  "status": "healthy",
  "service": "micr-voice-payments-service",
  "timestamp": "2025-10-06T19:50:00.000Z"
}
```

## Testing with Postman

### Step 1: Login via Auth Service
```http
POST http://localhost:8088/api/auth/login
Content-Type: application/json

{
  "email": "collinsnesh04@gmail.com",
  "password": "your-password"
}
```

**Response:**
```json
{
  "access_token": "...",
  "refresh_token": "...",
  "user": {
    "id": "a1bb0e72-f683-4080-bb4a-ce3d5cb2133c",
    ...
  }
}
```

### Step 2: Wait for Message Processing
Check C# service logs for:
```
✅ Cached session for user collinsnesh04@gmail.com (ID: a1bb0e72-...) - Event: LOGIN, Expires in: 01:00:00
```

### Step 3: Retrieve Session from Payments Service
```http
GET http://localhost:5135/api/sessions/a1bb0e72-f683-4080-bb4a-ce3d5cb2133c
```

## Key Changes Made

### 1. **ServiceBusSettings.cs**
- ✅ Changed from `TopicName`/`SubscriptionName` to `QueueName`
- ✅ Matches Java service configuration (queue-based)

### 2. **AuthEvent.cs**
- ✅ Updated to match Java message format exactly
- ✅ Added JSON property name mappings
- ✅ Includes all fields: `eventType`, `user`, `accessToken`, etc.

### 3. **UserSessionConsumer.cs**
- ✅ Changed from topic/subscription to queue processor
- ✅ Parse user ID as GUID from string
- ✅ Enhanced logging with email, event type, TTL

### 4. **Program.cs**
- ✅ Wire up Service Bus with `AddServiceBus()`
- ✅ Add API endpoints for session retrieval
- ✅ Add health check endpoint

### 5. **appsettings.json**
- ✅ Updated with correct Service Bus connection string
- ✅ Changed to `QueueName` configuration
- ✅ Enhanced logging for debugging

## Troubleshooting

### Issue: Messages not being received
- ✅ Verify queue name matches in both services
- ✅ Check Service Bus connection string is correct
- ✅ Ensure queue exists in Azure Service Bus namespace

### Issue: Deserialization errors
- ✅ Verify message format matches `AuthEvent` class
- ✅ Check logs for JSON parsing errors
- ✅ Ensure property names match (case-sensitive)

### Issue: Session not found
- ✅ Check if message was processed (check logs)
- ✅ Verify TTL hasn't expired (default: expiresIn seconds)
- ✅ Ensure correct user ID is being used

## Next Steps

1. **Run Auth Service**: `mvn spring-boot:run` (Port 8088)
2. **Run Payments Service**: `dotnet run` (Port 5135/7057)
3. **Login via Auth Service**: POST to `/api/auth/login`
4. **Get Session**: GET `/api/sessions/{userId}` with user ID from login response
5. **Monitor Logs**: Watch both services for message flow

## Success Indicators

✅ Java service logs: `📤 Sent LOGIN event for user...`
✅ C# service logs: `✅ Cached session for user...`
✅ API returns session data with tokens

