# Beer Catalog

Semester project for Advanced Database Systems, Tomas Bata University in Zlín.

## 1. Student and project

| | |
|---|---|
| Student ID | A26416 |
| Name | Martin Přívozník |
| Project title | Beer Catalog |
| Description | Web application to list, search, add, edit and delete beers and to show the brewery of each beer |

## 2. Technology stack

| Part | Technology |
|---|---|
| Database | MongoDB Atlas |
| Backend | C#, .NET 10, ASP.NET Core Minimal API, MongoDB .NET Driver |
| Client | React, TypeScript, Vite, Mantine, React Router |
| API testing tool | Postman |
| Containers (optional) | Docker Compose, nginx |

## 3. Data model

Database `beer_catalog`. Identifiers are GUIDs stored as lowercase text.

**Collection A: `beers`** (17 documents)

| Field | Type | Description |
|---|---|---|
| `beer_id` | string | Identifier |
| `name` | string | Beer name |
| `style` | string | Beer style |
| `abv` | double | Alcohol by volume in % |
| `brewery_id` | string | Brewery of the beer |
| `description` | string | Description |

**Collection B: `breweries`** (8 documents)

| Field | Type | Description |
|---|---|---|
| `brewery_id` | string | Identifier |
| `name` | string | Brewery name |
| `city` | string | City |
| `founded_year` | int | Year of foundation |

**Common field:** `beers.brewery_id` → `breweries.brewery_id`

The data describes Czech beers and breweries and was collected from public sources in December 2026. Exports are in `database/`.

## 4. Text index

Collection `beers`, fields `name` and `description`:

```js
db.beers.createIndex({ name: "text", description: "text" })
```

`GET /api/beers/search?query=...` runs this query with the value of `query` as the search term:

```js
db.beers.find(
  { $text: { $search: "hoppy" } },
  { score: { $meta: "textScore" } }
).sort({ score: { $meta: "textScore" } })
```

Results are sorted by relevance (`textScore`). The search matches whole words (with English stemming), not parts of words.

A second index keeps `beer_id` unique:

```js
db.beers.createIndex({ beer_id: 1 }, { unique: true, name: "beer_id_unique" })
```

## 5. API endpoints

| Method | URL | Description |
|---|---|---|
| GET | `/api/beers` | All beers |
| GET | `/api/beers/search?query=...` | Text search in beers |
| GET | `/api/beers/{id}` | One beer |
| GET | `/api/breweries/{id}` | One brewery |
| POST | `/api/beers` | Add a beer |
| PUT | `/api/beers/{id}` | Edit a beer (only the sent fields) |
| DELETE | `/api/beers/{id}` | Delete a beer |
| GET | `/api/breweries` | Bonus: all breweries |
| GET | `/api/beers/{id}/full` | Bonus: a beer with its brewery (`$lookup`) |

Errors are returned as JSON (Problem Details). Validation errors (400) are listed in `errors`; 404 and 409 are explained in `detail`; a database failure returns 500.

### Testing with Postman

The collection **Beer Catalog API** is in `postman/`. Open the project folder in Postman as a local workspace, start the application and run the collection in order. The variable `baseUrl` is `http://localhost:3000`.

## 6. How to run

Requirements: a MongoDB Atlas cluster and either Docker (Compose 2.24 or newer), or .NET 10 SDK and Node.js 22.22 or newer.

Commands start in the project root.

### Step 1: Import data

Skip this step if the cluster already contains `beer_catalog`. In Atlas, create a database user and allow your IP address (Network Access). The commands need [MongoDB Database Tools](https://www.mongodb.com/docs/database-tools/) and [mongosh](https://www.mongodb.com/docs/mongodb-shell/).

```bash
export MONGODB_URI="your_mongodb_connection_string"

mongoimport --uri "$MONGODB_URI" --db beer_catalog --collection beers --jsonArray --file database/beers.json
mongoimport --uri "$MONGODB_URI" --db beer_catalog --collection breweries --jsonArray --file database/breweries.json
mongosh "$MONGODB_URI" --eval 'db.getSiblingDB("beer_catalog").beers.createIndex({ name: "text", description: "text" })'
mongosh "$MONGODB_URI" --eval 'db.getSiblingDB("beer_catalog").beers.createIndex({ beer_id: 1 }, { unique: true, name: "beer_id_unique" })'
```

Alternatively, import the JSON files in MongoDB Compass and run the commands from `database/indexes.txt`.

### Step 2: Configure

```bash
cp backend/.env.example backend/.env
```

In `backend/.env`, set `MONGODB_URI`. Keep `DB_NAME=beer_catalog` and `PORT=3000`.

### Step 3, option A: Run with Docker

```bash
docker compose up --build
```

Open `http://localhost:3000`. To stop, press `Ctrl+C` and run `docker compose down`.

### Step 3, option B: Run without Docker

Terminal 1, backend (wait for `Now listening on: http://localhost:3000`):

```bash
cd backend
dotnet run --project BeerCatalog.Api
```

Terminal 2, client:

```bash
cd client
npm install
npm run dev
```

Open `http://localhost:5173`.

### Troubleshooting

| Problem | Solution |
|---|---|
| `MONGODB_URI is missing` | Create `backend/.env` (step 2) |
| `Could not connect to MongoDB` | Check the connection string, database user and allowed IP address |
| Port 3000 is in use | Stop the other instance (Docker or `dotnet run`) |
| "The API is not reachable" in the client | Check that the backend is running, then reload the page |

## Project structure

| Path | Content |
|---|---|
| `backend/` | API |
| `client/` | Web client |
| `database/` | JSON exports and `indexes.txt` |
| `postman/` | Postman collection |
| `okf/` | Notes about the assignment and the project (Open Knowledge Format) |
| `docker-compose.yml` | Starts the backend and the client in Docker |
