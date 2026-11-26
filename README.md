# TutorDesk

Backend for a private tutor: students, schedule, payments, homework and diagnostic tests.

It's a learning pet project that I also use for real with my own students. **Status: work in progress.**

## Features

### MVP

- **Students**: profile, school grade, goal (OGE, EGE, programming, …), parent contact, hourly rate. Students who stop are archived, not deleted, so their history stays.
- **Schedule**
  - one-off and weekly recurring lessons
  - lesson statuses: planned, completed, cancelled, rescheduled
  - moving a single lesson out of a series without breaking the series
  - lessons can't overlap; offline lessons keep a travel-time buffer between them
- **Payments**
  - record payments from families
  - a balance for each student (prepaid or in debt), computed from payments and completed lessons
  - changing a student's rate doesn't change the price of past lessons
- **Homework**: an assignment tied to a lesson, with a deadline, a done flag and the tutor's comment.
- **Diagnostics**: tests with scores per topic, to track progress over time.
- **Reports**: income by month, debtors, lessons per student.

### Planned

- Accounts and roles (JWT): the tutor manages everything; parents and students see their own schedule, homework and balance.
- Telegram bot with reminders about lessons and homework.
- Background jobs: extending recurring series, sending reminders.
- Caching with Redis.
- Deployment to a server.

## Tech stack

- .NET 10, ASP.NET Core Web API (controllers)
- PostgreSQL, EF Core (migrations)
- NUnit; integration tests with WebApplicationFactory and Testcontainers
- JWT authentication
- Docker, docker-compose, GitHub Actions

## Database

The schema and the reasoning behind it are in [docs/schema.md](docs/schema.md). It covers the tricky parts:

- price snapshots for each lesson
- a computed balance
- preventing overlapping lessons with a PostgreSQL exclusion constraint
- recurring lessons and rescheduling

## Getting started

Requirements: [.NET 10 SDK](https://dotnet.microsoft.com/download). PostgreSQL will be needed from stage 3.

```bash
dotnet build
dotnet test
dotnet run --project src/TutorDesk.Api
```

The API listens on `http://localhost:5199`. In the Development environment, the OpenAPI document is served at `/openapi/v1.json`.

## Project structure

```
src/TutorDesk.Api/          Web API
  Controllers/              HTTP endpoints
  Services/                 business logic
  Models/                   domain entities
  Dtos/                     request and response models
  Data/                     data access
  Middleware/               custom middleware
tests/TutorDesk.UnitTests/  NUnit unit tests
docs/                       design documents
```

## Roadmap

- [x] 1. Project setup, feature list, database schema design
- [ ] 2. Web API with in-memory data: controllers, routing, DI, middleware, configuration, Swagger
- [ ] 3. PostgreSQL + EF Core: migrations, LINQ queries, raw SQL, indexes
- [ ] 4. Layered architecture, DTOs, validation, error handling, logging
- [ ] 5. Authentication: registration, login, JWT, roles
- [ ] 6. Unit and integration tests
- [ ] 7. Docker, docker-compose, GitHub Actions CI
- [ ] 8. Telegram bot, background jobs, Redis, deployment
