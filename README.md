# Beer Catalog

Semester project for Advanced Database Systems, Tomas Bata University in Zlín.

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
| Containers | Docker and Docker Compose (optional); nginx serves the client there |
| Client | React, Vite, TypeScript, Mantine, React Router |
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

The search endpoint `GET /api/beers/search?query=...` runs this query with the user's search term and returns the matching beers ordered by relevance (`textScore`).

The text index matches only whole words. The endpoint therefore runs a second query with regular expressions and adds the beers found only by it, sorted by name, after the text index results (without a `score`). This second query finds parts of words and ignores diacritics and letter case; every word of the search term has to occur in `name` or `description`. For `gamb` it is:

```js
db.beers.find({ $or: [
  { name: /g[aáä]mb/i },
  { description: /g[aáä]mb/i }
] })
```

Regular expressions like these cannot use the text index and check every document, which is fine for a catalog of this size.

Besides the text index, a unique index on `beer_id` prevents two beers with the same identifier:

```js
db.beers.createIndex({ beer_id: 1 }, { unique: true, name: "beer_id_unique" })
```

## 5. API endpoints

| Method | URL | Description |
|---|---|---|
| GET | `/api/beers` | All beers |
| GET | `/api/beers/search?query=...` | Search in beer names and descriptions, also by parts of words; at most 100 characters |
| GET | `/api/beers/{id}` | One beer by `beer_id` |
| GET | `/api/breweries` | Bonus: all breweries, for the brewery selection in the client |
| GET | `/api/breweries/{id}` | One brewery by `brewery_id` |
| POST | `/api/beers` | Add a beer |
| PUT | `/api/beers/{id}` | Edit a beer |
| DELETE | `/api/beers/{id}` | Delete a beer |
| GET | `/api/beers/{id}/full` | Bonus: one beer with its brewery, joined by `$lookup` |

Errors are returned as JSON in the Problem Details format: validation errors (400) list the messages per field in `errors`; 404 and 409 explain the problem in `detail`.

### Testing with Postman

1. Open the cloned repository folder in Postman (local, Git-connected workspace). The collection **Beer Catalog API** is stored in `postman/`.
2. Start the API. The collection variable `baseUrl` defaults to `http://localhost:3000`.
3. Send single requests, or run the whole collection in order with the Collection Runner.

The collection has a successful request for every endpoint and error requests (400, 404, 409) where the endpoint returns them, and checks the returned status code. It creates a temporary beer and deletes it again; the ids it uses are collection variables.

## 6. How to run

The whole project (backend and client) can be started [with Docker](#option-a-with-docker-compose) or [without it](#option-b-without-docker). Steps 1 and 2 are the same for both.

| Way of running | Needed | Application address |
|---|---|---|
| With Docker | Docker with Docker Compose 2.24 or newer | `http://localhost:3000` |
| Without Docker | .NET 10 SDK, Node.js 22.22 or newer (with npm) | `http://localhost:5173` |

Both also need a MongoDB Atlas cluster. Run the commands from the repository root unless a step says otherwise.

### Step 1: Database

Skip this step if you connect to a cluster that already holds the `beer_catalog` database.

1. In Atlas, create a database user and allow your IP address under Network Access.
2. Import both collections into the empty database and create the indexes. This needs [MongoDB Database Tools](https://www.mongodb.com/docs/database-tools/) (`mongoimport`) and [`mongosh`](https://www.mongodb.com/docs/mongodb-shell/); the commands are for a Bash-like shell:

```bash
export MONGODB_URI="your_mongodb_connection_string"

mongoimport --uri "$MONGODB_URI" --db beer_catalog --collection beers --jsonArray --file database/beers.json
mongoimport --uri "$MONGODB_URI" --db beer_catalog --collection breweries --jsonArray --file database/breweries.json
mongosh "$MONGODB_URI" --eval 'db.getSiblingDB("beer_catalog").beers.createIndex({ name: "text", description: "text" })'
mongosh "$MONGODB_URI" --eval 'db.getSiblingDB("beer_catalog").beers.createIndex({ beer_id: 1 }, { unique: true, name: "beer_id_unique" })'
```

The same can be done in MongoDB Compass: import the two JSON files and run the commands from `database/indexes.txt` in its shell.

### Step 2: Configuration

Create `backend/.env` from the template and put your connection string in it:

```bash
cp backend/.env.example backend/.env
```

| Variable | Meaning |
|---|---|
| `MONGODB_URI` | MongoDB Atlas connection string |
| `DB_NAME` | Database name, `beer_catalog` |
| `PORT` | Port of the API, `3000` (the client expects this value) |

The file holds a password and is ignored by Git.

### Option A: With Docker Compose

Nothing else has to be installed. From the repository root:

```bash
docker compose up --build
```

The first run takes longer, because the images are downloaded and built. Then open **`http://localhost:3000`**.

| Service | Content |
|---|---|
| `client` | nginx serving the built React application on port 3000 and forwarding `/api` to the backend |
| `api` | The ASP.NET Core API, reachable through the client, for example `http://localhost:3000/api/beers` |

The root `docker-compose.yml` is built from `client/docker-compose.yml` and `backend/docker-compose.yml`.

| Task | Command |
|---|---|
| Start in the background | `docker compose up --build -d` |
| Show the logs | `docker compose logs -f` |
| Stop and remove the containers | `docker compose down` (after `Ctrl+C` if running in the foreground) |

Keep `--build`, so that the containers contain the current code.

### Option B: Without Docker

Use two terminals and keep both running.

**Terminal 1, backend:**

```bash
cd backend
dotnet run --project BeerCatalog.Api
```

Wait for `Now listening on: http://localhost:3000`. The solution `backend/BeerCatalog.slnx` can also be opened and started in an IDE.

**Terminal 2, client:**

```bash
cd client
npm install
npm run dev
```

Open **`http://localhost:5173`**. The development server forwards requests starting with `/api` to the backend. Stop each part with `Ctrl+C`.

### Only the backend in Docker

For work on the client, the API alone can run in a container instead of terminal 1, on the same port:

```bash
cd backend
docker compose up --build
```

### Check that it works

- The Home page lists the beers, and typing `gamb` or `medved` in the search field narrows the list while you type.
- `http://localhost:3000/api/beers` returns JSON, in both ways of running.
- The Postman collection runs against `http://localhost:3000` (see [Testing with Postman](#testing-with-postman)).

### Troubleshooting

| Problem | Solution |
|---|---|
| `MONGODB_URI is missing` | Create `backend/.env` (step 2) |
| `Could not connect to MongoDB` | Check the connection string, the database user and the allowed IP address in Atlas |
| Port 3000 is already in use | Only one of these can run at a time: the whole application in Docker, the backend in Docker, or `dotnet run` |
| "The API is not reachable" in the client | Check that the backend is running; right after the start, wait a few seconds and reload the page |
| `dotnet` does not find a suitable SDK | Install the .NET 10 SDK; `backend/global.json` requires it |

## Repository structure

```
backend/            ASP.NET Core Minimal API
client/             React client
database/           JSON exports of both collections and indexes.txt
okf/                Knowledge base in Open Knowledge Format (assignment summary and project notes)
postman/            Postman collection for testing and demonstrating the API
docker-compose.yml  starts the whole application in Docker
```
