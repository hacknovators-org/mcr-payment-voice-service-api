# Testing Guide - Service Integration

## 🚀 Quick Start

### Prerequisites
1. ✅ Java Auth Service running on port **8088**
2. ✅ C# Payments Service running on port **5135** or **7057**
3. ✅ Azure Service Bus queue `user-authenticated` exists
4. ✅ Postman installed

## 📋 Step-by-Step Testing

### Step 1: Start Services

#### Start Auth Service (Java)
```bash
cd /workspaces/auth-service
mvn spring-boot:run
```

#### Start Payments Service (C#)
```bash
cd /workspaces/micr-voice-payments-service
dotnet run
```

### Step 2: Test with Postman

#### Option A: Use Postman Collection
1. Import `Postman_Collection.json` into Postman
2. Run requests in order:
   - **Request 1**: Login User
   - **Request 3**: Get User Session (wait 2-3 seconds after login)

#### Option B: Manual Testing

**1. Login to Auth Service**
```http
POST http://localhost:8088/api/auth/login
Content-Type: application/json

{
  "email": "collinsnesh04@gmail.com",
  "password": "your-password"
}
```

**Expected Response:**
```json
{
  "access_token": "eyJhbGc...",
  "refresh_token": "f4v2qw...",
  "token_type": "bearer",
  "expires_in": 3600,
  "user": {
    "id": "a1bb0e72-f683-4080-bb4a-ce3d5cb2133c",
    "email": "collinsnesh04@gmail.com",
    "email_confirmed_at": "2025-10-06T06:45:50.098045Z",
    "created_at": "2025-10-06T06:44:10.451457Z",
    "updated_at": "2025-10-06T19:47:09.168715Z"
  }
}
```

**2. Wait 2-3 seconds for message processing**

Check logs in C# service for:
```
✅ Cached session for user collinsnesh04@gmail.com (ID: a1bb0e72-...) - Event: LOGIN, Expires in: 01:00:00
```

**3. Retrieve Session from Payments Service**
```http
GET http://localhost:5135/api/sessions/a1bb0e72-f683-4080-bb4a-ce3d5cb2133c
```

**Expected Response:**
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

### Step 3: Verify Service Bus Integration

#### Java Service Logs (Expected)
```
📤 Sent LOGIN event for user: collinsnesh04@gmail.com | MessageId: d978063f-6480-4223-849b-89410b9dbfea
📋 User Details: ID=a1bb0e72-f683-4080-bb4a-ce3d5cb2133c, Email=collinsnesh04@gmail.com
🔑 Token Details: AccessToken=Present, RefreshToken=Present, ExpiresIn=3600
📦 Complete Message Payload: {"eventType":"LOGIN","user":{...},"accessToken":"..."}
```

#### C# Service Logs (Expected)
```
info: MicrVoicePaymentsService.Services.Payments.Infrastructure.Messaging.UserSessionConsumer[0]
      ✅ Cached session for user collinsnesh04@gmail.com (ID: a1bb0e72-f683-4080-bb4a-ce3d5cb2133c) - Event: LOGIN, Expires in: 01:00:00
```

## 🧪 Test Scenarios

### Scenario 1: Successful Login Flow
1. ✅ Login via Auth Service
2. ✅ Message sent to Service Bus
3. ✅ C# service receives and caches session
4. ✅ Session retrieved via API

### Scenario 2: Session Expiry
1. Login with short TTL
2. Wait for expiry time
3. Request session → Should return 404

### Scenario 3: Invalid User ID
```http
GET http://localhost:5135/api/sessions/00000000-0000-0000-0000-000000000000
```

**Expected Response:**
```json
{
  "success": false,
  "message": "No active session found for user 00000000-0000-0000-0000-000000000000"
}
```

### Scenario 4: Health Check
```http
GET http://localhost:5135/api/health
```

**Expected Response:**
```json
{
  "status": "healthy",
  "service": "micr-voice-payments-service",
  "timestamp": "2025-10-06T20:00:00.000Z"
}
```

## 🔍 Debugging Tips

### No Session Found
1. Check if message was sent (Java logs)
2. Check if message was received (C# logs)
3. Verify queue name matches in both services
4. Check Service Bus connection string

### Deserialization Errors
1. Check C# logs for JSON parsing errors
2. Verify message format matches `AuthEvent` class
3. Ensure property names are case-sensitive matches

### Connection Issues
1. Verify Service Bus connection string
2. Check if queue `user-authenticated` exists
3. Ensure both services can access Service Bus
4. Check firewall/network settings

## 📊 Success Checklist

- [ ] Auth Service running on port 8088
- [ ] Payments Service running on port 5135
- [ ] Login request returns user ID and tokens
- [ ] Java service logs show message sent
- [ ] C# service logs show session cached
- [ ] GET /api/sessions/{userId} returns session data
- [ ] Session includes accessToken, refreshToken, expiresIn
- [ ] Health endpoint returns "healthy"

## 🎯 Expected Flow Diagram

```
User → Auth Service (Login)
         ↓
    Java publishes to Service Bus
         ↓
    Azure Service Bus Queue (user-authenticated)
         ↓
    C# Service consumes message
         ↓
    Session cached in InMemorySessionStore
         ↓
    User → Payments Service (GET /api/sessions/{userId})
         ↓
    Returns cached session with tokens
```

## 📝 Notes

- **Session TTL**: Defaults to `expiresIn` from auth response (usually 3600 seconds = 1 hour)
- **Concurrency**: Service Bus processor handles 4 concurrent messages
- **Auto-complete**: Disabled - messages manually completed after successful processing
- **Error handling**: Failed messages are abandoned and retried by Service Bus

