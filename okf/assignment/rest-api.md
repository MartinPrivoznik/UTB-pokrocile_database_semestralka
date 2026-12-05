---
type: Requirement
title: "Requirement 2: REST API"
description: "The seven required endpoints, their behaviour, validation rules, status codes and test plan."
tags: [assignment, api, testing]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T14:47:46Z" }
---

# Endpoints

At least 7 endpoints. `a` and `b` stand for collections A and B.

| Method | Endpoint | Purpose | MongoDB | Statuses |
|---|---|---|---|---|
| GET | `/a` | All documents of A | `find()` | 200 |
| GET | `/a/:id` | One document of A | `findOne()` | 200, 404 |
| GET | `/b/:id` | One document of B | `findOne()` | 200, 400, 404 |
| GET | `/a/search?query=` | Search A with the text index | `find({ $text })` | 200, 400 |
| POST | `/a` | Add to A | `insertOne()` | 201, 400, 409 |
| PUT | `/a/:id` | Edit a document of A | `updateOne()` | 200, 400, 404 |
| DELETE | `/a/:id` | Delete a document of A | `deleteOne()` | 200, 404 |

Every endpoint answers 500 when the API or the database fails.

# Behaviour of every endpoint

- Accepts the expected parameters or JSON body and validates them.
- Performs the MongoDB operation.
- Returns the right status code and a clear JSON response.
- Handles invalid IDs and missing documents; no misleading 200.

400 or 404: if the ID could never exist (wrong format) answer 400; if it is well formed but missing, answer 404.

# Rules per endpoint

- **All A:** returns the list, for example sorted by title.
- **Search:** a missing or blank `query` gives 400; results are sorted by `textScore`; nothing found is 200 with `[]`. The search route must not be captured by the `/a/:id` route.
- **One B:** a numeric ID is converted to a number before querying, otherwise an existing document answers 404.
- **POST:** the ID of A is required and unused (otherwise 409); required fields are present and not empty; numbers are checked for type and a sensible range; the reference to B is required and of the right type; optional fields default to `""`. The document is built from allowed fields only. Validation errors are `{ "errors": [...] }`.
- **PUT:** validates and changes only the fields sent; the ID never changes; no allowed field sent gives 400; `matchedCount === 0` gives 404; returns the updated document.
- **DELETE:** `deletedCount === 0` gives 404; otherwise 200 with `{ "message": "..." }`.
- **Errors:** other errors are `{ "error": "..." }`; unexpected failures are logged and answered with 500.

# Optional bonus features

- `GET /a/:id/full`: the A document together with its B document, joined with `$match`, `$lookup` and `$unwind`; 404 if the A document is missing.
- POST and PUT answer 400 if the referenced B document does not exist.

# Testing

Test the API alone first with Thunder Client, Postman, Insomnia or curl: for each endpoint a successful request, a non-existing ID where it applies, and invalid input where it applies.

| # | Endpoint | Normal | Non-existing or duplicate | Invalid input |
|---|---|---|---|---|
| 1 | `GET /a` | 200, all documents | | |
| 2 | `GET /a/:id` | 200 | unknown ID: 404 | |
| 3 | `GET /b/:id` | 200 | unknown ID: 404 | non-numeric ID: 400 |
| 4 | `GET /a/search` | matching word: 200 | word with no match: 200 `[]` | no query: 400 |
| 5 | `POST /a` | new ID: 201 | same ID again: 409 | `{}`: 400 |
| 6 | `PUT /a/:id` | valid change: 200 | unknown ID: 404 | value out of range: 400 |
| 7 | `DELETE /a/:id` | 200 | same ID again: 404 | |

Test PUT and DELETE only on a test document created for the purpose; there is no undo.
