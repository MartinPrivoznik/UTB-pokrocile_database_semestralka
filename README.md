# Beer Catalog

Semester project for Advanced Database Systems, Tomas Bata University in Zlín.

> Work in progress: the backend and client are not implemented yet.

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
| Backend | C#, .NET 10, ASP.NET Core Minimal API, MongoDB .NET Driver |
| Client | React, Vite, TypeScript, Tailwind CSS |
| API testing tool | Postman |

## 3. Data model

**Collection A: `beers`**

| Field | Type | Description |
|---|---|---|
| `beer_id` | string | Own identifier, e.g. `B01` |
| `name` | string | Beer name |
| `style` | string | Beer style, e.g. Lager, IPA, Stout |
| `abv` | double | Alcohol by volume in percent |
| `brewery_id` | int | Reference to a brewery |
| `description` | string | Free-text description |

**Collection B: `breweries`**

| Field | Type | Description |
|---|---|---|
| `brewery_id` | int | Own identifier, e.g. `101` |
| `name` | string | Brewery name |
| `city` | string | City |
| `founded_year` | int | Year of foundation |

**Common field:** `beers.brewery_id` → `breweries.brewery_id`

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

The collection has a successful request for every endpoint and error requests (400, 404, 409) where the endpoint returns them, and checks the returned status code. It creates a temporary beer `B99` and deletes it again.

## 6. How to run

_To be completed once the backend and client exist._

## Repository structure

```
backend/    ASP.NET Core Minimal API
client/     React client
database/   JSON exports of both collections and indexes.txt
okf/        Knowledge base in Open Knowledge Format (assignment summary and project notes)
postman/    Postman collection for testing and demonstrating the API
```
