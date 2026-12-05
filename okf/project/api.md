---
type: API Endpoint
title: "Beer Catalog API"
description: "The endpoints of the project API with status codes and behaviour."
tags: [project, api]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T14:53:03Z" }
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
| `GET /api/breweries/{id}` | One brewery by `brewery_id` | 200, 400 non-numeric id, 404, 500 |
| `POST /api/beers` | Add a beer | 201, 400, 409 duplicate `beer_id`, 500 |
| `PUT /api/beers/{id}` | Change only the fields sent, never `beer_id` | 200, 400, 404, 500 |
| `DELETE /api/beers/{id}` | Delete a beer | 200, 404, 500 |

# Rules

- Errors are JSON: `{ "error": "..." }` or `{ "errors": ["..."] }`.[^agents]
- POST and PUT verify that the referenced brewery exists; an unknown brewery is 400.
- A negative `abv` must be rejected.
- Field types are in the [data model](data-model.md).

# Example body

```json
{
  "beer_id": "B99",
  "name": "Test Beer",
  "style": "Lager",
  "abv": 4.5,
  "brewery_id": 101,
  "description": "Temporary beer created from Postman."
}
```

Exact validation ranges and error messages are not decided yet. General rules from the assignment are in [REST API](../assignment/rest-api.md).

[^readme]: README
[^agents]: Agent instructions (CLAUDE.md)
