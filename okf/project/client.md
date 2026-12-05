---
type: Reference
title: "Beer Catalog client"
description: "The planned design, screens and API use of the React client."
tags: [project, client]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T16:16:39Z" }
sources:
  - id: agents
    resource: "../../CLAUDE.md"
    title: "Agent instructions (CLAUDE.md)"
  - id: client
    resource: "../../client/CLAUDE.md"
    title: "Client instructions"
---

React, TypeScript, Vite, Mantine components and React Router; data is loaded with native `fetch`. Not scaffolded yet. The goal is a small, minimalistic client with little code.[^client]

# Layers

```
ui  -->  hooks  -->  api  -->  domain
```

`domain` holds types, `api` one function per endpoint, `hooks` the loading, error and save logic, and `ui` the pages and components. The user interface never calls `fetch` directly. There are no repository interfaces or dependency injection.[^client]

# Screens

| Screen or action | Behaviour | Requests |
|---|---|---|
| Home | Grid of beer cards with brewery names; search field; click a beer for Details; New button | `GET /api/beers`, `GET /api/beers/search`, `GET /api/breweries` |
| Details | The beer and its brewery; Edit and Delete | `GET /api/beers/{id}`, `GET /api/breweries/{brewery_id}` |
| New | Empty form with a brewery selection | `GET /api/breweries`, `POST /api/beers` |
| Edit | Changes the selected beer | `PUT /api/beers/{id}` |
| Delete | Asks for confirmation | `DELETE /api/beers/{id}` |

After add, edit or delete the client returns to Home and reloads the data. API errors are shown on screen. The API answers errors as .NET Problem Details, so the client shows every message in `errors` if present, otherwise `detail`, otherwise `title`, without depending on the exact keys in `errors` (they are C# names such as `BeerId`).[^agents]

A new beer gets its `beer_id` from `crypto.randomUUID()`, so the user does not type a GUID.

`GET /api/breweries` is still to be added to the backend. Forms are validated only by the API. The interface is in English with a light color scheme.[^client]

During development the client reaches the API through the Vite proxy, so no CORS setup is needed. It will also be possible to run it with Docker Compose together with the backend.

[^agents]: Agent instructions (CLAUDE.md)
[^client]: Client instructions
