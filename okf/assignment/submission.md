---
type: Requirement
title: "Submission"
description: "Structure and content of the submitted ZIP or GitHub repository, README sections and the upload checklist."
tags: [assignment, submission, readme]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T14:47:46Z" }
---

# Package

One ZIP named `StudentID_ProjectName.zip`:

```
StudentID_ProjectName.zip
├── backend/    source and project files, .env.example
├── client/     client source
├── database/   JSON exports of A and B, indexes.txt
└── README.md   the six sections
```

A public GitHub repository (or one shared with the teacher) with the same structure is accepted as an alternative to the ZIP.

# backend/

Include the source, package files, extra folders and `.env.example` with variable names only (`MONGODB_URI`, `DB_NAME`, `PORT`). Never include `node_modules/` or `.env`. Other stacks such as ASP.NET Core: the full source and project files, but not `bin/`, `obj/` or `target/`.

# client/ and database/

- Client files. With React, Angular or Vue: source and `package.json`, no `node_modules/` or build folders.
- Both collections exported as JSON (Compass, or the command below).
- `indexes.txt` with the command that created the text index.

```bash
mongoexport --uri="<connection_string>" --collection=<name> --out=<name>.json --jsonArray
```

# README.md, all six sections required

| # | Section | Content |
|---|---|---|
| 1 | Student and project | Student ID, name, project title, short description |
| 2 | Technology stack | Backend, client, API testing tool |
| 3 | Data model | Names and fields of A and B; the common field |
| 4 | Text index | Collection, indexed fields, the `$text` query, how the search endpoint uses it |
| 5 | API endpoints | Method, URL, short description; at least 7 |
| 6 | How to run | Import data, set `.env`, install, start the server, open the client |

The teacher follows "How to run" step by step. Test it by unzipping into a new folder and following your own steps.

# Checklist before upload

- Defense date registered and confirmed by email.
- ZIP named `StudentID_ProjectName.zip`.
- `backend/` has the source code and package file.
- `node_modules/` and `.env` are not included.
- `.env.example` is included.
- `client/` contains all client files.
- `database/` has both JSON exports and `indexes.txt`.
- Each collection has at least 3 fields and 5 documents.
- `README.md` has all six sections.
- The project runs by following "How to run".

Upload deadlines are in [defense and deadlines](defense.md).
