---
type: Decision Log
title: "Project decisions"
description: "Decisions made by the owner, with reasons where they are known."
tags: [project, decisions]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T15:01:34Z" }
---

All entries are as of 2026-12-05. A reason is given only where it is known.

| Decision | Reason or note |
|---|---|
| Topic: beer catalog (`beers`, `breweries`) | Chosen by the owner |
| C# Minimal API backend and separate React client | Replaced an earlier plan to use Next.js; the assignment allows other stacks |
| .NET 10 instead of .NET 11 | Chosen by the owner |
| Vite, TypeScript and Tailwind CSS for the client | Chosen stack |
| Postman for testing and demonstrating the API | The assignment accepts it as a testing tool |
| Collection stored as YAML files in `postman/` | Replaced a single exported JSON collection |
| Postman is used only locally, and the collection is kept up to date with each API change | Chosen by the owner |
| Knowledge base in OKF inside the repository | Chosen by the owner |
| Repository is self-contained: no links to or mentions of files outside it | Chosen by the owner |
| Only the owner commits and pushes | The owner reviews changes first |
| Teacher's contact and course materials are not published | The repository is public; proposed by the agent |
