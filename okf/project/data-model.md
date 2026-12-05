---
type: Reference
title: "Data model"
description: "The beers and breweries collections, their relationship, the text index and the data the tests expect."
tags: [project, mongodb]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T14:53:03Z" }
sources:
  - id: readme
    resource: "../../README.md"
    title: "README"
  - id: agents
    resource: "../../CLAUDE.md"
    title: "Agent instructions (CLAUDE.md)"
---

# Collection A: `beers`

| Field | Type | Description |
|---|---|---|
| `beer_id` | string | Own identifier, e.g. `B01` |
| `name` | string | Beer name |
| `style` | string | Beer style, e.g. Lager, IPA, Stout |
| `abv` | double | Alcohol by volume in percent |
| `brewery_id` | int | Reference to a brewery |
| `description` | string | Free-text description |

# Collection B: `breweries`

| Field | Type | Description |
|---|---|---|
| `brewery_id` | int | Own identifier, e.g. `101` |
| `name` | string | Brewery name |
| `city` | string | City |
| `founded_year` | int | Year of foundation |

# Relationship

`beers.brewery_id` references `breweries.brewery_id`.[^readme] Documents are addressed by these fields, not by `_id`.[^agents] Field names are snake_case in both BSON and JSON.

# Text index

On `beers`, fields `name` and `description`.[^readme]

```js
db.beers.createIndex({ name: "text", description: "text" })
db.beers.find({ $text: { $search: "hoppy" } }, { score: { $meta: "textScore" } })
  .sort({ score: { $meta: "textScore" } })
```

# Seed data

No seed data exists yet. It must have at least 5 documents per collection, be written in English, and satisfy what the [Postman collection](postman.md) expects:[^agents]

- Beer `B01` and brewery `101` exist.
- Beers `B98`, `B99`, `B999` and brewery `999` do not exist.
- `hoppy` matches at least one beer, `xyzabc` matches none.

English is used because MongoDB text indexes have no Czech stemming.

[^readme]: README
[^agents]: Agent instructions (CLAUDE.md)
