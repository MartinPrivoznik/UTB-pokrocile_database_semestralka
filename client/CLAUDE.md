# Client instructions

Technical instructions for the web client of Beer Catalog. Repository-wide rules (Git, documentation, OKF, Postman), the API contract and the required screen behaviour are in [../CLAUDE.md](../CLAUDE.md) and apply here too.

## Current state

Planned, not implemented. **Do not create the React project until asked.**

## Goal

A small, minimalistic but good-looking client with little code. Prefer ready-made Mantine components over own markup and CSS. The code is explained line by line at the defense.

## Stack

| Part | Choice |
|---|---|
| Language and UI | TypeScript, React 19 |
| Build tool | Vite 8 (`react-ts` template, which lints with `oxlint`) |
| Components and styling | Mantine 9 (MIT): `@mantine/core`, `@mantine/hooks`, `@mantine/form`; no Tailwind and no own CSS files unless unavoidable |
| Routing | React Router 8 (`react-router`; needs Node 22.22+ and React 19.2.7+) |
| Data loading | Native `fetch` and own small hooks; no axios, no TanStack Query |

Add no other packages without asking. Check the current versions when scaffolding.

## Architecture

Light layers; imports point in one direction only:

```
ui  -->  hooks  -->  api  -->  domain
```

```
client/src/
  domain/       beer.ts, brewery.ts: types only, no imports from other layers
  api/          http.ts (fetch, errors), beerApi.ts, breweryApi.ts: one function per endpoint
  hooks/        loading, error and save/delete logic used by the pages
  ui/
    pages/        HomePage, BeerPage, NewBeerPage
    components/   BeerCard, BeerForm, ErrorAlert, ...
  App.tsx       layout and routes
  main.tsx      MantineProvider, router, start
```

- `ui` never calls `fetch` and never imports from `api`; it uses hooks and `domain` types.
- `hooks` know nothing about markup or Mantine. `api` knows nothing about React.
- Any layer may import `domain`.
- No repository interfaces, use case classes or dependency injection container.

## Screens

| Route | Page | Requests |
|---|---|---|
| `/` | Home: search field, New button, grid of clickable cards (name, brewery, style, ABV) | `GET /api/beers`, `GET /api/beers/search`, `GET /api/breweries` |
| `/beers/:id` | Details of the beer and its brewery; Edit switches to a prefilled form; Delete opens a confirmation modal | `GET /api/beers/{id}`, `GET /api/breweries/{brewery_id}`, `PUT`, `DELETE`; `GET /api/breweries` for the form |
| `/beers/new` | Empty form | `GET /api/breweries`, `POST /api/beers` |

- `GET /api/breweries` does not exist yet; add it to the backend (with Postman, README and OKF) before the client needs it.
- Search runs on submit; an empty field loads all beers again, no result shows a "not found" message.
- After add, edit or delete navigate to `/`; the page loads fresh data when it opens.
- Details uses the two separate requests required by the assignment, not `/full`.
- UI texts are in English. Light color scheme only.

## Forms and errors

- Validation happens only in the API. The client shows the messages of the Problem Details response: all of `errors`, otherwise `detail`, otherwise `title`.
- `beer_id` of a new beer is `crypto.randomUUID()`.
- Leave empty number and select fields out of the request body, so the API reports them as required. An empty string as `abv` is a JSON type error without field messages.
- `PUT` keeps fields that are not sent, so in Edit mode a cleared ABV must not be dropped silently (mark the input `required` in that mode).
- When the API is not running, the proxy answers with an error without a Problem Details body (or `fetch` fails). Show a clear message in both cases.

## Running

- Development: `npm run dev` with the Vite proxy forwarding `/api` to `http://localhost:3000`. No CORS.
- Docker: a client image (Node build stage, nginx serving the build and forwarding `/api` to the `api` service), published on `127.0.0.1` only. A `docker-compose.yml` in the repository root starts both; prefer `include` of `backend/docker-compose.yml`, so that the backend can still be started alone. Verify this when implementing.
