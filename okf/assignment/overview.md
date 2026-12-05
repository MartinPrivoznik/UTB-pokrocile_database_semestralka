---
type: Assignment
title: "Semester project overview"
description: "What the semester project consists of and the minimum final checklist."
tags: [assignment, checklist]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T14:47:46Z" }
---

The semester project is one system made of a MongoDB Atlas database, a REST API and a web client. The client talks to the API over HTTP with JSON, and the API talks to Atlas through a MongoDB driver.

**Rule: the client never connects directly to MongoDB.** Every database operation goes through the API.

# Parts

0. [Topic and registration](topic-and-registration.md)
1. [Database and text index](database.md)
2. [REST API](rest-api.md)
3. [Web client](client.md)
4. [Submission](submission.md)
5. [Defense and deadlines](defense.md)

See also [setup and troubleshooting](setup.md) and [open questions](open-questions.md).

The assignment is explained on a Node.js and Express example, but other stacks such as ASP.NET Core or Spring Boot are allowed.

# Minimum final checklist

The project is complete when every line is true.

| Area | Requirement |
|---|---|
| MongoDB | Exactly two collections |
| MongoDB | At least 3 meaningful fields each |
| MongoDB | At least 5 documents each |
| MongoDB | A common field links them |
| MongoDB | A text index on one collection, used by the search endpoint |
| API | At least 7 endpoints: GET all A, GET one A, GET one B, search A with the text index, add, edit, delete |
| API | Correct responses and status codes |
| Client | Home loads all of A and searches through the API |
| Client | Selecting an item opens Details; there is a New button |
| Client | Details shows A and the related B |
| Client | Edit, Delete and New go through the API, then return to a refreshed Home |

# Recommended order of work

1. Topic: two related collections; check the registration spreadsheet.
2. Data: at least 3 fields and 5 documents each, with a common field.
3. Text index on A; test 5 searches in mongosh.
4. API: build and test all 7 endpoints.
5. Client: Home, Details, New, Edit and Delete.
6. Submit: export, README, ZIP.
