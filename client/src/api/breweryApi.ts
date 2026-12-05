import type { Brewery } from '../domain/brewery.ts'
import { request } from './http.ts'

export const getBreweries = () => request<Brewery[]>('/api/breweries')

export const getBrewery = (id: string) => request<Brewery>(`/api/breweries/${encodeURIComponent(id)}`)
