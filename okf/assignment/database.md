---
type: Requirement
title: "Requirement 1: MongoDB collections and text index"
description: "Requirements for the two collections, their relationship and the single text index."
tags: [assignment, mongodb]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T14:47:46Z" }
---

# Collections

- **Exactly two** collections: A is the main one (listed and searched), B is related.
- At least 3 meaningful fields in each.
- At least 5 documents in each.
- A common field links them, for example `A.b_id -> B.b_id`. It is a reference, not an enforced foreign key: each B document is stored once and A stores only its ID.
- Documents use their own ID field, not MongoDB's `_id`. Names of databases and collections are case-sensitive.

# Text index

- **Exactly one** of the two collections has a text index, on collection A.
- It can cover one text field or several. A collection can have only one text index.
- The [API search endpoint](rest-api.md) must use it.
- It updates itself; `createIndex` runs only once.

```js
db.a.createIndex({ title: "text", description: "text" })
db.a.getIndexes()
db.a.find({ $text: { $search: "space" } })
db.a.find({ $text: { $search: "space" } }, { title: 1, score: { $meta: "textScore" } })
  .sort({ score: { $meta: "textScore" } })
```

Search behaviour: not case-sensitive; several words mean OR; a quoted string is an exact phrase; no match returns nothing and is not an error.

# README section 4 must state

1. Which collection has the text index.
2. Which fields are indexed.
3. The MongoDB text search query.
4. How the API search endpoint uses the index.

# Practised in the course, not listed as a requirement

CRUD in mongosh (`insertOne`, `find`, `findOne`, `updateOne` with `$set`, `deleteOne`), filtering, sorting and projection, `$lookup` with `$unwind` and `$project`, and `$group` aggregation.
