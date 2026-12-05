import type { Beer, BeerInput } from '../domain/beer.ts'
import { request } from './http.ts'

const beerUrl = (id: string) => `/api/beers/${encodeURIComponent(id)}`

export const getBeers = () => request<Beer[]>('/api/beers')

export const searchBeers = (query: string) =>
  request<Beer[]>(`/api/beers/search?query=${encodeURIComponent(query)}`)

export const getBeer = (id: string) => request<Beer>(beerUrl(id))

export const createBeer = (beer: BeerInput & { beer_id: string }) =>
  request<Beer>('/api/beers', 'POST', beer)

export const updateBeer = (id: string, changes: BeerInput) => request<Beer>(beerUrl(id), 'PUT', changes)

export const deleteBeer = (id: string) => request<{ message: string }>(beerUrl(id), 'DELETE')
