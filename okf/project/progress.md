---
type: Status
title: "Progress and next steps"
description: "What is done, what remains and which questions are open."
tags: [project, status]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T14:53:03Z" }
sources:
  - id: agents
    resource: "../../CLAUDE.md"
    title: "Agent instructions (CLAUDE.md)"
  - id: readme
    resource: "../../README.md"
    title: "README"
---

State as of 2026-12-05.

# Done

- Repository skeleton.
- Postman collection for all seven endpoints (not yet run against an API).
- Knowledge base with the assignment and project chapters.
- README with six sections; "How to run" is a placeholder.[^readme]

# Remaining

- [ ] Atlas database, two collections, at least 5 documents each; connection not tested
- [ ] Text index on `beers`
- [ ] Backend project and the seven endpoints[^agents]
- [ ] Client project: Home, Details, New, Edit, Delete
- [ ] Run the Postman collection against the API
- [ ] `database/beers.json`, `database/breweries.json`, `database/indexes.txt`
- [ ] README "How to run", tested from a fresh clone
- [ ] ZIP `A26416_BeerCatalog.zip`, upload to Moodle

# Registration

Whether the topic is entered in the registration spreadsheet and whether the defense date is registered and confirmed is not recorded yet. See [defense](../assignment/defense.md).

# Undecided

Database name, package versions, validation ranges and error messages, how the client reaches the API in development.

[^agents]: Agent instructions (CLAUDE.md)
[^readme]: README
