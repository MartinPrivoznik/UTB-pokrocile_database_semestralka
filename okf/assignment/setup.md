---
type: Playbook
title: "Environment setup and troubleshooting"
description: "Setting up MongoDB Atlas and tools, configuration, and fixes for common problems."
tags: [assignment, setup, troubleshooting]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T14:47:46Z" }
---

# MongoDB Atlas

1. Sign up (university email) and sign in.
2. Create a project.
3. Create a cluster on the free tier in a nearby region.
4. Database Access: create a database user with a password of letters and digits only.
5. Network Access: add the current IP address, and again after changing location.
6. Create the database with the two collections and insert the documents (Data Explorer).

# Tools

mongosh 2.x connects with the command copied from Atlas (Connect, Shell). The API needs an editor, the stack's runtime and an API testing tool.

# Configuration

The connection string (starts with `mongodb+srv://`) goes into `.env` together with `DB_NAME` and `PORT=3000`. Replace `<db_password>`, including the angle brackets, with the database user's password. `.env` is secret; `.env.example` lists the variable names only.

# Troubleshooting

| Symptom | Fix |
|---|---|
| `bad auth : authentication failed` | Wrong password, or `<db_password>` still in the connection string |
| Server selection timed out | Add the current IP address in Network Access |
| 200 with `[]` | Database or collection name misspelled (case-sensitive) |
| 404 for an ID that exists | Numeric ID compared as text, or wrong field name |
| Search answers 404 "search not found" | The search route is captured by the `/a/:id` route |
| Every POST answers 400 | JSON body not parsed, or missing `Content-Type` header |
| A change has no effect | Save and restart the API |
| The page says the API is not running | Start the API and open the page through `localhost`, not as a file |
