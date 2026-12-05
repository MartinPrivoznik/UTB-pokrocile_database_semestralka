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
| Validation | Data annotations, run by the built-in Minimal API validation (`AddValidation()`) |
| Error responses | Standard .NET Problem Details |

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
    Validation/       custom validation attributes
```

## Layers

`Program.cs` (endpoints) → `Services` (business logic) → `MongoDB.Driver`.

- Endpoints are written directly in `Program.cs`; there is no `Endpoints` folder and there are no controllers. An endpoint receives already validated input, calls a service and turns the result into an HTTP response.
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

- Call `builder.Services.AddValidation()`. It validates annotated parameters and request bodies before the handler runs and answers 400 by itself. Never call `Validator` or check annotations by hand in endpoints.
- Annotations go on the request classes in `Contracts` (public, all properties nullable so that missing fields are reported) and on endpoint parameters. Give each attribute an explicit `ErrorMessage` that uses the JSON field name.
- `POST`: `beer_id`, `name`, `abv` (0–70) and `brewery_id` required; ids must be GUIDs (custom attribute with `Guid.TryParse`).
- `PUT`: everything optional, but a sent `name` must not be blank; `beer_id` is never changed. A body with no known field is 400.
- Search: `[Required]` on the `string? query` parameter. Brewery lookup: the GUID attribute on the `string id` parameter.
- `[RegularExpression]` accepts an empty string, so "not blank when sent" needs a custom attribute. `[Required]` already rejects blank strings.
- Rules that cannot be annotations (brewery exists, nothing to change) are decided in the service; the endpoint answers them with `Results.ValidationProblem`, so every 400 has the same shape.
- Duplicate `beer_id` is not checked with a query first: insert, catch `MongoWriteException` with `WriteError.Category == ServerErrorCategory.DuplicateKey` and answer 409.

## Errors

Every error uses the standard .NET Problem Details format (`application/problem+json`); there is no custom error shape.

| Case | How | Body |
|---|---|---|
| 400 from validation | automatic, or `Results.ValidationProblem` | `title`, `errors`: object of field name → list of messages |
| 404, 409 | `Results.Problem(statusCode: ..., detail: "...")` | `title`, `status`, `detail` |
| 400 bad JSON or wrong type, 500 | framework | `title`, `status` |

- Set up with `builder.Services.AddProblemDetails()`, `app.UseExceptionHandler()` and `app.UseStatusCodePages()`. Write no custom exception handler and no `try`/`catch` for database failures; they become 500 without internal details and are logged.
- Set `RouteHandlerOptions.ThrowOnBadRequest = false`, so that unreadable requests answer 400 in Development too.
- When the project is created, check the actual responses of each case, including the casing of the keys in `errors`, and correct this section if they differ.

## Pitfalls

- An `{id:guid}` route constraint turns `/api/breweries/abc` into 404. Take the id as `string` and use `Guid.TryParse` to return 400.
- Ids are matched as text: query with the parsed `Guid.ToString()`, which is lowercase, and store new ids the same way.
- A non-nullable missing query parameter fails in binding, without a field message; declare `query` as `string?` with `[Required]`.
- `/api/beers/search` and `/api/beers/{id}` do not clash: Minimal API routing prefers the literal segment.

## Commands

None yet; add build, run and format commands when the project is created. Run them from `backend/` so that `global.json` applies.
