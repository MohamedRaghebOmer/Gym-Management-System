# GYM Management System

## Build and run

### Backend

Run commands from `backend/`.

- Restore: `dotnet restore GYM.slnx`
- Build: `dotnet build GYM.slnx --configuration Release --no-restore`
- Run API: `dotnet run --project GYM.API/GYM.API.csproj`
- Run all tests: `dotnet test GYM.slnx --configuration Release --no-restore`
- Run one test project: `dotnet test GYM.UnitTests/GYM.UnitTests.csproj`
- Run one test class: `dotnet test GYM.UnitTests/GYM.UnitTests.csproj --filter "FullyQualifiedName~GYM.UnitTests.DomainTests.EntitiesTests.PersonTests"`
- Run one test method: `dotnet test GYM.UnitTests/GYM.UnitTests.csproj --filter "FullyQualifiedName~AuthServiceTests.RegisterAsync_StoresTemporaryRegistrationWithoutCreatingDatabaseRecords"`

The solution projects currently target `net11.0`. The GitHub Actions workflow in `backend/.github/workflows/ci-cd.yml` still installs `8.0.x`; verify SDK alignment before relying on or changing CI.

The API applies EF Core migrations at startup and exposes health checks at `/health`. The base route is `/api/v{major}/`; for example, authentication routes are under `/api/v1/auth`.

### Frontend

Run commands from `frontend/`.

- Install: `npm ci`
- Development server: `npm run dev`
- Production build: `npm run build`
- Lint: `npm run lint`
- Lint one file: `npx eslint src/path/to/file.ts`

The frontend has no test script or test framework configured. Vite reads `VITE_API_BASE_URL` from `.env.development` or `.env.production`.

Before designing or implementing any layouts or components, review the existing design documentation in "Gym-Management-System\docs\VISUAL-IDENTITY.md" and the MUI theme in `src/config/theme.ts`.

### Docker

Run Compose from `docker/`:

- Start the stack: `docker compose --env-file .env -f docker-compose.yml up --build`
- Stop the stack: `docker compose --env-file .env -f docker-compose.yml down`

The stack requires an `.env` file for JWT keys, HTTPS certificate password, SMTP settings, PostgreSQL, and Redis. It starts the API, frontend, PostgreSQL 18.6, and password-protected Redis 8.10.1. Do not commit secrets or environment files.

## Architecture

The backend follows Clean Architecture:

- `backend/GYM.Domain/`: entities, value objects, domain errors, and repository contracts. It must not depend on the other application projects.
- `backend/GYM.Application/`: DTOs, application services, service interfaces, and application errors. Services implement business workflows and define abstractions used below or beside it.
- `backend/GYM.Infrastructure/`: EF Core `GymDbContext`, entity configurations, repositories, Unit of Work, Redis, JWT/refresh-token, hashing, and SMTP implementations.
- `backend/GYM.API/`: minimal API entry points, versioned route composition, middleware, authentication/authorization, CORS, Swagger, and dependency registration.
- `backend/GYM.UnitTests/`: xUnit tests using FluentAssertions and Moq.

Keep dependencies pointed inward: API -> Application/Infrastructure, Application -> Domain, and Infrastructure -> Application/Domain. Add business behavior to Domain/Application code rather than endpoints or repositories.

The frontend is a Vite + React 19 + TypeScript application using MUI and React Router:

- `src/app/`: router and application providers.
- `src/features/`: feature-oriented pages, components, API wrappers, types, and auth hooks.
- `src/context/` and `src/lib/axios.ts`: authentication state and HTTP/session behavior.
- `src/components/`: shared route/loading/not-found components.
- `src/config/`: environment-derived configuration.

`main.tsx` mounts `AuthProvider` outside the router and theme providers. `/` redirects to `/dashboard`; public routes are `/login`, `/register`, and `/verify-email`, while `/dashboard` is protected by `ProtectedRoute`.

## Repository conventions

- Existing backend AI guidance in `backend/.github/copilot-instructions.md` is authoritative for backend code: preserve Clean Architecture, cancellation tokens, EF Core conventions, validation/result patterns, security, and gym-level data isolation.
- API endpoints use minimal APIs grouped by version and feature. `EndpointExtensions.cs` composes `/api/v{version:apiVersion}` routes; new V1 endpoints should follow the existing `Endpoints/V1` extension pattern.
- Business failures use the repository's `Result`/`Result<T>` and `Error` types. Validation failures are converted through `ValidationErrors`; do not invent a separate controller or HTTP error system.
- Domain entities use factories and value objects. EF Core-specific behavior belongs in `Infrastructure/EntityConfigurations` and `GymDbContext`, not Domain entities.
- `GymDbContext` applies all `IEntityTypeConfiguration<T>` classes from the Infrastructure assembly. When changing persistence, inspect migrations and entity configurations together.
- Application services and infrastructure implementations are registered in their respective `DependencyInjection.cs` files. Add or change registrations there and the API composition will inherit them.
- Unit tests are organized under `ApplicationTests/ServicesTests` and `DomainTests/{EntitiesTests,ValueObjectsTests}`. They use `[Fact]`, FluentAssertions, and Moq; follow nearby test structure.
- The frontend uses the feature folder layout and small `*.api.ts`/`*.endpoints.ts` pairs. API endpoint constants belong in the feature endpoint file, while request/response mapping belongs in the API wrapper.
- Axios sends the access token as a Bearer header and uses an HttpOnly refresh cookie with `withCredentials: true`. Keep refresh locking and 401 retry behavior in `src/lib/axios.ts`/`refresh-session.ts`; do not duplicate refresh logic in components.
- Auth state keeps the access token in memory and restores it through the refresh endpoint. Session changes use `auth:session-refreshed` and `auth:session-expired` browser events.
