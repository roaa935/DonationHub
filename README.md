# DonationHub

A donation and fundraising platform built with **ASP.NET Core 10**, **Entity Framework Core**, and **SQL Server**. DonationHub provides a secure REST API for managing users, fundraising campaigns, donations, and categories.

## Table of Contents

- [Overview](#overview)
- [Technologies](#technologies)
- [Prerequisites](#prerequisites)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
- [Database Setup](#database-setup)
- [Configuration and Secrets](#configuration-and-secrets)
- [Running the Application](#running-the-application)
- [API Documentation and Testing](#api-documentation-and-testing)
- [Design Decisions](#design-decisions)
- [Sprint 1 Features](#sprint-1-features)
- [Sprint 2 Features](#sprint-2-features)
- [Trying the Sprint 2 Features](#trying-the-sprint-2-features)

## Overview

DonationHub is a RESTful API designed to support a fundraising platform where users can register, create fundraising campaigns (subject to authorization), and manage donations.

The application follows **Clean Architecture** principles to separate business logic, application workflows, infrastructure concerns, and API presentation.

## Technologies

- .NET 10 / ASP.NET Core Web API
- C# 
- Entity Framework Core
- SQL Server 2022
- ASP.NET Core Identity
- JWT Authentication
- Scalar / OpenAPI
- Docker & Docker Compose
- Generic Repository and Unit of Work patterns

## Prerequisites

Make sure you have the following installed:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (if using the provided SQL Server container)
- SQL Server 2022 (Docker or local installation)
- Visual Studio 2022 or Visual Studio Code
- Git

## Project Structure

The solution is organized into four main projects:

```text
DonationHub/
│
├── DonationHub.Api/
│   ├── Controllers/
│   ├── Extensions/
│   ├── Program.cs
│   └── appsettings.json
│
├── DonationHub.Application/
│   ├── Authentication/
│   ├── Features/
│   └── Persistence/
│
├── DonationHub.Domain/
│   ├── Common/
│   └── Entities/
│
├── DonationHub.Infrastructure/
│   ├── Persistence/
│   │   ├── Configurations/
│   │   ├── Repositories/
│   │   └── AppDbContext.cs
│   └── Services/
│
├── docker-compose.yml
├── README.md
└── DonationHub.slnx
```

### Layer Responsibilities

- **Domain:** Contains core business entities, value objects, and domain rules. It has no dependency on external infrastructure.
- **Application:** Contains CQRS commands and queries, MediatR handlers, validators, DTOs, application interfaces, and use-case workflows.
- **Infrastructure:** Implements persistence, Entity Framework Core configurations, repositories, and external service integrations.
- **API:** Exposes REST endpoints, handles HTTP requests, authorization, and dependency injection configuration.

## Getting Started

### 1. Clone the repository

```bash
git clone <repository-url>
cd DonationHub
```

### 2. Configure application secrets

Sensitive configuration values must not be committed to source control.

Initialize User Secrets for the API project:

```bash
dotnet user-secrets init --project DonationHub.Api
```

Configure the SQL Server connection string:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<YOUR_CONNECTION_STRING>" --project DonationHub.Api
```

Configure JWT settings:

```bash
dotnet user-secrets set "Jwt:SecretKey" "<YOUR_SECRET_KEY_AT_LEAST_32_BYTES>" --project DonationHub.Api

dotnet user-secrets set "Jwt:Issuer" "DonationHub" --project DonationHub.Api

dotnet user-secrets set "Jwt:Audience" "DonationHub.Client" --project DonationHub.Api

dotnet user-secrets set "Jwt:ExpiryMinutes" "15" --project DonationHub.Api

dotnet user-secrets set "Jwt:RefreshTokenExpiryDays" "7" --project DonationHub.Api
```

Configure the initial Admin account:

```bash
dotnet user-secrets set "SeedAdmin:Email" "<ADMIN_EMAIL>" --project DonationHub.Api

dotnet user-secrets set "SeedAdmin:Password" "<STRONG_ADMIN_PASSWORD>" --project DonationHub.Api

dotnet user-secrets set "SeedAdmin:FullName" "<ADMIN_FULL_NAME>" --project DonationHub.Api
```

Configure Donation settings:

```bash
dotnet user-secrets set "Donation:MinAmount" "1" --project DonationHub.Api

dotnet user-secrets set "Donation:MaxAmount" "10000" --project DonationHub.Api

dotnet user-secrets set "Donation:PendingTimeoutMinutes" "30" --project DonationHub.Api

dotnet user-secrets set "Donation:DefaultCurrency" "USD" --project DonationHub.Api
```

> The values above are development examples. Use the actual configuration keys and values defined in the project. Never commit real passwords, JWT signing keys, or connection strings.

## Database Setup

### 1. Start SQL Server

If using Docker Compose:

```bash
docker compose up -d
```

Make sure the SQL Server container is running before continuing.

### 2. Apply Entity Framework migrations

From the solution root:

```bash
dotnet ef database update --project DonationHub.Infrastructure --startup-project DonationHub.Api
```

To create a new migration after changing the database model:

```bash
dotnet ef migrations add <MigrationName> --project DonationHub.Infrastructure --startup-project DonationHub.Api
```

Apply the migration:

```bash
dotnet ef database update --project DonationHub.Infrastructure --startup-project DonationHub.Api
```

## Running the Application

Build the solution:

```bash
dotnet build
```

Run the API:

```bash
dotnet run --project DonationHub.Api
```

The local development API uses the launch settings configured in `DonationHub.Api/Properties/launchSettings.json`.

Current HTTP development address:

```text
http://localhost:5091
```

API base path:

```text
/api/v1
```

## API Documentation and Testing

DonationHub uses **OpenAPI and Scalar** to provide interactive API documentation.

When running in Development, open:

```text
http://localhost:5091/scalar
```

The OpenAPI document is available at:

```text
http://localhost:5091/openapi/v1.json
```

### Testing Protected Endpoints

Protected endpoints require a valid JWT Bearer access token.

1. Open Scalar.
2. Find `POST /api/v1/auth/login`.
3. Submit your registered user credentials.
4. Copy the returned `accessToken`.
5. Click the Authorize option in Scalar.
6. Enter your access token using the Bearer authentication scheme.
7. Execute protected requests.

Scalar will attach the token to requests requiring authentication.

### Authentication and Authorization

The API uses ASP.NET Core Identity and JWT authentication.

Available roles:

- **Admin:** Administrative operations, including staff and category management.
- **CampaignManager:** Campaign management operations.
- **Donor:** Donation-related operations.

Anonymous users can access public endpoints, while protected endpoints require the appropriate authenticated user and role.

## Design Decisions

### 1. Clean Architecture

**Decision:** Separate the application into Domain, Application, Infrastructure, and API projects.

**Reason:** This separation keeps business rules independent of frameworks and databases, improves maintainability, and makes individual components easier to test.

**Alternative:** A traditional layered architecture or a single-project application. These approaches can be simpler initially but may introduce tighter coupling as the application grows.

### 2. Generic Repository and Unit of Work

**Decision:** Use a Generic Repository together with the Unit of Work pattern for database write operations.

**Reason:** Repositories provide a consistent abstraction for adding, updating, and deleting entities. Unit of Work coordinates persistence through a single `SaveChangesAsync` operation, helping maintain consistency across changes.

**Alternative:** Injecting `DbContext` directly into application services. Although simpler, this couples application workflows to Entity Framework Core and makes persistence responsibilities less explicit.

### 3. Read Operations and DTO Projection

**Decision:** Use read-only queries with `AsNoTracking()` and DTO projection for read operations, following SRS §3.3 rule 5.

**Reason:** Read operations do not need change tracking. `AsNoTracking()` reduces EF Core tracking overhead, while DTO projection returns only the data required by the API and avoids exposing internal entity structures.

**Alternative:** Loading tracked entities and returning them directly. This can introduce unnecessary tracking, expose internal properties, and create serialization or over-fetching issues.

### 4. CQRS with MediatR

**Decision:** Separate write operations (commands) from read operations (queries), and dispatch use cases through MediatR.

**Reason:** Commands express state changes, while queries retrieve data. Keeping these paths separate makes each use case easier to understand, validate, test, and evolve. MediatR provides a consistent dispatch mechanism without making controllers responsible for application workflow details.

**Alternative:** Putting read and write logic together in controllers or application services. This can work for small APIs, but it tends to mix responsibilities as the number of use cases grows.

### 5. Read/Write Persistence Split

**Decision:** Use repository and Unit of Work abstractions for write operations. Use read-only EF Core queries with `AsNoTracking()` and DTO projection for query operations.

**Reason:** Write operations need controlled aggregate updates and a coordinated save operation. Read operations do not need change tracking, so direct read-side projection avoids unnecessary entity materialization and tracking overhead. This is an intentional CQRS read/write split; it does not mean that the application layer owns or exposes the `DbContext` for writes.

**Alternative:** Using repositories for every read as well as every write. That can add abstraction without much benefit for straightforward projections.

### 6. Entity Framework Core Fluent Configuration

**Decision:** Configure entity relationships, constraints, indexes, and property requirements using Fluent API.

**Reason:** Keeping persistence configuration separate from domain entities preserves the independence of the Domain layer and centralizes database-specific rules.

**Alternative:** Using data annotations directly on entities. This is convenient for simple models but can mix persistence concerns with domain code.

### 7. ASP.NET Core Identity and JWT

**Decision:** Use ASP.NET Core Identity for user management and JWT Bearer authentication for securing API endpoints.

**Reason:** Identity provides established user and role management capabilities, while JWT allows stateless authentication for REST API requests.

**Alternative:** Implementing custom authentication and password management. This would require maintaining security-sensitive functionality that is already provided by a mature framework.

### 8. Category Deletion Restriction

**Decision:** Prevent deleting categories that are referenced by existing campaigns.

**Reason:** This protects referential integrity and preserves the relationship between campaigns and their categories. The rule is enforced in the application workflow and supported by the database relationship using `DeleteBehavior.Restrict`.

**Alternative:** Cascade deletion, which could unintentionally delete campaigns when their category is removed.

### 9. Configuration and Secret Management

**Decision:** Use strongly typed Options classes, validation, and User Secrets for development configuration.

**Reason:** This keeps configuration structured and validated at application startup while preventing sensitive values from being committed to source control.

**Alternative:** Hardcoding configuration values in application code or storing secrets in committed configuration files, which creates security and maintenance risks.

### 10. Scalar and OpenAPI

**Decision:** Use Scalar as the interactive API documentation interface with OpenAPI and Bearer authentication support.

**Reason:** Scalar provides a convenient interface for exploring endpoints and testing authenticated requests without requiring a separate API client.

**Alternative:** Swagger UI through Swashbuckle. It is another established solution, but Scalar is the selected documentation interface for this .NET 10 project.

## Sprint 1 Features

Sprint 1 establishes the core foundation of DonationHub.

### Authentication and Identity

- User registration and login.
- JWT access tokens.
- Refresh token management.
- User logout.
- User profile retrieval.
- Role-based authorization.
- Admin staff creation.
- Initial Admin and role seeding.

### Categories Module

- Public category listing.
- Public category retrieval by ID.
- Admin-only category creation.
- Admin-only category updates.
- Admin-only category deletion.
- Bilingual Arabic and English category names.
- Unique category names per language.
- Protection against deleting categories with existing campaigns.

### Infrastructure and Configuration

- Clean Architecture solution structure.
- SQL Server integration.
- Entity Framework Core migrations.
- Generic Repository and Unit of Work.
- Strongly typed Options and startup validation.
- Docker Compose development database.
- OpenAPI documentation with Scalar.
- JWT Bearer security support.

## Sprint 2 Features

Sprint 2 extends the foundation from Sprint 1 with a CQRS-based application workflow, consistent API error handling, and the complete Campaigns module.

### Application Architecture and Use Cases

- Refactored use cases to CQRS using **MediatR 12.5.0**.
- Added an automatic MediatR validation pipeline using `ValidationBehavior` and **FluentValidation**.
- Implemented the Result pattern for expected application outcomes; business use cases do not throw exceptions to represent normal failures.
- Forwarded `CancellationToken` through asynchronous application, persistence, and service boundaries.
- Injected `TimeProvider` and used it for date/time calculations instead of relying directly on system time.

### API Error Handling

- Added centralized exception handling through ASP.NET Core `IExceptionHandler`.
- Standardized error responses as RFC 9457 `ProblemDetails`.
- Added the full 20-code error catalogue.
- Implemented the `ErrorType` to HTTP status-code mapping so application errors are translated consistently at the API boundary.

### Campaigns Module

- Implemented the Campaigns module according to the project SRS.
- Added optimistic concurrency handling for Campaign updates using SQL Server `RowVersion`.
- Localized public campaign responses using the request's `Accept-Language` header (`en` or `ar`), with English (`en`) as the fallback.
- Kept administrative campaign responses bilingual.

### Automated Tests

- Added unit tests covering domain rules, validators, and MediatR handlers.
- Sprint 2 delivery target: at least **15 passing unit tests**.

## Trying the Sprint 2 Features

1. Follow the existing [Getting Started](#getting-started), [Database Setup](#database-setup), and [Running the Application](#running-the-application) instructions.
2. Apply the latest EF Core migrations before testing the updated Campaigns module:

   ```bash
   dotnet ef database update --project DonationHub.Infrastructure --startup-project DonationHub.Api
   ```

3. Open Scalar at `http://localhost:5091/scalar` and inspect the available Campaigns endpoints. Use the documented authorization requirements for protected operations.
4. For public campaign requests, send an `Accept-Language` header with `en` or `ar` to choose the response language. If the header is missing or unsupported, the response falls back to English.
5. Run the solution's unit tests from the repository root:

   ```bash
   dotnet test
   ```

## Sprint 2 Design Decisions

### CQRS and MediatR

**Decision:** Model each use case as a command or query and dispatch it through MediatR.

**Reason:** This separates state-changing workflows from read-only operations and keeps controllers thin. Cross-cutting validation is handled once through the MediatR pipeline rather than repeated in individual handlers.

### Result Pattern and Centralized Exception Handling

**Decision:** Represent expected business failures with the Result pattern, and use `IExceptionHandler` for unexpected exceptions.

**Reason:** A business rule failure is an expected outcome, not an exceptional runtime event. Returning a Result makes that outcome explicit; centralized exception handling keeps unexpected failures and their RFC 9457 response format consistent.

### Read/Write Split

**Decision:** Use repositories and Unit of Work for writes, while read handlers use read-only, no-tracking queries projected directly to response DTOs.

**Reason:** Write workflows need controlled updates and a single persistence boundary. Read workflows need data shaped for the response, not tracked domain entities. This keeps the write side aligned with the repository/Unit of Work abstraction while allowing efficient query projections.

### TimeProvider and Optimistic Concurrency

**Decision:** Inject `TimeProvider` wherever application logic needs the current time, and use Campaign `RowVersion` for optimistic concurrency.

**Reason:** An injectable clock makes time-dependent behavior deterministic in tests. A row version allows the application to detect when a Campaign has changed since it was read, preventing silent overwrites from concurrent updates.

### Response Localization

**Decision:** Localize public Campaign responses from `Accept-Language`, supporting English and Arabic with English as the fallback; administrative responses include both languages.

**Reason:** Public clients can receive content in their requested language without changing the underlying Campaign data, while administrative users can review both language values together.

---

**Project:** DonationHub  
**Framework:** ASP.NET Core 10  
**Database:** SQL Server 2022  
**Documentation:** Scalar / OpenAPI
