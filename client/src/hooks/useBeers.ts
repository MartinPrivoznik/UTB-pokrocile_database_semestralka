import { useCallback } from 'react'
import { getBeers, searchBeers } from '../api/beerApi.ts'
import { useBreweries } from './useBreweries.ts'
import { useLoad } from './useLoad.ts'

// The list on the Home page: all beers, or the result of a search when there is a query.
export function useBeers(query: string) {
  const load = useCallback(() => (query ? searchBeers(query) : getBeers()), [query])
  const beers = useLoad(load)
  // Loaded separately, so typing in the search field does not load the breweries again.
  const breweries = useBreweries()

  return {
    beers: beers.data,
    breweries: breweries.data,
    errors: beers.errors.length > 0 ? beers.errors : breweries.errors,
    loading: beers.loading || breweries.loading,
  }
}
