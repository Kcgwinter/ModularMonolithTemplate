This Modular Monolith Template will be used to create custom software and complex websites for customers.
Currently only planed to be used as private / Winterbyte LLC. 

# Modular monolith template

A starter template for a modular monolith on ASP.NET Core. It is a single deployable API split into modules with clear boundaries, so a project can grow module by module without becoming a tangled monolith.

Status: work in progress. The architecture is settled, and the template is being built step by step.

## Architecture

- Vertical slices with clean architecture inside each module (Domain, Application, Infrastructure).
- A Contracts project per module, the only part of a module other modules may reference.
- One Postgres schema and one DbContext per module.
- An append-only Audit module.
- The Host is the only executable and the only project that wires modules together.

## Technologies

- .NET (current LTS) with ASP.NET Core minimal APIs (API only, no MVC controllers)
- EF Core with PostgreSQL
- Wolverine, in-memory handlers with a transactional outbox
- JWT bearer authentication
- Serilog with a Seq sink for logs
- API versioning, health checks and ProblemDetails error responses
- Docker and Docker Compose (API, PostgreSQL, Seq)
- GitHub Actions, running on every push and pull request
- Testcontainers, NetArchTest or ArchUnitNET for integration and architecture tests

## Project layout

```
src/
  Host/                        ASP.NET Core host
  Shared/                      Auth, outbox, logging, health checks
  Modules/
    Tickets/                   Sample module (Domain, Application, Infrastructure, Contracts)
    Audit/                     Append-only audit log
tests/
  Tests.Unit/
  Tests.Integration/
  Tests.Architecture/
docker-compose.yml
architecture.md
```

## Getting started

Prerequisites: the .NET SDK, Docker, and Git.

```
docker compose up --build
```

Copy `.env.example` to `.env` and fill in the values before starting.

Run the tests:

```
dotnet test
```

## Documentation

See `architecture.md` for the architecture decisions and the rules for dependencies between projects.

## Using the template

Clone or use it as a GitHub template, rename the solution and the sample module, and follow the module checklist in `architecture.md` to add a new module.
