---
type: Status
title: "Progress and next steps"
description: "What is done, what remains and which questions are open."
tags: [project, status]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T16:16:39Z" }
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
- Postman collection for all endpoints.
- Knowledge base with the assignment and project chapters.
- README with six sections; "How to run" covers the database and backend.[^readme]
- Atlas database `beer_catalog` with 17 beers and 8 breweries; connection tested.
- Text index `name_text_description_text` on `beers`; search checked in `mongosh`.
- Unique index `beer_id_unique`; a duplicate insert was checked to fail.
- Backend technology and architecture decided and written down in `backend/CLAUDE.md`; local `backend/.env` created.
- Backend with the seven endpoints and the `$lookup` bonus. All 20 Postman requests returned the expected status when replayed by a script on 2026-12-05; 500 and startup failures were checked separately.
- `Dockerfile` and `docker-compose.yml` for the backend. On 2026-12-05 the API started both with the launch profile (`dotnet run`) and with Docker Compose, and all 20 Postman requests, replayed by a script, returned the expected status in both.
- Exports and `indexes.txt` in `database/` (re-export after later data changes; import into a fresh cluster not yet tested).

# Remaining

- [ ] Backend: add `GET /api/breweries`
- [ ] Client project: Home, Details, New, Edit, Delete
- [ ] Client and backend together in Docker Compose
- [ ] Run the Postman collection in Postman itself[^agents]
- [ ] README "How to run" for the client; test the whole section from a fresh clone
- [ ] ZIP `A26416_BeerCatalog.zip`, upload to Moodle

# Registration

Whether the topic is entered in the registration spreadsheet and whether the defense date is registered and confirmed is not recorded yet. See [defense](../assignment/defense.md).

# Client design

Technology, layers and screens of the client are decided ([client](client.md)); no client code yet.

[^agents]: Agent instructions (CLAUDE.md)
[^readme]: README
