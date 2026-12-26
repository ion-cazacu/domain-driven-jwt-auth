# Domain-Driven JWT Auth (.NET 10)

A clean, security-hardened reference implementation of **JWT authentication**, **refresh token rotation with family reuse detection**, and **permission + resource-scoped authorization** over an **Employee** aggregate using **Domain-Driven Design (DDD)** on **.NET 10 LTS** and **PostgreSQL**.

## Architecture

Strict unidirectional dependency flow enforced by project references and automated NetArchTest rules:

```text
Web.Api  -->  Web.Api.Infrastructure  -->  Web.Api.Core
```

- **`Web.Api.Core`** — Zero persistence/framework dependencies. Contains the `Employee` aggregate root, `EmployeeId` (`Guid.CreateVersion7()`), `PersonName` value object, `EmployeeCreatedDomainEvent`, canonical permission/claim constants, `Result<T>` / `Error` (`ErrorType`), repository/unit-of-work ports, and application use cases.
- **`Web.Api.Infrastructure`** — Implements EF Core (`AppDbContext` decoupled from `AppIdentityDbContext`), ASP.NET Core Identity (`AddIdentityCore`), HS256 JWT issuance/validation, SHA-256 hashed refresh tokens with family reuse detection, dynamic permission policy provider, resource-based employee access handler, and idempotent seeding.
- **`Web.Api`** — .NET 10 minimal hosting, RESTful controllers, RFC 9457 `ProblemDetails`, rate limiting on auth endpoints, configuration-driven CORS, and OpenAPI/Swagger with JWT Bearer auth.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker](https://www.docker.com/) (for local PostgreSQL and integration tests)
- EF Core CLI tool:
  ```bash
  dotnet tool install --global dotnet-ef
  ```

## Quickstart

### 1. Start PostgreSQL

```bash
docker compose up -d
```

### 2. Configure Secrets (`dotnet user-secrets`)

No signing keys or default admin passwords are committed to the repository. Initialize secrets in `Web.Api`:

```bash
cd Web.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=domain_driven_jwt_auth;Username=postgres;Password=postgres_dev_only_change_me"
dotnet user-secrets set "AuthOptions:SecretKey" "REPLACE_WITH_AT_LEAST_32_RANDOM_UTF8_BYTES"
dotnet user-secrets set "JwtIssuerOptions:Issuer" "https://localhost:7230"
dotnet user-secrets set "JwtIssuerOptions:Audience" "https://localhost:5173"
```

See [`Web.Api/appsettings.Example.json`](Web.Api/appsettings.Example.json) for all supported configuration keys.

#### Optional: Bootstrap Initial Admin Account (Disabled by Default)

To evaluate `POST /api/employees` on a fresh database, opt in via user secrets or environment variables (no default password exists):

```bash
dotnet user-secrets set "IdentitySeed:BootstrapAdmin:Enabled" "true"
dotnet user-secrets set "IdentitySeed:BootstrapAdmin:Email" "admin@example.com"
dotnet user-secrets set "IdentitySeed:BootstrapAdmin:Password" "YourStrong!AdminPassword123"
```

### 3. Apply Database Migrations

> **Important:** The initial migrations target a **fresh database** with clean separation (`AppIdentityDbContext` owns Identity tables + `RefreshTokens`; `AppDbContext` owns `Employees`). If you have a pre-release local database from an earlier commit, drop and recreate it before updating.

From the repository root:

```bash
dotnet ef database update --context AppIdentityDbContext --project Web.Api.Infrastructure --startup-project Web.Api
dotnet ef database update --context AppDbContext --project Web.Api.Infrastructure --startup-project Web.Api
```

### 4. Run the API

```bash
dotnet run --project Web.Api
```

In Development, Swagger UI is available at `https://localhost:7230/swagger`. Click **Authorize** and paste the raw JWT (Swagger prepends `Bearer ` automatically). You can also run requests directly from [`Web.Api/Web.Api.http`](Web.Api/Web.Api.http).

## API Endpoints & Authorization Matrix

| Method | Route | Auth / Policy | Description |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/sign-in` | Anonymous (rate-limited) | Authenticates email/password, returns JWT access token, sets `HttpOnly` refresh cookie (body token included only if `EnableRefreshTokenInBody` is `true`). |
| `POST` | `/api/auth/refresh-token` | Anonymous (rate-limited) | Looks up hashed refresh token (cookie, or body if enabled), rotates it, and revokes the entire token family on reuse. **No expired access token required.** |
| `POST` | `/api/auth/revoke` | Anonymous (rate-limited) | Revokes the presented refresh token family and clears the cookie (`204 No Content`). |
| `POST` | `/api/employees` | `Permissions.Employees.Create` | Validates invariants & roles, creates user + `Employee` aggregate + claims with compensating rollback on failure (`201 Created`). |
| `GET` | `/api/employees/self` | Authenticated | Returns the caller's own employee profile (`200 OK` / `404 Not Found`). |
| `GET` | `/api/employees/{id:guid}` | Authenticated (self or `Permissions.Employees.View`) | Resource-scoped access check returning `200 OK`, `403 Forbidden`, or `404 Not Found`. |
| `GET` | `/api/protected` | `Permissions.Employees.View` | Sample permission-protected endpoint. |

## Security Highlights

- **Fail-fast config validation:** `AuthOptions:SecretKey` must be at least 32 UTF-8 bytes (256 bits) for HS256; startup fails immediately if missing or weak.
- **Strict JWT validation:** Enforces issuer, audience, signing key, `exp` required, `HS256` algorithm (`Ordinal`), `MapInboundClaims = false`, `ClockSkewSeconds = 0`, `SaveToken = false`, and `RequireHttpsMetadata = true` outside Development.
- **Multi-role & deduplicated claims:** Issued JWTs include `sub`, `email`, `jti`, `iat`, `user_id`, `employee_id`, all `role` claims, and deduplicated `permission` claims.
- **Hashed refresh tokens & reuse detection:** Raw Base64Url tokens are never persisted; PostgreSQL stores SHA-256 hashes indexed uniquely alongside `FamilyId`. Replaying a revoked token revokes the entire family.
- **Configurable dual-mode transport:** Defaults to `HttpOnly`, `Secure`, `SameSite=Strict` cookies scoped to `/api/auth`. Integrators needing non-browser CLI/mobile support can set `AuthOptions:EnableRefreshTokenInBody=true`.
- **Strong Identity & HTTP defaults:** `AddIdentityCore` (no stray cookie auth scheme), 12-char complex passwords, account lockout (5 attempts / 15 min), rate limiting on `/api/auth/*`, config-driven CORS, and RFC 9457 `ProblemDetails` with zero leaked exception details.

## Configuration Reference

| Key | Default | Notes |
| :--- | :--- | :--- |
| `ConnectionStrings:DefaultConnection` | *(required)* | PostgreSQL connection string. |
| `AuthOptions:SecretKey` | *(required)* | HS256 signing key (≥ 32 UTF-8 bytes). Set via secrets/env. |
| `AuthOptions:RefreshTokenDays` | `7` | Refresh token lifetime in days (`1..90`). |
| `AuthOptions:ClockSkewSeconds` | `0` | JWT expiration clock skew (`0..60`). |
| `AuthOptions:RequireHttpsMetadata` | `true` | Overridden to `false` only in `Development`. |
| `AuthOptions:CookieSameSite` | `Strict` | Refresh cookie `SameSite` mode. |
| `AuthOptions:EnableRefreshTokenInBody` | `false` | Enables JSON body refresh token transport for non-browser clients. |
| `JwtIssuerOptions:Issuer` | *(required)* | JWT `iss` claim. |
| `JwtIssuerOptions:Audience` | *(required)* | JWT `aud` claim. |
| `JwtIssuerOptions:ValidForMinutes` | `15` | Access token lifetime (`1..1440`). |
| `Cors:AllowedOrigins` | `[]` | Allowed browser origins with credentials. |
| `IdentitySeed:BootstrapAdmin:Enabled` | `false` | Opt-in initial Admin creation (requires `Email` & `Password` via secrets/env). |

## Testing

```bash
dotnet restore DomainDrivenJwtAuth.slnx
dotnet build DomainDrivenJwtAuth.slnx --no-restore -c Release
dotnet test DomainDrivenJwtAuth.slnx --no-build -c Release
```

- **`tests/Web.Api.Core.Tests`** — Domain invariants (`Employee`, `EmployeeId`, `PersonName`), `Result<T>`, and use-case unit tests including compensating rollback.
- **`tests/Web.Api.Architecture.Tests`** — Enforces `Web.Api -> Web.Api.Infrastructure -> Web.Api.Core`, zero framework leakage into Core, and encapsulated aggregates.
- **`tests/Web.Api.Integration.Tests`** — Full PostgreSQL Testcontainers + `WebApplicationFactory` suite covering JWT claims, cookie & body refresh rotation, reuse detection, revocation, and employee-scoped authorization.
