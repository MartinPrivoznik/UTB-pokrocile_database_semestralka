---
type: Status
title: "Progress and next steps"
description: "What is done, what remains and which questions are open."
tags: [project, status]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T16:55:50Z" }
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
- README with six sections; "How to run" covers the database, backend and client.[^readme]
- Atlas database `beer_catalog` with 17 beers and 8 breweries; connection tested.
- Text index `name_text_description_text` on `beers`; search checked in `mongosh`.
- Unique index `beer_id_unique`; a duplicate insert was checked to fail.
- Backend technology and architecture decided and written down in `backend/CLAUDE.md`; local `backend/.env` created.
- Backend with the seven endpoints and the `$lookup` bonus. All 20 Postman requests returned the expected status when replayed by a script on 2026-12-05; 500 and startup failures were checked separately.
- `Dockerfile` and `docker-compose.yml` for the backend. On 2026-12-05 the API started both with the launch profile (`dotnet run`) and with Docker Compose, and all 20 Postman requests, replayed by a script, returned the expected status in both.
- `GET /api/breweries` added; the Postman collection has 21 requests, all with the expected status when replayed by a script on 2026-12-05.
- Live search with a debounce added to the client. A trial of partial-word search in the backend was removed again; the collection has 21 requests.
- Client with Home, Details, New, Edit and Delete. A browser walkthrough with headless Chrome passed against the Vite server and against Docker Compose on 2026-12-05.
- Client and backend together in Docker Compose on `http://localhost:3000`, through nested compose files. On 2026-12-05 the browser walkthrough and all 21 Postman requests, replayed by a script, passed there.
- Exports and `indexes.txt` in `database/`; on 2026-12-05 they matched the Atlas data.
- Final check on 2026-12-05 from an unpacked archive: the README import commands into an empty local MongoDB, running without Docker (21 requests and the browser walkthrough passed, 500 with the database stopped) and with Docker Compose against Atlas.

# Remaining

- [ ] Owner's own check of the client in a browser
- [ ] Run the Postman collection in Postman itself[^agents]
- [ ] Make the GitHub repository public or share it with the teacher (an anonymous request got 404 on 2026-12-05)
- [ ] ZIP `A26416_BeerCatalog.zip`, upload to Moodle

# Registration

Whether the topic is entered in the registration spreadsheet and whether the defense date is registered and confirmed is not recorded yet. See [defense](../assignment/defense.md).

[^agents]: Agent instructions (CLAUDE.md)
[^readme]: README
