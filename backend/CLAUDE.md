# Backend instructions

Technical instructions for the backend of Beer Catalog. Repository-wide rules (Git, documentation, OKF, Postman) and the API contract are in [../CLAUDE.md](../CLAUDE.md) and apply here too.

## Current state

The backend is implemented: the seven endpoints and the bonuses `GET /api/beers/{id}/full` and `GET /api/breweries`. All requests of the Postman collection returned the expected status on 2026-12-05, both with `dotnet run` (launch profile) and with Docker Compose.

## Stack

| Part | Choice |
|---|---|
| Runtime | .NET 10 (`net10.0`), SDK pinned by `global.json` |
| API | ASP.NET Core Minimal API |
| Database access | Official `MongoDB.Driver` (3.14.1 is current as of December 2026); no ORM or ODM layer on top |
| `.env` loading | `DotNetEnv` (3.2.0) |
| Validation | Data annotations, run by the built-in Minimal API validation (`AddValidation()`) |
| Error responses | Standard .NET Problem Details |

Add no other packages without asking: no FluentValidation, AutoMapper, MediatR, Swagger or Scalar (the API is exercised with Postman) and no test project.

## Structure

One project with folders:

```
backend/
  BeerCatalog.slnx
  Dockerfile
  docker-compose.yml
  .dockerignore
  BeerCatalog.Api/
    BeerCatalog.Api.csproj
    Program.cs        configuration, DB connection, DI, error handling
    Endpoints/        BeerEndpoints, BreweryEndpoints
    Data/             MongoContext: typed collections
    Models/           Beer, Brewery, BeerWithBrewery (documents)
    Contracts/        CreateBeerRequest, UpdateBeerRequest (request bodies with annotations)
    Services/         BeerService, BreweryService, result enums (BeerResults.cs)
    Validation/       custom validation attributes
```

## Layers

`Endpoints` → `Services` (business logic) → `MongoDB.Driver`.

- There are no controllers. Each class in `Endpoints` has one extension method (`MapBeerEndpoints`, `MapBreweryEndpoints`) that `Program.cs` calls; the handlers are named private static methods in the same class. An endpoint receives already validated input, calls a service and turns the result into an HTTP response.
- Services hold the business logic (brewery exists, duplicate id, what to update) and are the only code that queries the database. They know nothing about HTTP: they return models, `null`, or a small result enum such as `Created`, `DuplicateId`, `BreweryNotFound`.
- There is no repository layer: services use the driver collections from `MongoContext` directly. No interfaces for services unless something needs them.
- One `MongoClient` for the whole application, held through the singleton `MongoContext` (the client is thread-safe and pools connections, so never create it per request). Services are transient.

## Code style

- Simple and readable: the code is explained line by line at the defense.
- Nullable reference types and implicit usings on, file-scoped namespaces, primary constructors for injected dependencies, `async`/`await` for all database calls.
- `MapGroup` for the shared URL prefix; handlers are named methods, kept short.
- Code and comments in English; short comments only where the reason is not obvious.
- Format with `dotnet format`; `.editorconfig` is in the repository root.

## Configuration

`backend/.env` (ignored by Git, never print or commit its values) with `MONGODB_URI`, `DB_NAME` and `PORT`; keep `.env.example` in sync (names only). Load it with `Env.TraversePath().Load()`, which searches upwards from the working directory. Values in `.env` override environment variables of the same name. The API stops at startup with a message if `MONGODB_URI` is missing or a `ping` to Atlas fails. It listens on `http://{API_HOST}:{PORT}` (`localhost` unless Compose sets it), HTTP only; `launchSettings.json` sets only the Development environment, so keep URLs out of it. No CORS: the client uses the Vite proxy.

## Docker

- `Dockerfile`: multi-stage build (SDK image publishes, ASP.NET Core runtime image runs as the unprivileged `$APP_UID` user). The build context is `backend/`.
- `docker-compose.yml` (also used by `../docker-compose.yml` through `extends`, which removes the published port and sets `PORT=3000`): one service `api`; there is no database container, it uses the same Atlas database as development. `env_file: .env` passes the configuration; `API_HOST=0.0.0.0` makes the API reachable from outside the container; the port is published on `127.0.0.1:${PORT}` only.
- `.dockerignore` keeps `.env` out of the image, and the host's `bin`/`obj` out of the build. There is no `.env` file in the container; `DotNetEnv` does nothing then.
- `API_HOST` (default `localhost`) is set only by Compose; it does not belong in `.env`.
- The container runs in the Production environment.

## Documents

- Map every property explicitly with `[BsonElement("snake_case")]` and `[JsonPropertyName("snake_case")]`.
- `_id` is not exposed: no `Id` property, and `[BsonIgnoreExtraElements]` on the models. MongoDB adds `_id` on insert.
- `beer_id` and `brewery_id` are strings holding lowercase GUIDs. `abv` is `double`, `founded_year` is `int`.
- Numbers must be JSON numbers (`NumberHandling = Strict`): `"abv": "5"` is 400.
- Search results include `score` (text score); omit it from JSON and BSON when null.
- `GET /api/beers/{id}/full` uses the typed pipeline `Aggregate().Match().Lookup().Unwind()`.

## Indexes

Defined in `../database/indexes.txt` and already created in Atlas: the text index on `beers` (`name`, `description`) and the unique index `beer_id_unique` on `beers.beer_id`. The API does not create indexes itself.

## Validation

- Call `builder.Services.AddValidation()`. It validates annotated parameters and request bodies before the handler runs and answers 400 by itself. Never call `Validator` or check annotations by hand in endpoints.
- Annotations go on the request classes in `Contracts` (public, all properties nullable so that missing fields are reported) and on endpoint parameters. Give each attribute an explicit `ErrorMessage` that uses the JSON field name.
- `POST`: `beer_id`, `name`, `abv` (0–70) and `brewery_id` required; ids must be GUIDs (`GuidTextAttribute`, using `Guid.TryParse`).
- `PUT`: everything optional, but a sent `name` must not be blank; `beer_id` is never changed. A body with no known field is 400.
- Search: `[Required]` on the `string query = ""` parameter. Brewery lookup: `GuidTextAttribute` on the `string id` parameter.
- `[RegularExpression]` accepts an empty string, so "not blank when sent" needs a custom attribute. `[Required]` already rejects blank strings.
- Rules that cannot be annotations (brewery exists, nothing to change) are decided in the service; the endpoint answers them with `Results.ValidationProblem`, so every 400 has the same shape.
- Duplicate `beer_id` is not checked with a query first: insert, catch `MongoWriteException` with `WriteError.Category == ServerErrorCategory.DuplicateKey` and answer 409.

## Errors

Every error uses the standard .NET Problem Details format (`application/problem+json`); there is no custom error shape.

| Case | How | Body |
|---|---|---|
| 400 from validation | automatic, or `Results.ValidationProblem` | `title`, `errors`: object of field name → list of messages |
| 404, 409 | `Results.Problem(statusCode: ..., detail: "...")` | `title`, `status`, `detail` |
| 400 bad JSON, wrong type or missing body, 500 | framework | `title`, `status` |

- Set up with `builder.Services.AddProblemDetails()`, `app.UseExceptionHandler()` and `app.UseStatusCodePages()`. Write no custom exception handler and no `try`/`catch` for database failures; they become 500 without internal details and are logged.
- Set `RouteHandlerOptions.ThrowOnBadRequest = false`, so that unreadable requests answer 400 in Development too.
- Bodies also contain `type` and `traceId`.
- Keys in `errors` are the C# names, not the JSON names: `BeerId`, `Name`, `Abv`, `BreweryId` for body fields (including the unknown brewery), `query` and `id` for parameters, `body` when there is nothing to change. The messages use the JSON names.

## Pitfalls

- An `{id:guid}` route constraint turns `/api/breweries/abc` into 404. Take the id as `string` and use `Guid.TryParse` to return 400.
- Ids are matched as text: query with the parsed `Guid.ToString()`, which is lowercase, and store new ids the same way.
- Automatic validation skips a parameter that is `null`: `[Required] string? query` let a missing `query` through and the search answered 500. Declare it as `string query = ""` (a C# optional parameter, so it comes last in the handler).
- `Env.Load` overwrites existing environment variables.
- `/api/beers/search` and `/api/beers/{id}` do not clash: Minimal API routing prefers the literal segment.

## Commands

Run from `backend/`, where `global.json` selects the .NET 10 SDK (if the default `dotnet` has no 10 SDK, call the .NET 10 `dotnet` directly):

```bash
dotnet build BeerCatalog.slnx
dotnet run --project BeerCatalog.Api
dotnet format BeerCatalog.slnx
docker compose up --build    # without --build an older image is started
```

There is no test project; the API is tested with the Postman collection.
