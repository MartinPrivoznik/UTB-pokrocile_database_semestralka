---
type: Playbook
title: "Postman collection"
description: "Layout, requests, test data expectations and use of the Beer Catalog API collection."
tags: [project, postman, testing]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T16:38:42Z" }
sources:
  - id: collection
    resource: "../../postman/Beer%20Catalog%20API/.resources/definition.yaml"
    title: "Beer Catalog API collection definition"
  - id: postman-link
    resource: "../../postman/.postman/resources.yaml"
    title: "Postman local resource manifest"
  - id: agents
    resource: "../../CLAUDE.md"
    title: "Agent instructions (CLAUDE.md)"
  - id: readme
    resource: "../../README.md"
    title: "README"
---

Postman is used to test the API and to demonstrate it at the defense. It is used only locally, on the files in the repository.[^agents] The collection **Beer Catalog API** has 24 requests in 7 folders.[^collection] On 2026-12-05 all requests returned the expected status when replayed against the API by a script; they have not been run in the Postman application.

# Layout

```
postman/
├── .postman/resources.yaml                  manifest of local resources
├── Beer Catalog API/
│   ├── .resources/definition.yaml           description, variables
│   └── <folder>/
│       ├── .resources/definition.yaml       folder order
│       └── <request name>.request.yaml
└── postman/globals/workspace.globals.yaml   workspace globals (empty)
```

The manifest points to the collection folder.[^postman-link]

# Variables

| Variable | Meaning |
|---|---|
| `baseUrl` | API address, `http://localhost:3000` |
| `beerId` | A seeded beer (Pilsner Urquell) |
| `breweryId` | A seeded brewery (Plzeňský Prazdroj) |
| `newBeerId` | The temporary beer the run creates and deletes |
| `unknownId` | A GUID that exists nowhere |

# Request file format

```yaml
$kind: http-request
url: "{{baseUrl}}/api/beers/{{beerId}}"
method: GET
scripts:
  - type: afterResponse
    code: pm.test("Status is 200", () => pm.response.to.have.status(200));
    language: text/javascript
order: 1000
```

Requests with a body add `headers` (`Content-Type: application/json`) and `body` (`type: json`, `content`). `order` sets the position within the folder, and each folder definition sets the folder's position.

# Requests

| Folder | Request | Call | Note | Expected |
|---|---|---|---|---|
| 1. List beers | All beers (200) | `GET /api/beers` |  | 200 |
| 2. Beer detail | Existing beer (200) | `GET /api/beers/{{beerId}}` |  | 200 |
| 2. Beer detail | Unknown beer (404) | `GET /api/beers/{{unknownId}}` |  | 404 |
| 2. Beer detail | Beer with brewery (200) | `GET /api/beers/{{beerId}}/full` | bonus | 200 |
| 2. Beer detail | Unknown beer with brewery (404) | `GET /api/beers/{{unknownId}}/full` | bonus | 404 |
| 3. Brewery detail | All breweries (200) | `GET /api/breweries` | bonus | 200 |
| 3. Brewery detail | Existing brewery (200) | `GET /api/breweries/{{breweryId}}` |  | 200 |
| 3. Brewery detail | Unknown brewery (404) | `GET /api/breweries/{{unknownId}}` |  | 404 |
| 3. Brewery detail | Malformed id (400) | `GET /api/breweries/abc` |  | 400 |
| 4. Text search | Matching term (200) | `GET /api/beers/search?query=hoppy` |  | 200 |
| 4. Text search | Part of a word (200) | `GET /api/beers/search?query=gamb` | also asserts a Gambrinus beer | 200 |
| 4. Text search | Without diacritics (200) | `GET /api/beers/search?query=medved` | also asserts a medvěd beer | 200 |
| 4. Text search | No match (200) | `GET /api/beers/search?query=xyzabc` | also asserts `[]` | 200 |
| 4. Text search | Missing query (400) | `GET /api/beers/search` |  | 400 |
| 4. Text search | Too long query (400) | `GET /api/beers/search?query=aaa…` (101 characters) |  | 400 |
| 5. Add beer | New beer (201) | `POST /api/beers` | `newBeerId`, `breweryId` | 201 |
| 5. Add beer | Duplicate beer_id (409) | `POST /api/beers` | `newBeerId` again | 409 |
| 5. Add beer | Empty body (400) | `POST /api/beers` | `{}` | 400 |
| 5. Add beer | Unknown brewery (400) | `POST /api/beers` | `unknownId`, `unknownId` | 400 |
| 6. Edit beer | Change one field (200) | `PUT /api/beers/{{newBeerId}}` | `abv` 5.2 | 200 |
| 6. Edit beer | Unknown beer (404) | `PUT /api/beers/{{unknownId}}` | `abv` 5.2 | 404 |
| 6. Edit beer | Invalid value (400) | `PUT /api/beers/{{newBeerId}}` | `abv` -1 | 400 |
| 7. Delete beer | Delete the new beer (200) | `DELETE /api/beers/{{newBeerId}}` |  | 200 |
| 7. Delete beer | Delete it again (404) | `DELETE /api/beers/{{newBeerId}}` |  | 404 |

500 responses are not covered.

# Running

1. Start the API; `baseUrl` defaults to `http://localhost:3000`.[^collection]
2. Open the cloned repository folder in Postman as a local, Git-connected workspace.[^readme]
3. Send single requests, or run the whole collection in order with the Collection Runner.

The Postman CLI can run a collection by path (`postman collection run <collection-path>`); it has not been installed or tried here.

# Dependencies between requests

The run creates the beer `newBeerId`, edits it and deletes it, so a complete run leaves the data unchanged.[^agents] Folders 6 and 7 depend on folder 5. If a run stops early and that beer stays in the database, "New beer" answers 409 on the next run: run "Delete the new beer" first.

Expected seed data is listed in the [data model](data-model.md).

# Changing the collection

The collection is kept up to date continuously: a change of endpoints, URLs, parameters, bodies, validation, status codes, seed data or port needs a matching change in the same task. Edit the YAML files following the existing layout.[^agents]

[^collection]: Beer Catalog API collection definition
[^postman-link]: Postman local resource manifest
[^agents]: Agent instructions (CLAUDE.md)
[^readme]: README
