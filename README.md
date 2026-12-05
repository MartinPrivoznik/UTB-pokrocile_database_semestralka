# Beer Catalog

Semester project for Advanced Database Systems, Tomas Bata University in Zlín.

> Work in progress: the database is ready; the backend and client are not implemented yet.

## 1. Student and project

| | |
|---|---|
| Student ID | A26416 |
| Name | Martin Přívozník |
| Project title | Beer Catalog |

Web application for browsing and managing beers, searching them by name or description, and viewing information about the brewery that makes each beer.

## 2. Technology stack

| Part | Technology |
|---|---|
| Database | MongoDB Atlas |
| Backend | C#, .NET 10, ASP.NET Core Minimal API, MongoDB .NET Driver, data annotations |
| Client | React, Vite, TypeScript, Tailwind CSS |
| API testing tool | Postman |

## 3. Data model

**Collection A: `beers`**

| Field | Type | Description |
|---|---|---|
| `beer_id` | string (GUID) | Own identifier |
| `name` | string | Beer name |
| `style` | string | Beer style, e.g. Lager, IPA, Stout |
| `abv` | double | Alcohol by volume in percent |
| `brewery_id` | string (GUID) | Reference to a brewery |
| `description` | string | Free-text description |

**Collection B: `breweries`**

| Field | Type | Description |
|---|---|---|
| `brewery_id` | string (GUID) | Own identifier |
| `name` | string | Brewery name |
| `city` | string | City |
| `founded_year` | int | Year of foundation |

**Common field:** `beers.brewery_id` → `breweries.brewery_id`

The database is `beer_catalog`, with 17 beers from 8 existing Czech breweries. Beer facts (alcohol content, style, brewery) were collected from public sources in December 2026 and may differ between batches. Exports of both collections are in `database/`. Identifiers are GUIDs stored as lowercase text.

## 4. Text index

| | |
|---|---|
| Collection | `beers` |
| Indexed fields | `name`, `description` |

Index creation:

```js
db.beers.createIndex({ name: "text", description: "text" })
```

Text search query:

```js
db.beers.find(
  { $text: { $search: "hoppy" } },
  { score: { $meta: "textScore" } }
).sort({ score: { $meta: "textScore" } })
```

The search endpoint `GET /api/beers/search?query=...` runs this query with the user's search term and returns the matching beers ordered by relevance.

Besides the text index, a unique index on `beer_id` prevents two beers with the same identifier:

```js
db.beers.createIndex({ beer_id: 1 }, { unique: true, name: "beer_id_unique" })
```

## 5. API endpoints

| Method | URL | Description |
|---|---|---|
| GET | `/api/beers` | All beers |
| GET | `/api/beers/search?query=...` | Text search in beers |
| GET | `/api/beers/{id}` | One beer by `beer_id` |
| GET | `/api/breweries/{id}` | One brewery by `brewery_id` |
| POST | `/api/beers` | Add a beer |
| PUT | `/api/beers/{id}` | Edit a beer |
| DELETE | `/api/beers/{id}` | Delete a beer |

### Testing with Postman

1. Open the cloned repository folder in Postman (local, Git-connected workspace). The collection **Beer Catalog API** is stored in `postman/`.
2. Start the API. The collection variable `baseUrl` defaults to `http://localhost:3000`.
3. Send single requests, or run the whole collection in order with the Collection Runner.

The collection has a successful request for every endpoint and error requests (400, 404, 409) where the endpoint returns them, and checks the returned status code. It creates a temporary beer and deletes it again; the ids it uses are collection variables.

## 6. How to run

### Database

Import both collections into your own cluster and create the indexes (`mongoimport` and `mongosh` required, `MONGODB_URI` set to your connection string):

```bash
mongoimport --uri "$MONGODB_URI" --db beer_catalog --collection beers --jsonArray --file database/beers.json
mongoimport --uri "$MONGODB_URI" --db beer_catalog --collection breweries --jsonArray --file database/breweries.json
mongosh "$MONGODB_URI" --eval 'db.getSiblingDB("beer_catalog").beers.createIndex({ name: "text", description: "text" })'
mongosh "$MONGODB_URI" --eval 'db.getSiblingDB("beer_catalog").beers.createIndex({ beer_id: 1 }, { unique: true, name: "beer_id_unique" })'
```

### Backend and client

_To be completed once they exist._

## Repository structure

```
backend/    ASP.NET Core Minimal API
client/     React client
database/   JSON exports of both collections and indexes.txt
okf/        Knowledge base in Open Knowledge Format (assignment summary and project notes)
postman/    Postman collection for testing and demonstrating the API
```
