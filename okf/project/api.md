---
type: API Endpoint
title: "Beer Catalog API"
description: "The endpoints of the project API with status codes and behaviour."
tags: [project, api]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T15:30:09Z" }
sources:
  - id: readme
    resource: "../../README.md"
    title: "README"
  - id: agents
    resource: "../../CLAUDE.md"
    title: "Agent instructions (CLAUDE.md)"
---

Base URL in development: `http://localhost:3000`. The API is not implemented yet; this is its contract.[^agents]

| Method and URL | Description | Statuses |
|---|---|---|
| `GET /api/beers` | All beers | 200, 500 |
| `GET /api/beers/search?query=` | Text search with `$text`, sorted by `textScore` | 200 (also for `[]`), 400 missing or blank query, 500 |
| `GET /api/beers/{id}` | One beer by `beer_id` | 200, 404, 500 |
| `GET /api/breweries/{id}` | One brewery by `brewery_id` | 200, 400 non-GUID id, 404, 500 |
| `POST /api/beers` | Add a beer | 201, 400, 409 duplicate `beer_id`, 500 |
| `PUT /api/beers/{id}` | Change only the fields sent, never `beer_id` | 200, 400, 404, 500 |
| `DELETE /api/beers/{id}` | Delete a beer | 200, 404, 500 |

# Rules

- Errors use the standard .NET Problem Details format, not the shape of the assignment example: validation errors have `title` and `errors` (field name → list of messages); other errors have `title`, `status` and possibly `detail`.[^agents]
- POST and PUT verify that the referenced brewery exists; an unknown brewery is 400.
- A negative `abv` must be rejected.
- A duplicate `beer_id` is detected by the unique index and answered with 409.
- Field types are in the [data model](data-model.md).

# Example body

```json
{
  "beer_id": "cc97fba0-c188-42b2-a442-e0d1b6fac2cf",
  "name": "Test Beer",
  "style": "Lager",
  "abv": 4.5,
  "brewery_id": "59401c2e-e295-4fbe-ae93-297970e72d66",
  "description": "Temporary beer created from Postman."
}
```

Required on creation: `beer_id`, `name`, `abv` (number 0–70) and `brewery_id` (existing brewery); `style` and `description` are optional. Both ids must be GUIDs (400 otherwise); the client generates the `beer_id`. A non-GUID beer id in a URL answers 404. The bonus endpoint `GET /api/beers/{id}/full` (beer joined with its brewery by `$lookup`) is planned. The wording of error messages is not decided yet. General rules from the assignment are in [REST API](../assignment/rest-api.md).

[^readme]: README
[^agents]: Agent instructions (CLAUDE.md)
