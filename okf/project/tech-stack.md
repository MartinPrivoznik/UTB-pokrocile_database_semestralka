---
type: Reference
title: "Technology stack"
description: "Technologies and tools used in the project, with the versions that are fixed so far."
tags: [project, technology]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T16:16:39Z" }
sources:
  - id: backend
    resource: "../../backend/CLAUDE.md"
    title: "Backend instructions"
  - id: readme
    resource: "../../README.md"
    title: "README"
  - id: sdk
    resource: "../../backend/global.json"
    title: ".NET SDK pin"
---

# Application

| Part | Technology | Version |
|---|---|---|
| Database | MongoDB Atlas | cluster version not recorded |
| Backend language and runtime | C#, .NET | .NET 10 (`net10.0`); SDK pinned to 10.0.100 with `rollForward: latestFeature`[^sdk] |
| API framework | ASP.NET Core Minimal API | part of .NET 10 |
| Database driver | MongoDB .NET Driver (`MongoDB.Driver`), no ORM or ODM | 3.14.1[^backend] |
| `.env` loading | `DotNetEnv` | 3.2.0 |
| Validation | Data annotations with built-in Minimal API validation (`AddValidation()`) | part of .NET 10 |
| Error responses | Problem Details | part of .NET 10 |
| Client (planned) | React with TypeScript | React 19 |
| Client build tool | Vite | 8 |
| Components and styling | Mantine (MIT licence) | 9 |
| Routing | React Router | 8 |
| Client data loading | native `fetch` and own hooks | no library |
| Containers for the backend (optional way to run it) | Docker with Docker Compose; images `dotnet/sdk:10.0` and `dotnet/aspnet:10.0` | not fixed |
| API testing and demonstration | Postman | desktop app |

[^readme]

# Tools on the owner's machine

Checked on 2026-12-05. These are not requirements of the project.

| Tool | Version | Used for |
|---|---|---|
| .NET SDK | 10.0.404 (Homebrew `dotnet@10`, keg-only; the plain `dotnet` command is 11) | Backend |
| Node.js / npm | 26.14.0 / 11.21.3 | Client |
| mongosh | 2.14.3 | Database work, text index |
| mongoexport / mongoimport | 100.16.1 | JSON export and import |
| Postman | 12.39.6 | API testing |
| Docker Desktop (Docker / Compose) | 29.10.1 / 5.8.1 | Running the backend in a container |

# Knowledge and agent tooling

- This knowledge base follows Open Knowledge Format v0.3.
- Agents use the `okf` and `postman` plugins when available.

[^readme]: README
[^sdk]: .NET SDK pin
[^backend]: Backend instructions
