# Architecture

This document records the architecture of the modular monolith template: how the system is split, the rules that keep the modules independent, and the decisions behind them.

## Overview

The template is one deployable ASP.NET Core API. Its functionality is split into modules. Each module owns its own code, data schema and DbContext, and talks to other modules only through published contracts and events.

```
Clients
  |
  v
API host (minimal APIs, JWT, versioning, health checks)
  |
  v
Modules (Wolverine in-memory handlers, transactional outbox)
  Tickets   Audit   (more modules later)
  |
  v
PostgreSQL (one schema per module)

Supporting: Serilog to Seq, Docker Compose, GitHub Actions
```

## Solution structure

- `src/Host`: the only executable. It wires modules together and exposes their endpoints.
- `src/Shared`: cross-cutting code used by all modules: authentication, the outbox, logging, health checks and error mapping.
- `src/Modules/<Module>/<Module>.Domain`: entities, value objects and domain rules. No framework dependencies.
- `src/Modules/<Module>/<Module>.Application`: use cases, organised as one folder per feature (vertical slices).
- `src/Modules/<Module>/<Module>.Infrastructure`: the module's DbContext, mappings and migrations.
- `src/Modules/<Module>/<Module>.Contracts`: integration events and DTOs. The only part of a module that other modules may reference.
- `tests/`: unit, integration and architecture tests.

## Dependency rules

These rules are enforced by architecture tests in `tests/Tests.Architecture`, and the build fails when one is broken.

1. Domain references nothing outside itself.
2. Application references its own module's Domain and Contracts, and Shared.
3. Infrastructure references its own module's Application and Domain.
4. Host references every module's Application, Infrastructure and Contracts, and Shared.
5. A module may reference another module's Contracts project only. It never references another module's Domain, Application or Infrastructure.
6. Shared references no module.

## Module pattern

Every module follows the same shape:

- Modules implement `IModule`. The Host registers each module's services and maps its endpoints through that interface.
- Each module has its own DbContext, its own Postgres schema and its own migrations history.
- Features are vertical slices: a feature folder holds its request, handler, validator and endpoint.
- Modules communicate by publishing integration events through Wolverine. Events are stored in the outbox in the same transaction as the business data.

## Key decisions

| Area | Decision |
|---|---|
| Module boundaries | Vertical slices with clean architecture inside each module |
| Public surface | One Contracts project per module |
| Data | One schema and one DbContext per module |
| Messaging | Wolverine in-memory handlers with a transactional outbox |
| Database | EF Core on PostgreSQL |
| API style | Minimal APIs only, API only (no MVC controllers, no UI) |
| Authentication | JWT only |
| Logging | Serilog, with Seq as the sink |
| Audit | A separate, append-only Audit module |
| Versioning | API versioning included from the start |
| Health | Liveness and readiness health checks included |
| Local runtime | Docker Compose (API, PostgreSQL, Seq) |
| Delivery | GitHub Actions on every push; `main` is protected and accepts merge requests only |
| Tenancy | No multi-tenancy for now |

## Sample module: Tickets

The Tickets module is the reference implementation of the module pattern. It lets users create tickets from inside the software. When a ticket is created, it publishes a `TicketCreated` event, which the Audit module records.

## Audit module

The Audit module records events from other modules. Its table is append-only: the Audit DbContext exposes no update or delete operations, and the application database role is intended to have no UPDATE or DELETE rights on the audit table.

## Adding a module

1. Create the module's Domain, Application, Infrastructure and Contracts projects.
2. Give the module its own Postgres schema and DbContext.
3. Add project references only as the dependency rules allow.
4. Implement `IModule` and register the module in the Host.
5. Add an architecture test for the new module.
6. Add the module to the diagram in this document.

