---
type: Reference
title: "Data model"
description: "The beers and breweries collections, their relationship, the text index and the data the tests expect."
tags: [project, mongodb]
generated: { by: "claude-code/claude-sonnet-5-5", at: "2026-12-05T15:25:35Z" }
sources:
  - id: readme
    resource: "../../README.md"
    title: "README"
  - id: agents
    resource: "../../CLAUDE.md"
    title: "Agent instructions (CLAUDE.md)"
---

# Collection A: `beers`

| Field | Type | Description |
|---|---|---|
| `beer_id` | string (GUID) | Own identifier |
| `name` | string | Beer name |
| `style` | string | Beer style, e.g. Lager, IPA, Stout |
| `abv` | double | Alcohol by volume in percent |
| `brewery_id` | string (GUID) | Reference to a brewery |
| `description` | string | Free-text description |

# Collection B: `breweries`

| Field | Type | Description |
|---|---|---|
| `brewery_id` | string (GUID) | Own identifier |
| `name` | string | Brewery name |
| `city` | string | City |
| `founded_year` | int | Year of foundation |

# Relationship

`beers.brewery_id` references `breweries.brewery_id`.[^readme] Documents are addressed by these fields, not by `_id`.[^agents] Field names are snake_case in both BSON and JSON. Ids are GUIDs stored as lowercase strings; the client generates the `beer_id` of a new beer.

# Text index

On `beers`, fields `name` and `description`.[^readme]

```js
db.beers.createIndex({ name: "text", description: "text" })
db.beers.find({ $text: { $search: "hoppy" } }, { score: { $meta: "textScore" } })
  .sort({ score: { $meta: "textScore" } })
```

# Unique index

`beer_id_unique` on `beers.beer_id` rejects a second beer with the same id; a duplicate insert fails with MongoDB error 11000.

```js
db.beers.createIndex({ beer_id: 1 }, { unique: true, name: "beer_id_unique" })
```

# Seed data

The Atlas database `beer_catalog` holds 8 breweries and 17 beers, exported to `database/beers.json` and `database/breweries.json`.[^readme] `abv` is stored as double and the ids as GUID strings.

| Brewery | City | Founded | Beers |
|---|---|---|---|
| Pivovar Svijany | Svijany | 1564 | Svijanská Kněžna, Svijanský Máz, Svijanský Rytíř |
| Rodinný pivovar Bernard | Humpolec | 1597 | Bernard Bohemian Ale, Bernard Unfiltered Lager |
| Únětický pivovar | Únětice | 1710 | Únětické pivo 10° |
| Plzeňský Prazdroj | Plzeň | 1842 | Gambrinus Original 10, Pilsner Urquell |
| Budějovický Budvar | České Budějovice | 1895 | Budweiser Budvar Dark, Budweiser Budvar Original |
| Pivovar Berounský medvěd | Beroun | 1998 | Berounský medvěd Klepáček, Berounský medvěd Zlatý kůň |
| Pivovar Matuška | Broumy | 2009 | Matuška California, Matuška Double IPA |
| Pivovar Volt | Jablonec nad Nisou | 2017 | Volt Baterka, Volt Jiskra, Volt Pozitron |

The breweries and beers are real; styles and descriptions are written in English, because MongoDB text indexes have no Czech stemming. Facts were collected in December 2026 from the pages below. Some alcohol figures come from retailer or user-maintained sites and can differ between sources and batches. Founding years are traditional dates: 1564 is the earliest record of Svijany, 1597 of brewing in Humpolec, and 1842 the first Pilsner Urquell.

* Plzeň and Gambrinus: [Pilsner Urquell](https://en.wikipedia.org/wiki/Pilsner_Urquell), [Gambrinus](https://en.wikipedia.org/wiki/Gambrinus_(beer)), [Prazdroj](https://www.prazdroj.cz/en/our-story)
* Svijany: [Wikipedia](https://cs.wikipedia.org/wiki/Pivovar_Svijany)
* Volt: [Wikipedia](https://cs.wikipedia.org/wiki/Pivovar_Volt), [Untappd](https://untappd.com/PivovarVolt/beer), [Pivníci](https://www.pivnici.cz/pivo/volt-pozitron/)
* Berounský medvěd: [Wikipedia](https://cs.wikipedia.org/wiki/Pivovar_Berounsk%C3%BD_medv%C4%9Bd), [Klepáček](https://www.pivnici.cz/pivo/berounsky-medved-klepacek/), [Zlatý kůň](https://www.pivnici.cz/pivo/berounsky-medved-zlaty-kun/), [Zlatý kůň rating page](https://atlaspiv.cz/?beer_id=385&page=detail)
* Budvar: [Wikipedia](https://en.wikipedia.org/wiki/Budweiser_Budvar_Brewery)
* Bernard: [Wikipedia](https://en.wikipedia.org/wiki/Family_Brewery_Bernard), [brewery site](https://www.bernard.cz/en/)
* Únětice: [Wikipedia](https://cs.wikipedia.org/wiki/%C3%9An%C4%9Btick%C3%BD_pivovar), [brewery shop](https://eshop.unetickypivovar.cz/produkt/121-uneticke-pivo-100-vycepni-svetle-nefiltrovane-karton-6x-pet-1-5-l)
* Matuška: [California](https://www.pivovarmatuska.cz/pivo/california/), [Double IPA](https://www.pivovarmatuska.cz/pivo/double-ipa/)

The data satisfies what the [Postman collection](postman.md) expects:[^agents]

- `beerId` `24947500-91fe-4324-a1de-0750bfec4e29` (Pilsner Urquell) and `breweryId` `59401c2e-e295-4fbe-ae93-297970e72d66` (Plzeňský Prazdroj) exist.
- `newBeerId` `cc97fba0-c188-42b2-a442-e0d1b6fac2cf` and `unknownId` `9ce2dbe1-e884-45f8-800b-3ef5997d6074` do not exist.
- `hoppy` matches Volt Baterka, Matuška California and Matuška Double IPA; `xyzabc` matches nothing.

[^readme]: README
[^agents]: Agent instructions (CLAUDE.md)
