---
type: Reference
title: "Beer Catalog client"
description: "The planned screens of the React client and how they use the API."
tags: [project, client]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T15:36:10Z" }
sources:
  - id: agents
    resource: "../../CLAUDE.md"
    title: "Agent instructions (CLAUDE.md)"
---

React, TypeScript, Vite and Tailwind CSS. Not scaffolded yet.[^agents]

| Screen or action | Behaviour | Requests |
|---|---|---|
| Home | Loads all beers; search field; click a beer for Details; New button | `GET /api/beers`, `GET /api/beers/search` |
| Details | The beer and its brewery; Edit and Delete | `GET /api/beers/{id}`, `GET /api/breweries/{brewery_id}` |
| New | Empty form | `POST /api/beers` |
| Edit | Changes the selected beer | `PUT /api/beers/{id}` |
| Delete | Asks for confirmation | `DELETE /api/beers/{id}` |

After add, edit or delete the client returns to Home and reloads the data. API errors are shown on screen. The API answers errors as .NET Problem Details, so the client shows every message in `errors` if present, otherwise `detail`, otherwise `title`, without depending on the exact keys in `errors` (they are C# names such as `BeerId`).[^agents]

A new beer gets its `beer_id` from `crypto.randomUUID()`, so the user does not type a GUID.

During development the client reaches the API through the Vite proxy, so no CORS setup is needed.

[^agents]: Agent instructions (CLAUDE.md)
