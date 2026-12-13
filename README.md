# DonationHub

A donation and fundraising platform built with **ASP.NET Core 10**, **Entity Framework Core**, and **SQL Server**. DonationHub provides a secure, versioned REST API for managing users, fundraising campaigns, donations, and categories.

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
- [Sprint 3 Features](#sprint-3-features)
- [Trying the Sprint 3 Features](#trying-the-sprint-3-features)
- [Sprint 3 Design Decisions](#sprint-3-design-decisions)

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
- Redis (distributed caching)
- ASP.NET Core API Versioning
- ASP.NET Core Rate Limiting and CORS
- xUnit, Moq, and FluentAssertions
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


## Sprint 3 Features

Sprint 3 extends DonationHub with campaign ownership rules, donation workflows, richer campaign discovery, caching, localization, and API-level operational protections.

### Campaign Ownership and Authorization

- Added campaign ownership authorization so a Campaign Manager can manage only campaigns they own.
- Ownership is checked using the authenticated user's identifier and the campaign's `CreatedByUserId`.
- Requests from another Campaign Manager to access or modify a campaign they do not own are treated as not found, avoiding disclosure of another manager's campaign.
- Added a `GET /api/v1/campaigns/mine` endpoint for the authenticated manager's campaigns.
- The personal campaigns endpoint supports pagination and includes campaigns across their statuses; it is not restricted to active campaigns.

### Donations

- Added the donation application workflow and donation-related API operations.
- Donation creation is associated with a campaign and the authenticated donor.
- Added donor-specific donation retrieval and administrative donation operations.
- Added donation receipt sequencing, with the database migration named `AddDonationReceiptSequence`.
- Donation-related state changes are handled through application commands and persistence workflows rather than controller-level business logic.

The donation API routes discussed for this workflow are:

- `POST /api/v1/campaigns/{campaignId}/donations`
- `GET /api/v1/donations/mine`
- `GET /api/v1/donations/{id}`
- `GET /api/v1/admin/donations`
- `POST /api/v1/admin/donations/{id}/mark-succeeded`

Check the route attributes in the controllers if your implementation uses a different HTTP verb or route template.

### Pagination, Filtering, and Sorting

- Added a reusable paged response containing `Items`, `Page`, `PageSize`, `TotalCount`, and `TotalPages`.
- Pagination defaults to 20 items per page and limits page size to 50.
- Campaign listing supports filtering and sorting, including category, status, search, sort field, and sort direction.
- Public campaign listing returns active campaigns.
- Added a success-stories listing for completed campaigns.
- Added the authenticated manager's own-campaign listing, which can include campaigns in all statuses.

### Caching and Redis

- Introduced an application-level `ICacheService` abstraction so application features do not depend directly on a particular cache provider.
- Added an in-memory cache implementation and Redis support for distributed caching.
- Cache entries use language-aware and filter-aware keys so different pages, filters, and response languages do not share incorrect results.
- Campaign list, campaign details, success stories, and category list responses are the public/read-side data targeted for caching.
- User-specific responses, including `/campaigns/mine` and `/donations/mine`, must not be cached as shared entries.

#### Cache invalidation strategy

DonationHub uses versioned cache tags rather than trying to find and delete every key matching a wildcard.

1. Each cached entry is associated with one or more logical tags, such as `campaigns`, `campaign:{id}`, or `categories`.
2. The cache service records a version for each tag and includes the current tag version in the effective cache key.
3. When data changes, the application increments the relevant tag version. Older entries may remain in the underlying cache until expiration, but new requests generate a different effective key and therefore cannot read stale entries.
4. Campaign create/update/delete operations invalidate the campaign list and affected campaign detail/story data.
5. Category changes invalidate category lists and campaign-list data whose results depend on categories.
6. Donation operations that affect campaign totals or campaign state invalidate the affected campaign's cached representations and relevant campaign lists.
7. Cache keys include the response language and applicable query parameters, such as page, page size, category, status, search, sort field, and sort direction.

Representative logical cache keys include:

```text
categories:list:{lang}
campaigns:list:{lang}:page={page}:size={pageSize}:cat={categoryId}:status={status}:search={search}:sort={sortBy}
campaigns:details:{id}:{lang}
campaigns:stories:{id}:{lang}
```

The `ICacheService` abstraction keeps the invalidation policy independent of whether the configured provider is in-memory or Redis.

### Localization

- Added Arabic (`ar`) and English (`en`) localization support.
- English is the default culture and fallback when the request does not specify a supported language.
- Request localization is applied early in the API pipeline.
- Public campaign responses use the requested language; administrative responses can retain both language values where required.
- Localized application errors are resolved through shared resource files (`SharedResource.en.resx` and `SharedResource.ar.resx`) where configured.

### API Versioning

- Added API versioning using the `/api/v1` route convention.
- Versioned routes make the API contract explicit and provide a path for introducing future versions without silently changing existing clients.
- Scalar/OpenAPI exposes the versioned API documentation.

### Rate Limiting

- Added rate limiting policies to protect the API from excessive request traffic.
- Configured policy targets include:
  - Global requests: 100 requests per minute per IP.
  - Authentication requests: 10 requests per minute per IP.
  - Donation requests: 20 requests per minute per authenticated user.
- Rate-limit responses are handled at the API boundary; clients should avoid assuming that every request will be accepted when a policy limit has been reached.

### CORS

- Added Cross-Origin Resource Sharing (CORS) configuration for browser-based clients.
- Allowed origins should be configured for the actual frontend environments rather than using an unrestricted wildcard in production.
- CORS is configured in the API pipeline so browser access is controlled centrally.

### Tests

- The solution includes automated tests for application/domain behavior and validation.
- Test dependencies used by the project include xUnit `2.9.3`, Moq `4.18.4`, and FluentAssertions `7.0.0`.

## Trying the Sprint 3 Features

1. Follow the existing [Getting Started](#getting-started), [Database Setup](#database-setup), and [Running the Application](#running-the-application) instructions.
2. Start the configured infrastructure services. If Redis is enabled in your local configuration, start its container as well as SQL Server:

   ```bash
   docker compose up -d
   ```

3. Apply the latest EF Core migrations from the solution root:

   ```bash
   dotnet ef database update --project DonationHub.Infrastructure --startup-project DonationHub.Api
   ```

4. Build and run the API:

   ```bash
   dotnet build
   dotnet run --project DonationHub.Api
   ```

5. Open Scalar at `http://localhost:5091/scalar`. Use `POST /api/v1/auth/login` to obtain an access token, then authorize requests using the Bearer token.
6. Test campaign ownership with two different Campaign Manager accounts. A manager should be able to manage their own campaigns, while another manager should not be able to retrieve or modify those campaigns.
7. Test campaign listing with different page numbers, page sizes, filters, sort fields, and sort directions. Confirm that public listing and success-story listing apply their respective campaign-status rules.
8. Test localization by sending `Accept-Language: en` and `Accept-Language: ar`. Requests without a supported language should use English.
9. Exercise the donation endpoints with an authenticated donor and verify that donor-specific responses are scoped to that donor.
10. Verify caching by requesting the same public data more than once, then performing a relevant write and confirming that subsequent reads reflect the updated data. Also verify that user-specific endpoints are not served from shared cache entries.
11. Run the automated tests:

   ```bash
   dotnet test
   ```

### Useful database migration commands

Create the donation receipt sequence migration:

```bash
dotnet ef migrations add AddDonationReceiptSequence --project DonationHub.Infrastructure --startup-project DonationHub.Api
```

Apply migrations:

```bash
dotnet ef database update --project DonationHub.Infrastructure --startup-project DonationHub.Api
```

## Sprint 3 Design Decisions

### Campaign Ownership at the Authorization Boundary

**Decision:** Enforce campaign ownership through a dedicated authorization requirement and handler.

**Reason:** Ownership is an authorization rule, not merely a UI restriction. Centralizing the rule prevents individual handlers or controllers from implementing inconsistent checks. Returning not found for another manager's campaign also avoids revealing whether a resource exists but belongs to someone else.

**Alternative:** Repeating `CreatedByUserId` checks in every command/query handler. This duplicates policy logic and makes future changes harder to apply consistently.

### Pagination as a Shared Application Contract

**Decision:** Use a reusable paged result with page metadata and a bounded page size.

**Reason:** Campaign listing endpoints share the same pagination contract. A maximum page size protects the API and database from unbounded result requests.

**Alternative:** Returning all matching records or implementing a different pagination response for every endpoint. Both make performance and client integration less predictable.

### Cache Abstraction and Versioned-Tag Invalidation

**Decision:** Depend on `ICacheService`, keep provider implementations in Infrastructure, and invalidate cached data by advancing logical tag versions.

**Reason:** Application use cases remain independent of the cache provider. Versioned tags avoid scanning a cache for wildcard key matches: after a tag version changes, requests generate new keys and cannot retrieve entries written under the old version. Language and query parameters are part of cache identity to prevent one representation from being returned for another.

**Alternative:** Injecting `IMemoryCache` or a Redis client directly into handlers, or trying to delete every matching key. Direct provider dependencies reduce portability; wildcard deletion is not consistently supported and can be expensive.

### Do Not Cache User-Specific Responses

**Decision:** Exclude user-specific endpoints such as `/campaigns/mine` and `/donations/mine` from shared caching.

**Reason:** Their results depend on the authenticated user. Sharing a cache entry across users could expose one user's data to another.

**Alternative:** Caching those responses under a shared endpoint key. This is unsafe. A per-user cache key would require additional identity-aware invalidation and is unnecessary for these endpoints.

### Localization as Part of Cache Identity

**Decision:** Include the selected language in localized cache keys and use English as the default/fallback culture.

**Reason:** Arabic and English representations are different response data. Including language in the key prevents a response generated for one culture from being returned to a request using another culture.

**Alternative:** Using one cache key for every language, which risks returning content in the wrong language.

### API Versioning, Rate Limiting, and CORS at the API Layer

**Decision:** Configure API versioning, rate-limiting policies, and CORS centrally in the API project.

**Reason:** These are HTTP boundary concerns. Keeping them in the API layer avoids coupling business logic to transport-specific behavior and ensures consistent application across endpoints.

**Alternative:** Implementing these concerns inside individual handlers or controllers. That duplicates infrastructure policy and makes enforcement inconsistent.


---

**Project:** DonationHub  
**Framework:** ASP.NET Core 10  
**Database:** SQL Server 2022  
**Documentation:** Scalar / OpenAPI
