---
type: Reference
title: "Technology stack"
description: "Technologies and tools used in the project, with the versions that are fixed so far."
tags: [project, technology]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T16:25:50Z" }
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
| Client | React with TypeScript | React 19.3, TypeScript 7.0 |
| Client build tool and linter | Vite, `oxlint` | Vite 8.4 |
| Components and styling | Mantine (MIT licence): core, form, hooks | 9.9 |
| Routing | React Router | 8.5 |
| Client data loading | native `fetch` and own hooks | no library |
| Containers (optional way to run the application) | Docker with Docker Compose; images `dotnet/sdk:10.0`, `dotnet/aspnet:10.0`, `node:26-alpine`, `nginxinc/nginx-unprivileged:stable-alpine` | not fixed |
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
| Docker Desktop (Docker / Compose) | 29.10.1 / 5.8.1 | Running the application in containers |

# Knowledge and agent tooling

- This knowledge base follows Open Knowledge Format v0.3.
- Agents use the `okf` and `postman` plugins when available.

[^readme]: README
[^sdk]: .NET SDK pin
[^backend]: Backend instructions
