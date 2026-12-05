---
type: Reference
title: "Architecture"
description: "How the client, API and database fit together and what each folder is responsible for."
tags: [project, architecture]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T16:31:37Z" }
sources:
  - id: backend
    resource: "../../backend/CLAUDE.md"
    title: "Backend instructions"
  - id: agents
    resource: "../../CLAUDE.md"
    title: "Agent instructions (CLAUDE.md)"
---

```
React client  --HTTP/JSON-->  ASP.NET Core Minimal API  --MongoDB .NET Driver-->  MongoDB Atlas
```

The client never talks to MongoDB; every database operation goes through the API.[^agents]

| Component | Responsibility |
|---|---|
| `backend/` | The seven endpoints and two bonus ones, input validation, status codes, database access, configuration from `backend/.env` |
| `client/` | Home and Details screens, forms, displaying API errors |
| `database/` | Exported data of both collections and the text index command |
| `postman/` | Executable description of the expected API behaviour |

Code has to be explained line by line at the defense, so simple, readable code is preferred over abstractions.[^agents]

# Backend layers

```
Endpoints  -->  Services (business logic)  -->  MongoDB.Driver collections
```

One project in `backend/BeerCatalog.Api/` with a `backend/BeerCatalog.slnx` solution. Folders: `Endpoints`, `Data`, `Models`, `Contracts`, `Services`, `Validation`. `Program.cs` holds configuration, the database connection, dependency injection and error handling, and calls the endpoint mappings. There are no controllers and no repository layer; services do not deal with HTTP. `MongoContext`, which holds the one `MongoClient` database, is a singleton; services are transient.[^backend]

# Containers

The backend can also run in Docker: `backend/Dockerfile` builds it and `backend/docker-compose.yml` starts the service `api`. `client/docker-compose.yml` defines the service `client` (built by `client/Dockerfile`, served by nginx, which forwards `/api` to `api`). The only `docker-compose.yml` in the repository root includes the client's file and takes the `api` service from the backend's file with `extends`, removing its published port there (`include` cannot change an imported service without a second file). The whole application is then on `http://localhost:3000`. There is no database container; it connects to the same Atlas database as development, configured by `backend/.env`. Ports are published on the local computer only.[^backend]

# Client layers

`ui` → `hooks` → `api` → `domain`, see [client](client.md).

See [API](api.md), [client](client.md) and [data model](data-model.md). Backend and client exist ([progress](progress.md)).

[^agents]: Agent instructions (CLAUDE.md)
[^backend]: Backend instructions
