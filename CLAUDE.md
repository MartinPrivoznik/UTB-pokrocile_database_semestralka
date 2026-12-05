# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Git rules

**Agents never commit and never push.** The owner does both personally, after reviewing the changes. This includes subagents, and any command or skill that would commit, push or open a pull request. Leave finished work uncommitted and summarize what changed.

## Keeping documentation current

Updating `CLAUDE.md` and `README.md` is part of every task. Do it in the same task as the change, without being asked; a task is not finished while either file is out of date.

- `CLAUDE.md` (this file, for agents): current state, commands (build, run, lint, test, single test), architecture, conventions, decisions made by the owner and pitfalls discovered along the way. Remove what no longer applies instead of only appending.
- `README.md` (for the reader of the submission): technology stack, data model, text index, endpoints, how to run and repository structure. Keep the six numbered sections, and replace placeholders and the work-in-progress note once they are no longer true.
- When a change affects neither file, leave them as they are. In the final summary, say which of the two were updated.

## Project

Beer Catalog: semester project for Advanced Database Systems (UTB Zlín). The owner communicates in Czech; code, comments and README are in English. The code has to be explained line by line at the defense, so prefer simple, readable code over abstractions.

This repository is public and is also the submitted work. Never add secrets, course materials or other students' data.

## Current state

Only the skeleton exists: `backend/`, `client/` and `database/` hold placeholders, and neither project is scaffolded. **Do not create the .NET or React project until asked.** Remove a folder's `.gitkeep` once it has real content.

## Architecture

React client → REST API (ASP.NET Core Minimal API) → MongoDB Atlas. The client never talks to MongoDB; every database operation goes through the API.

- `backend/`: .NET 10 (`net10.0`, pinned by `backend/global.json`), official `MongoDB.Driver`. Configuration comes from `MONGODB_URI`, `DB_NAME` and `PORT` in `backend/.env`; keep `.env.example` in sync (names only). .NET does not load `.env` files by itself.
- `client/`: React, Vite, TypeScript, Tailwind CSS.
- `database/`: `beers.json`, `breweries.json` (JSON array exports) and `indexes.txt` with the `createIndex` command.

The data model, text index and endpoint list are defined in `README.md` (sections 3–5). The six numbered README sections are required by the assignment, and "How to run" must work from a fresh clone.

## API contract

Exactly two collections, at least 5 documents each, and one text index (`beers`: `name`, `description`). Seed data is in English.

| Endpoint                                                              | Statuses                                             |
| --------------------------------------------------------------------- | ---------------------------------------------------- |
| `GET /api/beers`                                                      | 200, 500                                             |
| `GET /api/beers/search?query=` (`$text`, sorted by `textScore`)       | 200 (also for `[]`), 400 missing or blank query, 500 |
| `GET /api/beers/{id}`                                                 | 200, 404, 500                                        |
| `GET /api/breweries/{id}`                                             | 200, 400 non-numeric id, 404, 500                    |
| `POST /api/beers`                                                     | 201, 400, 409 duplicate `beer_id`, 500               |
| `PUT /api/beers/{id}` (changes only the fields sent, never `beer_id`) | 200, 400, 404, 500                                   |
| `DELETE /api/beers/{id}`                                              | 200, 404, 500                                        |

- Errors are JSON: `{ "error": "..." }` or `{ "errors": ["..."] }`.
- Documents are addressed by `beer_id` / `brewery_id`, not `_id`.
- POST and PUT also verify that the referenced brewery exists.

## ASP.NET Core pitfalls

- An `{id:int}` route constraint turns `/api/breweries/abc` into 404. Take the id as `string` and parse it to return 400.
- Binding failures (bad JSON, wrong type, missing required query parameter) give a default 400 without the JSON shape above. Bind nullable values and validate in the handler.
- Field names are snake_case in both BSON and JSON; map both explicitly.

## Client behavior

- Home: loads all beers, search field calling the search endpoint, click a beer for Details, New button.
- Details: the beer plus its brewery (two requests, linked by `brewery_id`), Edit and Delete with confirmation.
- New opens an empty form. After add, edit or delete, return to Home and reload the data.
- API errors are shown on screen.

## Commands

No build, run or test commands exist yet.
