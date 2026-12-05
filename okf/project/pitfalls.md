---
type: Playbook
title: "Technical pitfalls"
description: "Known traps in ASP.NET Core and MongoDB for this project."
tags: [project, troubleshooting]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T14:53:03Z" }
sources:
  - id: agents
    resource: "../../CLAUDE.md"
    title: "Agent instructions (CLAUDE.md)"
---

These are expected traps recorded before implementation.

| Pitfall | Consequence | What to do |
|---|---|---|
| `{id:int}` route constraint | `/api/breweries/abc` answers 404 instead of 400 | Take the id as `string` and parse it |
| Framework binding failures (bad JSON, wrong type, missing query parameter) | Default 400 without the project's JSON error shape | Bind nullable values and validate in the handler |
| snake_case field names | C# property names do not match BSON or JSON | Map both explicitly |
| `.env` files | .NET does not load them by itself | Load the file or set environment variables |
| MongoDB text index | No Czech stemming | Keep seed data in English |

[^agents] General connection problems are in [setup and troubleshooting](../assignment/setup.md).

[^agents]: Agent instructions (CLAUDE.md)
