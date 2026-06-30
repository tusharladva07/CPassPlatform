# CPaaS – Multi-Tenant Communication Platform

A scalable Communication Platform as a Service (CPaaS) built using ASP.NET Core 8 and Angular 16 that enables tenants to send Email and SMS notifications through configurable providers.

---

# Technology Stack

## Backend
- ASP.NET Core 8
- Entity Framework Core 8
- SQL Server
- JWT Authentication
- Refresh Token Rotation
- Background Services (Hosted Services)
- MailKit (SMTP)
- Twilio SDK
- CsvHelper
- BCrypt Password Hashing

## Frontend
- Angular 16
- Bootstrap 5
- RxJS
- ngx-toastr

---

# Features Implemented

## Authentication & Authorization
- JWT Authentication
- Refresh Token Rotation
- Logout & Token Revocation
- Role-Based Access Control (RBAC)
- API Key Authentication
- Account Lockout after multiple failed attempts

---

## Multi-Tenant Architecture
- Tenant Isolation
- Global Query Filters
- Tenant Context Resolution
- Tenant-Aware Data Access
- Tenant-Specific Applications and Providers

---

## User Management
- Platform Admin
- Tenant Admin
- Developer / API Consumer
- User CRUD Operations
- Role Management

---

## Application Management
- Application CRUD
- API Key Generation
- API Key Revocation
- Scope Management
- Application-Provider Mapping

---

## Provider Management
### Email
- SMTP Integration
- Gmail App Password Support
- Provider Connectivity Testing

### SMS
- Twilio Integration Structure
- Provider Configuration Management

### Security
- Encrypted Provider Secrets
- Secret Masking in API Responses

---

## Messaging
- Send Email API
- Send SMS API
- Message Status Tracking
- Message History
- Message Logs
- Background Message Processing

---

## Dashboard
- Message Statistics
- Channel Breakdown
- Daily Message Trends
- Success and Failure Analytics

---

## Contacts
- Contact CRUD
- Contact Lists
- CSV Import
- Tag Support

---

## Templates
- Email Templates
- SMS Templates
- Template Preview
- Variable Replacement Support

Example Variables:

```text
{{name}}
{{email}}
{{phone}}
```

---

## Campaigns
- Campaign Creation
- Campaign Launch
- Contact Selection
- Template Selection
- Campaign Tracking

---

# System Roles

| Role | Description |
|-------|-------------|
| Platform Admin | Manages tenants, global configuration, and system health |
| Tenant Admin | Manages applications, providers, users, and campaigns |
| Developer | Integrates with APIs using API Keys |
| End User | Recipients of Email and SMS notifications |

Note: End Users are stored as Contacts and do not log into the platform.

---

# Project Structure

```text
CPaaS
│
├── Backend
│   ├── API
│   ├── Application
│   ├── Domain
│   ├── Infrastructure
│   └── Migrations
│
├── Frontend
│   ├── Angular 16
│   └── Bootstrap UI
│
├── README.md
├── appsettings.example.json
└── CPaaS.postman_collection.json
```

---

# Database Migration

Apply migrations:

```bash
dotnet ef database update
```

Generate new migration:

```bash
dotnet ef migrations add MigrationName
```

---

# Backend Setup

## Requirements
- .NET 8 SDK
- SQL Server
- Visual Studio 2022

Run:

```bash
cd Backend

dotnet restore

dotnet ef database update

dotnet run
```

Swagger:

```text
https://localhost:5001/swagger
```

---

# Frontend Setup

## Requirements
- Node.js 20+
- Angular CLI 16

Install dependencies:

```bash
cd Frontend

npm install
```

Run application:

```bash
ng serve
```

Application URL:

```text
http://localhost:4200
```

---

# Sample Configuration

Create:

```text
appsettings.Development.json
```

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=CPaaSDB;Trusted_Connection=True;TrustServerCertificate=True"
  },

  "Jwt": {
    "SecretKey": "YOUR_SECRET_KEY",
    "Issuer": "CPaaS",
    "Audience": "CPaaSUsers",
    "ExpiryMinutes": 15,
    "RefreshTokenDays": 7
  },

  "Encryption": {
    "Key": "12345678901234567890123456789012"
  },

  "Twilio": {
    "AccountSid": "",
    "AuthToken": "",
    "FromNumber": ""
  }
}
```

---

# Test Users

| Role | Email | Password |
|--------|---------------------------|-------------|
| Platform Admin | platform.admin@cpaas.com | Admin@123 |
| Tenant Admin | tenant.admin@demo.com | Admin@123 |
| Developer | developer@demo.com | Admin@123 |

---

# API Documentation

API documentation is available through:

```text
/swagger
```

A Postman collection is included:

```text
CPaaS.postman_collection.json
```

Covered APIs:

- Authentication
- Users
- Tenants
- Applications
- API Keys
- Providers
- Messages
- Dashboard
- Contacts
- Contact Lists
- Templates
- Campaigns

---

# Security Implementation

Implemented:

- JWT Authentication
- Refresh Token Rotation
- Password Hashing using BCrypt
- API Key Hashing
- Provider Secret Encryption
- Tenant Isolation
- Role-Based Access Control
- Input Validation

---

# Background Processing

Implemented using:

```text
Hosted Background Services
```

Responsibilities:

- Email Processing
- SMS Processing
- Campaign Execution
- Message Status Updates

---

# Scalability Considerations

The system was designed with scalability in mind:

- Multi-tenant architecture
- Provider abstraction layer
- Background processing
- Repository pattern
- Dependency Injection
- Configurable communication providers
- Stateless APIs
- API Key authentication

---

# Performance Considerations

Implemented:

- Database indexing
- Asynchronous programming
- Global query filters
- Efficient message processing
- API key hashing
- Refresh token rotation

---

# Reliability

Implemented:

- Exception handling
- Audit logging
- Message tracking
- Retry-ready architecture
- Provider connection testing
- Refresh token revocation

---

# Important Assumptions

The following assumptions were made during implementation:

1. Gmail SMTP with App Passwords is used for Email testing.
2. Twilio implementation exists but requires real credentials for end-to-end testing.
3. End Users are Contacts rather than authenticated platform users.
4. Background processing uses Hosted Services instead of external queue systems.
5. SQL Server is the primary supported database.
6. Push Notifications are reserved for future extensibility.

---

# Important Design Decisions

## Multi-Tenant Isolation
Global query filters and tenant context resolution are used to ensure data isolation.

## Authentication
JWT Access Tokens with Refresh Token Rotation were implemented to improve security.

## Extensibility
Provider abstraction enables future integrations such as:

- SendGrid
- AWS SES
- Firebase Push Notifications
- WhatsApp APIs

## Background Processing
Hosted services were chosen to keep deployment simple while maintaining asynchronous processing capabilities.

---

# Evaluation Criteria Alignment

| Criteria | Implementation |
|-----------|----------------|
| Architecture | Clean Architecture with Domain, Application, Infrastructure, API layers |
| Scalability | Multi-tenant design and provider abstraction |
| Security | JWT, RBAC, Encryption, API Keys |
| Code Quality | SOLID principles and Dependency Injection |
| API Design | RESTful APIs with Swagger |
| Background Processing | Hosted Services |
| Multi-Tenant Isolation | Tenant Context and Query Filters |
| Extensibility | Provider Pattern |
| Performance | Async APIs and optimized queries |
| Reliability | Logging and status tracking |

---

# Optional Enhancements (Future Work)

- Docker Compose Setup
- Kubernetes Deployment
- Push Notification Providers
- Webhook Signature Validation
- Advanced Retry Policies
- SignalR Real-Time Updates
- Campaign Scheduling
- Redis Distributed Cache

---

# Author

Tushar Ladva

Full Stack .NET Developer

Technologies:
ASP.NET Core | Angular | SQL Server | PostgreSQL | Azure | REST APIs
