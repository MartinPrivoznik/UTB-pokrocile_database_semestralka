---
type: Status
title: "Progress and next steps"
description: "What is done, what remains and which questions are open."
tags: [project, status]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T15:25:35Z" }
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
- README with six sections; "How to run" covers only the database so far.[^readme]
- Atlas database `beer_catalog` with 17 beers and 8 breweries; connection tested.
- Text index `name_text_description_text` on `beers`; search checked in `mongosh`.
- Unique index `beer_id_unique`; a duplicate insert was checked to fail.
- Backend technology and architecture decided and written down in `backend/CLAUDE.md`; local `backend/.env` created.
- Exports and `indexes.txt` in `database/` (re-export after later data changes; import into a fresh cluster not yet tested).

# Remaining

- [ ] Backend project and the seven endpoints[^agents]
- [ ] Client project: Home, Details, New, Edit, Delete
- [ ] Run the Postman collection against the API
- [ ] `$lookup` endpoint `GET /api/beers/{id}/full` (bonus)
- [ ] README "How to run", tested from a fresh clone
- [ ] ZIP `A26416_BeerCatalog.zip`, upload to Moodle

# Registration

Whether the topic is entered in the registration spreadsheet and whether the defense date is registered and confirmed is not recorded yet. See [defense](../assignment/defense.md).

# Undecided

Client package versions and the wording of error messages.

[^agents]: Agent instructions (CLAUDE.md)
[^readme]: README
