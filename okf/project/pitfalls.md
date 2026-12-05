---
type: Playbook
title: "Technical pitfalls"
description: "Known traps in ASP.NET Core, MongoDB, the client and containers for this project."
tags: [project, troubleshooting]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T16:51:06Z" }
sources:
  - id: agents
    resource: "../../CLAUDE.md"
    title: "Agent instructions (CLAUDE.md)"
---

Traps expected or met in this project; the search behaviour was observed on the seed data.

| Pitfall | Consequence | What to do |
|---|---|---|
| `{id:guid}` route constraint | `/api/breweries/abc` answers 404 instead of 400 | Take the id as `string` and use `Guid.TryParse` |
| GUIDs stored as text | An upper-case GUID matches nothing | Query with the parsed `Guid.ToString()`, which is lowercase |
| `UUID().toString()` in `mongosh` | Returns unreadable bytes, not the GUID text | Use `crypto.randomUUID()` |
| Framework binding failures (bad JSON, wrong type) | 400 without a message naming the field | Enable Problem Details and status code pages; keep body properties nullable so missing ones reach validation |
| Built-in validation skips a `null` parameter | `[Required] string? query` let a missing query through, and the search answered 500 | Declare `string query = ""` |
| Keys in `errors` | They are C# property names (`BeerId`), not JSON names | Write JSON names into the messages |
| `DotNetEnv` | `.env` values overwrite existing environment variables | Change `.env`, not the shell variable |
| snake_case field names | C# property names do not match BSON or JSON | Map both explicitly |
| `[RegularExpression]` annotation | Accepts an empty string | Use a custom attribute for "not blank when sent" |
| Validation errors in Problem Details | `errors` is an object keyed by field, not a list | The client collects the messages from all keys |
| Fresh database without the unique index | Duplicate `beer_id`s are accepted | Create the indexes from `database/indexes.txt` |
| `.env` files | .NET does not load them by itself | Load the file or set environment variables |
| MongoDB text index | No Czech stemming | Keep styles and descriptions in English |
| Czech names with the English text index | `Svijanský` finds the beers but `svijansky` finds nothing, and `medved` finds nothing; `knezna` does match `Kněžna` | Type names with diacritics when demonstrating search |
| Text search matches whole words | A fragment of a word does not match, also while typing in the live search | Demonstrate with whole words such as `hoppy`, `lager`, `IPA` |

[^agents] General connection problems are in [setup and troubleshooting](../assignment/setup.md).

# Client and containers

- A stopped API behind a proxy answers without a Problem Details body (502 or 504), so the client must not assume JSON in error responses.
- Fields that are empty are left out of the request; an empty string as `abv` would be a type error without field messages.
- `docker compose config` prints the values from `backend/.env`; validate with `--quiet`.
- nginx refuses to start when a fixed `proxy_pass` host does not exist; the client resolves `api` per request.
- `docker compose up` without `--build` starts the image built earlier, which may lack recent changes.

[^agents]: Agent instructions (CLAUDE.md)
