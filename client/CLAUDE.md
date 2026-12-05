# Client instructions

Technical instructions for the web client of Beer Catalog. Repository-wide rules (Git, documentation, OKF, Postman), the API contract and the required screen behaviour are in [../CLAUDE.md](../CLAUDE.md) and apply here too.

## Current state

Implemented, with live search. On 2026-12-05 the walkthrough (list, search, details, add, edit, delete, API messages, API not running) passed in headless Chrome against `npm run dev` and against Docker Compose.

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

Add no other packages without asking.

## Architecture

Light layers; imports point in one direction only:

```
ui  -->  hooks  -->  api  -->  domain
```

```
client/src/
  domain/       beer.ts, brewery.ts: types only, no imports from other layers
  api/          http.ts (fetch, ApiError), beerApi.ts, breweryApi.ts: one function per endpoint
  hooks/        useLoad (generic loading), useBeers, useBeer, useBreweries, useBeerActions, errorMessages
  ui/
    pages/        HomePage, BeerPage (details, edit mode, delete), NewBeerPage
    components/   BeerCard, BeerBadges, BeerDetails, BeerForm, ConfirmDelete, ErrorAlert
  App.tsx       layout and routes
  main.tsx      MantineProvider (theme), router, start
```

- `ui` never calls `fetch` and never imports from `api`; it uses hooks and `domain` types.
- `hooks` know nothing about markup or Mantine. `api` knows nothing about React.
- Any layer may import `domain`.
- No repository interfaces, use case classes or dependency injection container.
- Navigation belongs to the pages; `useBeerActions` only reports success.

## Screens

| Route | Page | Requests |
|---|---|---|
| `/` | Home: live search field, New button, grid of clickable cards (name, brewery, style, ABV) | `GET /api/beers`, `GET /api/beers/search`, `GET /api/breweries` |
| `/beers/:id` | Details of the beer and its brewery; Edit switches to a prefilled form; Delete opens a confirmation modal | `GET /api/beers/{id}`, `GET /api/breweries/{brewery_id}`, `PUT`, `DELETE`; `GET /api/breweries` for the form |
| `/beers/new` | Empty form | `GET /api/breweries`, `POST /api/beers` |

- Search runs while typing, 300 ms after the last key (`useDebouncedValue`); there is no search button. An empty field loads all beers again, no result shows a "not found" message.
- While a search runs, the previous cards stay on screen and a small loader shows in the search field. Breweries are loaded once per visit of Home, not per search.
- After add, edit or delete navigate to `/`; the page loads fresh data when it opens.
- Details uses the two separate requests required by the assignment, not `/full`.
- UI texts are in English. Light color scheme only.

## Forms and errors

- Validation happens only in the API. The client shows the messages of the Problem Details response: all of `errors`, otherwise `detail`, otherwise `title`.
- `beer_id` of a new beer is `crypto.randomUUID()`.
- Leave empty number and select fields out of the request body, so the API reports them as required. An empty string as `abv` is a JSON type error without field messages.
- `PUT` keeps fields that are not sent, so in Edit mode the ABV input is `required`: a cleared value must not be dropped silently.
- When the API is not running, the proxy answers with an error without a Problem Details body (or `fetch` fails). Show a clear message in both cases.

## Running

```bash
npm install
npm run dev      # http://localhost:5173, /api is forwarded to http://localhost:3000
npm run build    # type check and production build into dist/
npm run lint     # oxlint
```

- Docker: `Dockerfile` (Node build stage, unprivileged nginx on 8080) and `nginx.conf` (forwards `/api` to the `api` service, serves `index.html` for unknown paths). `docker-compose.yml` here defines the service `client`, published on `127.0.0.1:3000`; `../docker-compose.yml` includes it and adds the backend. Started alone, it serves the pages but has no API.
- nginx looks the name `api` up per request (`resolver` and a variable in `proxy_pass`), otherwise it would not start without the backend.
- The proxy target in `vite.config.ts` is fixed to port 3000; change it together with `PORT`. In the whole Docker application `PORT` is forced to 3000.

## Pitfalls

- `useLoad` runs again when the `load` function changes, so wrap it in `useCallback` or pass a module-level function; an inline function would load forever.
- Mantine's `NumberInput` gives a string while the value is empty or unfinished (`""`, `"5.0"`); convert before sending.
- Do not set `min` or `max` on the ABV input: Mantine would silently correct the value and the API message would never appear.
- The client starts before the API has connected to Atlas; a page opened in the first moments shows "not reachable" and works after a reload.
- The build warns that the JavaScript chunk is slightly over 500 kB (mostly Mantine); this is expected.
