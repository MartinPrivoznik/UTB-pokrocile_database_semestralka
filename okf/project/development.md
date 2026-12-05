---
type: Playbook
title: "Development setup and conventions"
description: "Configuration, code style, Git rules and documentation duties."
tags: [project, development]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T16:29:31Z" }
sources:
  - id: backend
    resource: "../../backend/CLAUDE.md"
    title: "Backend instructions"
  - id: agents
    resource: "../../CLAUDE.md"
    title: "Agent instructions (CLAUDE.md)"
  - id: env
    resource: "../../backend/.env.example"
    title: "Environment variable template"
  - id: editorconfig
    resource: "../../.editorconfig"
    title: "Editor configuration"
  - id: gitignore
    resource: "../../.gitignore"
    title: "Git ignore rules"
  - id: sdk
    resource: "../../backend/global.json"
    title: ".NET SDK pin"
---

# Configuration

`backend/.env` (never committed) with the variables listed in `backend/.env.example`:[^env]

| Variable | Meaning |
|---|---|
| `MONGODB_URI` | Atlas connection string, secret |
| `DB_NAME` | Database name |
| `PORT` | API port, 3000 |

.NET does not load `.env` files by itself, so the backend uses `DotNetEnv`.[^backend] Backend conventions are in `backend/CLAUDE.md`. The database is `beer_catalog`. Atlas setup steps are in [setup and troubleshooting](../assignment/setup.md).

# Commands

Run from `backend/`, where `global.json` selects the .NET 10 SDK:[^backend]

```bash
dotnet build BeerCatalog.slnx
dotnet run --project BeerCatalog.Api
dotnet format BeerCatalog.slnx
```

With Docker instead of the .NET SDK:[^backend]

```bash
docker compose up --build
```

Compose sets `API_HOST=0.0.0.0` so that the published port reaches the API; outside Docker the API listens on `localhost`.

Client, from `client/` (Node.js 22.22 or newer):[^agents]

```bash
npm install
npm run dev
npm run build
npm run lint
```

The whole application, from the repository root: `docker compose up --build` (application on `http://localhost:3000`, with the API under `/api` on the same address).

There are no unit tests and no test project.[^agents]

# Code style

UTF-8, LF line endings, final newline; 2-space indentation, 4 spaces for C# and project files.[^editorconfig] Code, comments and README are in English.[^agents]

# Not versioned

`.env` files, `bin/`, `obj/`, `node_modules/`, build output, IDE settings, ZIP archives and personal agent settings.[^gitignore]

# Rules for agents

- Never commit or push; the owner does that after review.[^agents]
- Keep `CLAUDE.md`, `README.md`, this knowledge base and the Postman collection current.
- Nothing in the repository links to or mentions files outside it.
- No secrets, course materials, personal contacts or other students' data.

[^agents]: Agent instructions (CLAUDE.md)
[^env]: Environment variable template
[^editorconfig]: Editor configuration
[^gitignore]: Git ignore rules
[^sdk]: .NET SDK pin
[^backend]: Backend instructions
