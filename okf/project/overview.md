---
type: Project
title: "Beer Catalog overview"
description: "What the project is, who it is for and how the repository is organized."
tags: [project]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T14:53:03Z" }
sources:
  - id: readme
    resource: "../../README.md"
    title: "README"
  - id: agents
    resource: "../../CLAUDE.md"
    title: "Agent instructions (CLAUDE.md)"
---

Beer Catalog is a semester project for Advanced Database Systems at Tomas Bata University in Zlín, by Martin Přívozník (student ID A26416).[^readme] It is a web application for browsing and managing beers, searching them by name or description, and viewing the brewery that makes each beer.

The repository is public and is also the submitted work.[^agents] The assignment it fulfils is described in [assignment](../assignment/index.md).

# Repository structure

| Path | Content |
|---|---|
| `backend/` | ASP.NET Core Minimal API |
| `client/` | React client |
| `database/` | JSON exports of both collections and `indexes.txt` |
| `okf/` | This knowledge base |
| `postman/` | [Postman collection](postman.md) |
| `README.md` | Submission documentation with six required sections |
| `CLAUDE.md` | Instructions for coding agents |

# Chapters

[Technology stack](tech-stack.md), [architecture](architecture.md), [data model](data-model.md), [API](api.md), [client](client.md), [development](development.md), [Postman](postman.md), [pitfalls](pitfalls.md), [decisions](decisions.md), [progress](progress.md).

[^readme]: README
[^agents]: Agent instructions (CLAUDE.md)
