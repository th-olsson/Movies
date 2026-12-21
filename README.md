# Movies API

A RESTful Web API for movies, actors, reviews and genres, built with ASP.NET Core and Entity Framework Core.
The project started as a monolithic API and was then refactored into a Clean Architecture with separate layers.

## Tech stack

- .NET 10, ASP.NET Core Web API
- Entity Framework Core with SQL Server (LocalDB)
- API versioning with `Asp.Versioning`
- OpenAPI with Scalar for interactive documentation
- xUnit, Moq and `FakeTimeProvider` for unit tests

## Architecture

The solution is split into projects with dependencies pointing inwards, towards the core:

| Project | Responsibility |
|---|---|
| `Movies.API` | Startup: `Program.cs`, dependency injection, middleware, OpenAPI and Scalar |
| `Movies.Presentation` | Controllers. Thin: they receive requests and return responses |
| `Movies.Services` | Business logic and business rules, mapping between entities and DTOs |
| `Movies.Contracts` | Service interfaces (`IMovieService`, `IServiceManager` etc.) |
| `Movies.Core` | Entities, DTOs, repository interfaces, exceptions, paging and rules |
| `Movies.Data` | `DbContext`, migrations, seed data and repository implementations |
| `Movies.Services.Tests` | Unit tests for the service layer |

```
API ──► Presentation ──► Contracts ──► Core
 │                                       ▲
 ├──► Services ──► Contracts             │
 └──► Data ──────────────────────────────┘
```

Data access uses the Repository and Unit of Work patterns. Read queries use `AsNoTracking`, and changes are saved through `IUnitOfWork.CompleteAsync()`.

## Getting started

### Prerequisites

- .NET 10 SDK
- SQL Server LocalDB (included with Visual Studio)

### Run the API

1. Clone the repository.
2. Create the database:
   ```
   dotnet ef database update --project Movies.Data --startup-project Movies.API
   ```
3. Start the API:
   ```
   dotnet run --project Movies.API
   ```
4. Open Scalar at `https://localhost:<port>/scalar` to explore and test the API (Development only).

In Development, the database is seeded with sample movies, actors, reviews and genres at startup.

## API versioning

The API uses URL versioning, e.g. `/api/v1/Movies` and `/api/v2/Movies`. Supported versions are returned in the `api-supported-versions` response header.

| Version | Difference |
|---|---|
| v1 | Movies have `duration` |
| v2 | `duration` is renamed to `durationInMinutes` (breaking change), and movies include their `genres` |

All other endpoints are the same in both versions. Scalar shows one document per version.

## Endpoints

All routes start with `/api/v{version}`.

| Method | Route | Description |
|---|---|---|
| GET | `/Movies` | Paged list of movies, filter by `genre`, `year` or `actor` |
| GET | `/Movies/{id}` | A movie |
| GET | `/Movies/{id}/details` | A movie with details, reviews, actors and genres |
| POST | `/Movies` | Create a movie |
| PUT | `/Movies/{id}` | Replace title, year and duration |
| PATCH | `/Movies/{id}` | Partially update a movie and its details (JSON Patch) |
| DELETE | `/Movies/{id}` | Delete a movie |
| GET | `/Actors` | Paged list of actors |
| GET | `/Actors/{id}` | An actor |
| POST | `/Actors` | Create an actor |
| PUT | `/Actors/{id}` | Update an actor |
| DELETE | `/Actors/{id}` | Delete an actor |
| POST | `/Movies/{movieId}/Actors/{actorId}` | Add an actor to a movie |
| GET | `/Movies/{movieId}/Reviews` | Paged list of reviews for a movie |
| GET | `/Reviews/{id}` | A review |
| POST | `/Movies/{movieId}/Reviews` | Create a review |
| DELETE | `/Reviews/{id}` | Delete a review |
| GET | `/Genres` | Paged list of genres |

### Paging

List endpoints accept `page` (default 1) and `pageSize` (default 10, max 100) and return:

```json
{
  "data": [ ... ],
  "meta": { "totalItems": 42, "currentPage": 1, "totalPages": 5, "pageSize": 10 }
}
```

### JSON Patch example

`PATCH /api/v1/Movies/3` with content type `application/json-patch+json`:

```json
[
  { "op": "replace", "path": "/title", "value": "Inception (Director's Cut)" },
  { "op": "replace", "path": "/details/budget", "value": 170000000 }
]
```

## Business rules

- A movie title must be unique.
- A movie must have at least one existing genre.
- A movie can have at most 10 reviews, or 5 if it is more than 20 years old.
- A documentary cannot have a budget over 1 000 000.
- A documentary can have at most 10 actors.

## Error handling

Errors are returned as ProblemDetails (RFC 9457) by a global exception handler:

| Status | When |
|---|---|
| 400 | Invalid input or a broken business rule |
| 404 | The resource was not found |
| 409 | A conflict, e.g. a duplicate title or too many reviews |
| 500 | An unexpected error (no internal details are exposed outside Development) |

## Logging

The API uses the built-in `ILogger<T>` with structured message templates, e.g.
`_logger.LogDebug("Getting movie {MovieId}", id)`.

| Environment | Level for `Movies.*` | What you see |
|---|---|---|
| Development (`appsettings.Development.json`) | Debug | Each controller action, e.g. paging, filters and created ids |
| Other (`appsettings.json`) | Information | Logins, registrations and errors |

Security events are logged by the auth service: successful logins and registrations (Information)
and failed login attempts (Warning). Passwords and email addresses are never logged, only user ids.
Unexpected errors are logged by the global exception handler.

## Authentication and authorization

Users are managed with ASP.NET Core Identity and authenticate with JWT.

1. Register with `POST /api/Auth/register` (new users get the User role), or use the seeded admin.
2. Log in with `POST /api/Auth/login` to get a token (valid for 15 minutes).
3. Send it as `Authorization: Bearer <token>`. In Scalar, paste it under Authentication.

| Endpoints | Access |
|---|---|
| All GET endpoints | Public |
| Create a review | Logged-in users |
| Create, update and delete movies and actors, delete reviews | Admin |

The JWT secret and the admin credentials are stored in User Secrets:

```json
{
  "JwtSettings": { "Secret": "<at least 32 characters>" },
  "AdminUser": { "Email": "admin@movies.local", "Password": "<password>" }
}
```

## Tests

Unit tests for the service layer mock the Unit of Work, so they run without a database. Time-dependent rules use `TimeProvider`, which makes the tests independent of the current date.

```
dotnet test
```

## Project history

| Tag | State |
|---|---|
| `monolith` | The original monolithic API |
| `clean-architecture` | Refactored into layers, before versioning and documentation |
| `jwt-basic` | JWT authentication with a hardcoded demo user |
| `identity` | ASP.NET Core Identity with registration, roles and JWT |
| `logging` | Structured logging with ILogger and environment-specific log levels |
