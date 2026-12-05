# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Git rules

**Agents never commit and never push.** The owner does both personally, after reviewing the changes. This includes subagents, and any command or skill that would commit, push or open a pull request. Leave finished work uncommitted and summarize what changed.

## Keeping documentation, OKF and the Postman collection current

Updating `CLAUDE.md`, `README.md`, the OKF bundle and the Postman collection is part of every task. Do it in the same task as the change, without being asked; a task is not finished while any of them is out of date.

- `CLAUDE.md` (this file, for agents): current state, commands (build, run, lint, test, single test), architecture, conventions, decisions made by the owner and pitfalls discovered along the way. Remove what no longer applies instead of only appending.
- `backend/CLAUDE.md`: technical information about the backend only (stack, structure, conventions, commands, pitfalls). Keep backend details there, not here.
- `README.md` (for the reader of the submission): technology stack, data model, text index, endpoints, how to run and repository structure. Keep the six numbered sections, and replace placeholders and the work-in-progress note once they are no longer true.
- `okf/`: the knowledge base (rules under "Knowledge base (OKF)").
- `postman/Beer Catalog API/`: every endpoint with its success request and its 400, 404 and 409 requests where it returns them. Add, change or remove requests and their status tests along with the API (rules under "API testing: Postman").
- When a change affects none of them, leave them as they are. In the final summary, say which were updated.

## Self-contained repository

**Nothing in the repository may link to or mention files outside it.** This applies to code, documentation, the Postman collection and OKF.

## Knowledge base (OKF)

`okf/` is an Open Knowledge Format v0.3 bundle. Start at [okf/index.md](okf/index.md).

**Look there for information about the assignment:** [okf/assignment/](okf/assignment/index.md). It describes the whole assignment on its own.

**Project knowledge** is in [okf/project/](okf/project/index.md). When a fact changes there, in `README.md` or in this file, update all places that state it; tick off [progress.md](okf/project/progress.md) and add to [decisions.md](okf/project/decisions.md) as you go.

| Project topic | File |
|---|---|
| Beer Catalog overview | [overview.md](okf/project/overview.md) |
| Technology stack | [tech-stack.md](okf/project/tech-stack.md) |
| Architecture | [architecture.md](okf/project/architecture.md) |
| Data model | [data-model.md](okf/project/data-model.md) |
| Beer Catalog API | [api.md](okf/project/api.md) |
| Beer Catalog client | [client.md](okf/project/client.md) |
| Development setup and conventions | [development.md](okf/project/development.md) |
| Postman collection | [postman.md](okf/project/postman.md) |
| Technical pitfalls | [pitfalls.md](okf/project/pitfalls.md) |
| Project decisions | [decisions.md](okf/project/decisions.md) |
| Progress and next steps | [progress.md](okf/project/progress.md) |

Assignment:

| Question | File |
|---|---|
| What must be built; final checklist | [overview.md](okf/assignment/overview.md) |
| Topic rules and registration spreadsheet | [topic-and-registration.md](okf/assignment/topic-and-registration.md) |
| Collections and text index | [database.md](okf/assignment/database.md) |
| Endpoints, validation, status codes, test plan | [rest-api.md](okf/assignment/rest-api.md) |
| Client screens | [client.md](okf/assignment/client.md) |
| What to submit, README sections | [submission.md](okf/assignment/submission.md) |
| Defense registration and deadlines | [defense.md](okf/assignment/defense.md) |
| Atlas setup and troubleshooting | [setup.md](okf/assignment/setup.md) |
| Contradictions and unresolved points | [open-questions.md](okf/assignment/open-questions.md) |

### Keeping OKF current

**Agents extend and update the bundle continuously, as part of every task**, without waiting to be asked.

- Record durable knowledge: decisions and their reasons, data model and architecture changes, answers from the teacher, progress and deadlines, resolved open questions, recurring problems and their fixes.
- Use the `okf:okf-generate` skill to write and `okf:okf-consume` to answer from the bundle. Without the plugin (`okf@open-knowledge-format`), follow the conventions of the existing files.
- Only facts you can back up, with `generated` on each concept. Add `sources` only for files inside the repository or public URLs. No `verified` entry unless the owner confirms it.
- Concepts are self-contained: describe the content itself instead of pointing to documents elsewhere.
- Update the existing concept instead of adding a duplicate, keep the `index.md` files current and add a dated entry to `okf/log.md`.
- Validate with the skill's `scripts/validate.py okf` (needs PyYAML; keep the virtualenv outside the repository).
- The bundle is public: summaries only, no copied course materials, personal contacts, secrets or other students' data.

## Project

Beer Catalog: semester project for Advanced Database Systems (UTB Zlín). The owner communicates in Czech; code, comments and README are in English. The code has to be explained line by line at the defense, so prefer simple, readable code over abstractions.

This repository is public and is also the submitted work. Never add secrets, course materials (the requirement summaries in `okf/` are fine) or other students' data.

## Current state

The database is ready: Atlas database `beer_catalog` (17 beers, 8 breweries, text index), exported to `database/`. The backend ([backend/CLAUDE.md](backend/CLAUDE.md)) and the client ([client/CLAUDE.md](client/CLAUDE.md)) are implemented. The Postman collection passes against the API, and the client was checked in a browser with the Vite server and with Docker Compose. The OKF bundle exists. Remove a folder's `.gitkeep` once it has real content.

## Architecture

React client → REST API (ASP.NET Core Minimal API) → MongoDB Atlas. The client never talks to MongoDB; every database operation goes through the API.

- `backend/`: .NET 10 Minimal API with `MongoDB.Driver`; endpoints in `Endpoints/` call services, which use the driver directly. Details in [backend/CLAUDE.md](backend/CLAUDE.md).
- `client/`: React, Vite, TypeScript, Mantine, React Router; layers `ui` → `hooks` → `api` → `domain`. Details in [client/CLAUDE.md](client/CLAUDE.md).
- `database/`: `beers.json`, `breweries.json` (JSON array exports) and `indexes.txt` with the `createIndex` command.
- `docker-compose.yml` (the only compose file in the root): includes `client/docker-compose.yml` and takes `api` from `backend/docker-compose.yml` with `extends`, removing its published port and setting `PORT=3000`. Define services in the nested files.

The data model, text index and endpoint list are defined in `README.md` (sections 3–5). The six numbered README sections are required by the assignment, and "How to run" must work from a fresh clone.

## API contract

Exactly two collections, at least 5 documents each, and one text index (`beers`: `name`, `description`). A unique index on `beers.beer_id` guards against duplicates. Database `beer_catalog`. Data describes real Czech breweries and beers; never invent facts. Styles and descriptions are in English, names stay Czech.

`beer_id` and `brewery_id` are GUIDs stored as lowercase strings (not BSON UUID). The client generates `beer_id` for a new beer (`crypto.randomUUID()`).

Validation decided by the owner: `beer_id`, `name`, `abv` (number 0–70) and `brewery_id` (existing brewery) are required; `style` and `description` are optional. In development the client reaches the API through the Vite proxy (no CORS).

| Endpoint                                                              | Statuses                                             |
| --------------------------------------------------------------------- | ---------------------------------------------------- |
| `GET /api/beers`                                                      | 200, 500                                             |
| `GET /api/beers/search?query=` (see "Search" below)                   | 200 (also for `[]`), 400 missing/blank/too long, 500 |
| `GET /api/beers/{id}`                                                 | 200, 404, 500                                        |
| `GET /api/breweries` (bonus, for the client's brewery selection)      | 200, 500                                             |
| `GET /api/breweries/{id}`                                             | 200, 400 non-GUID id, 404, 500                       |
| `POST /api/beers`                                                     | 201, 400, 409 duplicate `beer_id`, 500               |
| `PUT /api/beers/{id}` (changes only the fields sent, never `beer_id`) | 200, 400, 404, 500                                   |
| `DELETE /api/beers/{id}`                                              | 200, 404, 500                                        |
| `GET /api/beers/{id}/full` (bonus, beer with `brewery`)               | 200, 404, 500                                        |

- Errors use the standard .NET Problem Details format: validation errors carry `errors` (field name → list of messages), other errors `title` and possibly `detail`.
- Documents are addressed by `beer_id` / `brewery_id`, not `_id`.
- POST rejects a `beer_id` or `brewery_id` that is not a GUID with 400. A non-GUID beer id in a URL is simply not found (404).
- POST and PUT also verify that the referenced brewery exists.
- Search (decided by the owner: parts of words, diacritics ignored): first `$text` sorted by `textScore`, as the assignment requires, then beers found only by regular expressions on `name` and `description`, sorted by name. Keep the `$text` query. A query has at most 100 characters.

## API testing: Postman

The API is tested and demonstrated at the defense with Postman. `postman/Beer Catalog API/` is a Postman collection stored as YAML files: one folder per group, one `*.request.yaml` per request, and `.resources/definition.yaml` for descriptions and the variables (`baseUrl` and the test ids). It has a success request for every endpoint and 400, 404 and 409 requests where the endpoint returns them (500 is not covered); each request asserts its status code. Postman is used only locally, on these files; `postman/.postman/resources.yaml` is its manifest of local resources. Keep the collection up to date continuously, in the same task as each API change.

- Changes to endpoints, URLs, parameters, request or response bodies, validation, status codes, seed data or `PORT` all require a matching change here.
- Edit the YAML files directly, following the layout of the existing ones, and keep the "Testing with Postman" part of `README.md` accurate.
- When the backend can be run, check the changed requests against it. If you could not, say so in the summary.
- The collection variables `beerId` and `breweryId` must exist in the seed data, `newBeerId` and `unknownId` must not; `hoppy` matches at least one beer and `xyzabc` none.
- Folders run in order: the beer `newBeerId` is created, edited and deleted, so a full run leaves the data unchanged. Keep it that way.
- The PUT 400 case sends a negative `abv`, so validation must reject it.

## Client behavior

- Home: loads all beers, search field calling the search endpoint while the user types (debounced), click a beer for Details, New button.
- Details: the beer plus its brewery (two requests, linked by `brewery_id`), Edit and Delete with confirmation.
- New opens an empty form. After add, edit or delete, return to Home and reload the data.
- API errors are shown on screen. The client adapts to Problem Details: show every message in `errors` if present, otherwise `detail`, otherwise `title`; do not depend on the exact key names in `errors`.

## Commands

Backend (from `backend/`, needs the .NET 10 SDK and `backend/.env`): `dotnet build BeerCatalog.slnx`, `dotnet run --project BeerCatalog.Api`, `dotnet format BeerCatalog.slnx`. With Docker instead of the SDK: `docker compose up --build`.

Client (from `client/`): `npm install`, `npm run dev` (port 5173, needs the backend on 3000), `npm run build` (includes the type check), `npm run lint`. There are no unit tests.

Whole application (from the repository root): `docker compose up --build` on `http://localhost:3000` (client, with `/api` forwarded to the backend). Do not run plain `docker compose config` there or in `backend/`: it prints the secrets of `backend/.env`; use `--quiet` or `--services`.

After data changes in Atlas, re-export both collections (`MONGODB_URI` set):

```bash
mongoexport --uri "$MONGODB_URI" --db beer_catalog --collection beers --jsonArray --pretty --sort '{"name":1}' --out database/beers.json
mongoexport --uri "$MONGODB_URI" --db beer_catalog --collection breweries --jsonArray --pretty --sort '{"name":1}' --out database/breweries.json
```

API tests are run from Postman (Collection Runner) against the running backend.
