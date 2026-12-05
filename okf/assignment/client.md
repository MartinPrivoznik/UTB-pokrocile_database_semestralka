---
type: Requirement
title: "Requirement 3: web client"
description: "The Home and Details screens, their modes, actions and the demonstration walkthrough."
tags: [assignment, client]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T14:47:46Z" }
---

# Home

- Shows all documents of A when it opens.
- A search field that calls the search endpoint.
- Clicking an item opens Details.
- A New button.

# Details

| Situation | What the client must do | Request |
|---|---|---|
| Home, select a document | Show the document and the related document of B (via the common field) | `GET A/:id`, `GET B/:id` |
| Home, New | An empty form, not treated as an existing record | `POST A` |
| Details, Edit | Update the selected document | `PUT A/:id` |
| Details, Delete | Delete the selected document | `DELETE A/:id` |
| After Add, Edit or Delete | Go back to Home, request the latest data, refresh the list | `GET A` |

# Expected behaviour

- Errors from the API (400, 404, 409) appear on the screen, and so does a message when the API is not running.
- An empty search field reloads all documents; no result shows a "not found" message.
- Delete asks for confirmation first.
- In Edit mode the form is prefilled and the ID cannot be changed.
- The assignment is inconsistent about where to go after saving; see [open questions](open-questions.md).

# Demonstration walkthrough

Open Home, search, open an item (A and related B), try New with a missing field (400 messages shown), save a valid item (201), edit it (200), delete it (200) and check Home.
