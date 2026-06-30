# CPaaS - Multi-Channel Communication Platform

## Technology Stack

### Backend
- ASP.NET Core 8
- Entity Framework Core 8
- SQL Server
- JWT Authentication
- Refresh Tokens
- Background Processing

### Frontend
- Angular 16
- Bootstrap 5
- RxJS
- ngx-toastr

---

## Features Implemented

### Authentication
- JWT Login
- Refresh Token Rotation
- Logout
- Role-Based Access Control
- API Key Authentication

### Multi-Tenant
- Tenant Isolation
- Global Query Filters
- Tenant Context Resolution

### Applications
- Application CRUD
- API Key Management

### Providers
- SMTP Provider
- Twilio Provider Structure
- Provider Testing
- Encrypted Provider Settings

### Messages
- Send Email
- Send SMS
- Message History
- Message Logs
- Dashboard Analytics

### Contacts & Campaigns
- Contact Management
- Contact Lists
- CSV Import
- Template Management
- Template Preview
- Campaign Management

---

## Database Setup

```bash
dotnet ef database update
```

---

## Backend Run

```bash
cd Backend
dotnet run
```

Swagger:

```text
https://localhost:5001/swagger
```

---

## Frontend Run

```bash
cd Frontend
npm install
ng serve
```

Application:

```text
http://localhost:4200
```

---

## Test Users

### SuperAdmin

```text
Email: superadmin@cpaas.com
Password: Admin@123
```

### TenantAdmin

```text
Email: admin@tenant1.com
Password: Admin@123
```

### Developer

```text
Email: developer@tenant1.com
Password: Admin@123
```

---

## Assumptions

- SMTP tested using Gmail App Password.
- Twilio implementation exists but requires real credentials.
- Push notifications reserved for future enhancement.

---

## Architecture

```text
Angular UI
     ↓
ASP.NET Core API
     ↓
JWT + Tenant Context
     ↓
Application Services
     ↓
EF Core
     ↓
SQL Server
     ↓
SMTP / Twilio Providers
```