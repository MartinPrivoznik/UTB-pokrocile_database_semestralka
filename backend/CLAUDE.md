# Backend instructions

Technical instructions for the backend of Beer Catalog. Repository-wide rules (Git, documentation, OKF, Postman) and the API contract are in [../CLAUDE.md](../CLAUDE.md) and apply here too.

## Current state

The project is not created yet: this folder holds only configuration. **Do not create it until the owner asks.** The decisions below are made; follow them when writing the code.

## Stack

| Part | Choice |
|---|---|
| Runtime | .NET 10 (`net10.0`), SDK pinned by `global.json` |
| API | ASP.NET Core Minimal API |
| Database access | Official `MongoDB.Driver` (3.14.1 is current as of December 2026); no ORM or ODM layer on top |
| `.env` loading | `DotNetEnv` (3.2.0) |
| Validation | Data annotations (`System.ComponentModel.DataAnnotations`, built in) |

Add no other packages without asking: no FluentValidation, AutoMapper, MediatR, Swagger or Scalar (the API is exercised with Postman) and no test project.

## Structure

One project with folders. Planned layout:

```
backend/
  BeerCatalog.slnx
  BeerCatalog.Api/
    BeerCatalog.Api.csproj
    Program.cs        configuration, DI, error handling, all endpoints
    Data/             MongoContext: database and typed collections
    Models/           Beer, Brewery, BeerWithBrewery (documents)
    Contracts/        CreateBeerRequest, UpdateBeerRequest (request bodies with annotations)
    Services/         BeerService, BreweryService
    Validation/       custom validation attributes and the helper that runs them
```

## Layers

`Program.cs` (endpoints) → `Services` (business logic) → `MongoDB.Driver`.

- Endpoints are written directly in `Program.cs`; there is no `Endpoints` folder and there are no controllers. An endpoint reads the input, runs validation, calls a service and turns the result into an HTTP response.
- Services hold the business logic (brewery exists, duplicate id, what to update) and are the only code that queries the database. They know nothing about HTTP: they return models, `null`, or a small result enum such as `Created`, `DuplicateId`, `BreweryNotFound`.
- There is no repository layer: services use the driver collections from `MongoContext` directly. No interfaces for services unless something needs them.
- `MongoClient` and `MongoContext` are singletons.

## Code style

- Simple and readable: the code is explained line by line at the defense.
- Nullable reference types and implicit usings on, file-scoped namespaces, `async`/`await` for all database calls.
- `MapGroup` for the shared URL prefix; keep each endpoint short.
- Code and comments in English; short comments only where the reason is not obvious.
- Format with `dotnet format`; `.editorconfig` is in the repository root.

## Configuration

`backend/.env` (ignored by Git, never print or commit its values) with `MONGODB_URI`, `DB_NAME` and `PORT`; keep `.env.example` in sync (names only). Load it with `Env.TraversePath().Load()`, which searches upwards from the working directory. Stop at startup with a clear message if `MONGODB_URI` is missing or Atlas cannot be reached. Listen on `http://localhost:{PORT}`, HTTP only; remove or neutralize `launchSettings.json` URLs so `PORT` decides. No CORS: the client uses the Vite proxy.

## Documents

- Map every property explicitly with `[BsonElement("snake_case")]` and `[JsonPropertyName("snake_case")]`.
- `_id` is not exposed: no `Id` property, and `[BsonIgnoreExtraElements]` on the models. MongoDB adds `_id` on insert.
- `beer_id` and `brewery_id` are strings holding lowercase GUIDs. `abv` is `double`, `founded_year` is `int`.
- Search results include `score` (text score); omit it from JSON and BSON when null.
- `GET /api/beers/{id}/full` uses the typed pipeline `Aggregate().Match().Lookup().Unwind()`.

## Indexes

Defined in `../database/indexes.txt` and already created in Atlas: the text index on `beers` (`name`, `description`) and the unique index `beer_id_unique` on `beers.beer_id`. The API does not create indexes itself.

## Validation

- Annotations go on the request classes in `Contracts`, all properties nullable so that missing fields can be reported. Every attribute has an explicit `ErrorMessage` that uses the JSON field name.
- Run them with `Validator.TryValidateObject(..., validateAllProperties: true)` in a helper that returns a list of messages, and answer `400 { "errors": [...] }`. The built-in Minimal API validation (`AddValidation()`) is not used, because it returns `errors` as an object keyed by property name.
- `POST`: `beer_id`, `name`, `abv` (0–70) and `brewery_id` required; ids must be GUIDs (custom attribute with `Guid.TryParse`).
- `PUT`: everything optional, but a sent `name` must not be blank; no known field sent is 400. `beer_id` is never changed.
- `[RegularExpression]` accepts an empty string, so "not blank when sent" needs a custom attribute. `[Required]` already rejects blank strings.
- Rules that need the database (brewery exists) belong in the service.
- Duplicate `beer_id` is not checked with a query first: insert, catch `MongoWriteException` with `WriteError.Category == ServerErrorCategory.DuplicateKey` and answer 409.

## Errors

- One global exception handler in `Program.cs` instead of `try`/`catch` in each endpoint. Database failures answer `500 { "error": "..." }` without internal details; the exception is logged.
- Set `RouteHandlerOptions.ThrowOnBadRequest = true` and let the same handler turn `BadHttpRequestException` (bad JSON, wrong type) into `400 { "errors": [...] }`.

## Pitfalls

- An `{id:guid}` route constraint turns `/api/breweries/abc` into 404. Take the id as `string` and use `Guid.TryParse` to return 400.
- Ids are matched as text: query with the parsed `Guid.ToString()`, which is lowercase, and store new ids the same way.
- A missing required query parameter is a binding failure; declare `query` as `string?` and check it in the endpoint.
- `/api/beers/search` and `/api/beers/{id}` do not clash: Minimal API routing prefers the literal segment.

## Commands

None yet; add build, run and format commands when the project is created. Run them from `backend/` so that `global.json` applies.
