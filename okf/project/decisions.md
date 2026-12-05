---
type: Decision Log
title: "Project decisions"
description: "Decisions made by the owner, with reasons where they are known."
tags: [project, decisions]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T16:38:42Z" }
---

All entries are as of 2026-12-05. A reason is given only where it is known.

| Decision | Reason or note |
|---|---|
| Topic: beer catalog (`beers`, `breweries`) | Chosen by the owner |
| C# Minimal API backend and separate React client | Replaced an earlier plan to use Next.js; the assignment allows other stacks |
| .NET 10 instead of .NET 11 | Chosen by the owner |
| Vite and TypeScript for the client | Chosen stack |
| Postman for testing and demonstrating the API | The assignment accepts it as a testing tool |
| Collection stored as YAML files in `postman/` | Replaced a single exported JSON collection |
| Postman is used only locally, and the collection is kept up to date with each API change | Chosen by the owner |
| Knowledge base in OKF inside the repository | Chosen by the owner |
| Repository is self-contained: no links to or mentions of files outside it | Chosen by the owner |
| Only the owner commits and pushes | The owner reviews changes first |
| Database name `beer_catalog` | Proposed by the agent, accepted by the owner |
| Data describes existing Czech breweries and real beers, nothing invented | Chosen by the owner |
| Required beer fields: `beer_id`, `name`, `abv` (0–70), `brewery_id` (existing); `style` and `description` optional | Proposed by the agent, accepted by the owner |
| Bonuses: brewery existence check and `GET /api/beers/{id}/full` with `$lookup` | Proposed by the agent, accepted by the owner |
| Client reaches the API through the Vite proxy in development | Avoids CORS setup; proposed by the agent, accepted by the owner |
| `beer_id` and `brewery_id` are GUIDs, replacing ids like `B01` and `101` | Chosen by the owner |
| GUIDs stored as lowercase strings; the client generates new `beer_id`s | Readable in exports and URLs, and the duplicate-id 409 stays testable; proposed by the agent |
| Teacher's contact and course materials are not published | The repository is public; proposed by the agent |
| Official MongoDB .NET Driver, no ORM or ODM layer | Queries stay close to MongoDB; accepted by the owner |
| One backend project with folders; business logic in services that use the driver directly (no repository layer, no controllers) | Chosen by the owner, to keep it simple |
| Endpoints in an `Endpoints` folder, one class per resource with named handler methods; replaced writing them in `Program.cs` | Chosen by the owner, to keep `Program.cs` uncluttered |
| Validation with data annotations through the built-in `AddValidation()` | Chosen by the owner; no separate validation in each endpoint |
| Errors in the standard .NET Problem Details format, the client adapts to it | Chosen by the owner; differs from the error shape in the assignment example |
| Duplicate `beer_id` rejected by a unique index | Chosen by the owner |
| Solution file in the `slnx` format | Chosen by the owner, so the project opens in any tool |
| `DotNetEnv` for `.env`, no other extra packages, no `_id` in responses, central error handling, text score in search results, typed `$lookup` pipeline | Proposed by the agent, accepted by the owner |
| Backend has its own `backend/CLAUDE.md` with its technical information | Chosen by the owner |
| Services are registered as transient; the database context stays a singleton | Transient services chosen by the owner; `MongoClient` is thread-safe and pools connections, so one instance is reused |
| The backend can also run with Docker Compose, against the same Atlas database as development | Chosen by the owner |
| Numbers in request bodies must be JSON numbers | Matches the `abv` rule; decided by the agent during implementation |
| Mantine as the component library, replacing the earlier choice of Tailwind CSS | Chosen by the owner, for a good-looking client with little code |
| Client in light layers `ui`, `hooks`, `api`, `domain` | Chosen by the owner |
| Native `fetch` with own hooks; React Router for navigation | Chosen by the owner |
| New endpoint `GET /api/breweries` for the brewery selection in the form | Chosen by the owner |
| Forms are validated only by the API | Chosen by the owner; rules stay in one place and 400 messages can be shown |
| Client interface in English, light color scheme only, beers shown as a grid of cards | Chosen by the owner |
| The client runs with the Vite dev server and also in Docker Compose with the backend | Chosen by the owner |
| Search runs while the user types, with a debounce and without a button | Chosen by the owner, to show how fast it is |
| Search finds parts of words and ignores diacritics | Chosen by the owner |
| It is built as `$text` followed by a regular expression query, not Atlas Search or a stored normalized field | Decided by the agent: the assignment requires `$text` sorted by `textScore`, and the data model stays unchanged |
| The client has its own `client/CLAUDE.md` with its technical information | Proposed by the agent, following the backend |
| The root `docker-compose.yml` includes nested compose files of the backend and the client; the whole application runs on `http://localhost:3000` | Chosen by the owner |
| The repository root has only one compose file | Chosen by the owner |
| In the whole application only the client publishes a port and forwards `/api` to the backend | Port 3000 is used by the client; proposed by the agent |
